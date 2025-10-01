using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Portal.Areas.Identity.Data;
using Portal.EmployerSignIn.Services;
using Microsoft.AspNetCore.Http;
using Portal.SelectLists.Services.Find;
using Portal.SelectLists.Models;
using Portal.Services.SendSms;
using Portal.Services.SendSms.Dtos;
using System.Linq;
using System.Collections.Generic;
using Portal.Services.SendSms;
using Portal.Services.SendSms.Dtos;

namespace Portal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RequestOtpModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOtpEmployerService _otpEmployerService;
        private readonly ILogger<RequestOtpModel> _logger;
        private readonly IFindSelectListService _findSelectListService;
        private readonly ISendSmsService _sendSmsService;

        // Security configuration (consistent with VerifyOtpModel)
        private const int OTP_RESEND_LIMIT = 3;
        private const int OTP_RESEND_WINDOW_MINUTES = 5;
        private const int OTP_LOCKOUT_MINUTES = 15;
        private const int OTP_EXPIRY_MINUTES = 10;

        public RequestOtpModel(
            UserManager<ApplicationUser> userManager,
            IOtpEmployerService otpEmployerService,
            ILogger<RequestOtpModel> logger,
            IFindSelectListService findSelectListService,
            ISendSmsService sendSmsService)
        {
            _userManager = userManager;
            _otpEmployerService = otpEmployerService;
            _logger = logger;
            _findSelectListService = findSelectListService;
            _sendSmsService = sendSmsService;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string StatusMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; }
        }

        public void OnGet(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");

            // Pre-fill email if coming from login or resend
            string email = TempData["OtpEmail"] as string;
            string sessionEmail = HttpContext.Session.GetString("OtpEmail");

            if (!string.IsNullOrEmpty(email) || !string.IsNullOrEmpty(sessionEmail))
            {
                Input = new InputModel { Email = email ?? sessionEmail };
            }
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                // Don't reveal if user doesn't exist (security measure)
                _logger.LogInformation("OTP requested for non-existent email: {Email}", Input.Email);
                return RedirectToSuccess(Input.Email, returnUrl);
            }

            // Validate employer registration
            var employerNameAndSsrs = await _findSelectListService.GetEmployersLinkedToUser(Input.Email);
            if (employerNameAndSsrs == null || employerNameAndSsrs.Count == 0)
            {
                _logger.LogWarning("OTP request by non-registered employer: {Email}", Input.Email);
                ModelState.AddModelError(string.Empty, "You are not registered as Employer Representative.");
                return Page();
            }

            // Check OTP lockout status (consistent with VerifyOtpModel)
            if (user.OtpLockoutEnd.HasValue && user.OtpLockoutEnd > DateTime.UtcNow)
            {
                var remainingTime = user.OtpLockoutEnd.Value - DateTime.UtcNow;
                ModelState.AddModelError(string.Empty,
                    $"Too many OTP attempts. Please try again in {remainingTime.Minutes} minutes and {remainingTime.Seconds} seconds.");
                _logger.LogWarning("User {Email} attempted OTP request during lockout", Input.Email);
                return Page();
            }

            // Check resend rate limit (consistent with VerifyOtpModel)
            if (user.LastOtpResendAttempt.HasValue &&
                DateTime.UtcNow.Subtract(user.LastOtpResendAttempt.Value).TotalMinutes < OTP_RESEND_WINDOW_MINUTES)
            {
                if (user.OtpResendAttemptCount >= OTP_RESEND_LIMIT)
                {
                    user.OtpLockoutEnd = DateTime.UtcNow.AddMinutes(OTP_LOCKOUT_MINUTES);
                    await _userManager.UpdateAsync(user);

                    ModelState.AddModelError(string.Empty,
                        $"Too many OTP requests. Please try again in {OTP_LOCKOUT_MINUTES} minutes.");
                    _logger.LogWarning("User {Email} exceeded OTP resend limit", Input.Email);
                    return Page();
                }
            }
            else
            {
                // Reset counter if outside the time window
                user.OtpResendAttemptCount = 0;
            }

            // Generate and store new OTP (consistent with VerifyOtpModel)
            var otp = _otpEmployerService.GenerateOtp();

            // Send OTP via email
            var emailSent = await _otpEmployerService.SendOtpEmailAsync(Input.Email, otp);
            if (!emailSent)
            {
                _logger.LogError("Failed to send OTP email to {Email}", Input.Email);
                ModelState.AddModelError(string.Empty, "Failed to send verification code. Please try again.");
                return Page();
            }

            // Send OTP via SMS to cell number
            var smsSent = await SendOtpSmsAsync(employerNameAndSsrs, otp);
            if (!smsSent)
            {
                _logger.LogWarning("Failed to send OTP SMS for {Email}", Input.Email);
                // Note: We don't fail the entire process if SMS fails, just log it
            }

            // Clear any existing OTP data and update user
            user.CurrentOtp = otp;
            user.OtpExpiry = DateTime.UtcNow.AddMinutes(OTP_EXPIRY_MINUTES);
            user.OtpResendAttemptCount++;
            user.LastOtpResendAttempt = DateTime.UtcNow;
            user.FailedOtpAttempts = 0; // Reset failed attempts on new OTP

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                _logger.LogError("Failed to update user OTP data for {Email}", Input.Email);
                ModelState.AddModelError(string.Empty, "Failed to process your request. Please try again.");
                return Page();
            }

            _logger.LogInformation("Generated OTP for {Email}: {OTP}", Input.Email, otp);
            _logger.LogInformation("OTP successfully sent to {Email}", Input.Email);

            return RedirectToSuccess(Input.Email, returnUrl);
        }

        private async Task<bool> SendOtpSmsAsync(List<EmployerNameAndSSR> employerNameAndSsrs, string otp)
        {
            try
            {
                var employer = employerNameAndSsrs.FirstOrDefault();
                if (employer == null)
                {
                    _logger.LogWarning("No employer found");
                    return false;
                }

                var cellNumber = employer.CellNumber;
                if (string.IsNullOrEmpty(cellNumber))
                {
                    _logger.LogWarning("No cell number found for employer");
                    return false;
                }

                // Get the logged-in user's email (username)
                var userEmail = Input.Email;

                // Get the Business Partner Number from employer (long type)
                long bpnumberLong = employer.BusinessPartnerNumber;

                // Convert long to int with safe casting
                int bpNumberValue;
                if (bpnumberLong > int.MaxValue || bpnumberLong < int.MinValue)
                {
                    _logger.LogWarning("Business Partner Number {BPNumber} is out of int range, using default value", bpnumberLong);
                    bpNumberValue = 0; // Or use a meaningful default value
                }
                else
                {
                    bpNumberValue = (int)bpnumberLong;
                }

                var phoneNumber = FormatPhoneNumber(cellNumber);
                var message = $"Your verification code is: {otp}. This code will expire in {OTP_EXPIRY_MINUTES} minutes.";

                // Create the DTO object with all required properties
                var smsRequest = new SendSmsRequestDto
                {
                    DestinationMobileNumber = phoneNumber,
                    SmsMessage = message,
                    BusinessPartnerNumber = bpNumberValue, // Use the converted int value
                    Username = userEmail, // Set to the email address used for login
                    BatchNumber = Guid.NewGuid().ToString(),
                    MessageSource = "NSSA",
                    MessageProcess = "OTPVerification"
                };

                var result = await _sendSmsService.SendSms(smsRequest);

                // Check if the SMS was sent successfully
                if (result != null && result.StatusCode == 200) // Adjust status code as needed
                {
                    _logger.LogInformation("OTP SMS sent successfully to {PhoneNumber}", phoneNumber);
                    return true;
                }
                else
                {
                    _logger.LogError("Failed to send OTP SMS to {PhoneNumber}. Status: {StatusCode}",
                        phoneNumber, result?.StatusCode);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending OTP SMS");
                return false;
            }
        }

        private string FormatPhoneNumber(string phoneNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(phoneNumber))
                    return phoneNumber;

                // Remove any non-digit characters except leading +
                var digitsOnly = new string(phoneNumber.Where(c => char.IsDigit(c) || c == '+').ToArray());

                // If it already starts with +263, return as-is
                if (digitsOnly.StartsWith("+263") && digitsOnly.Length == 13)
                {
                    return digitsOnly;
                }

                // If it starts with 263 (without +) and has correct length
                if (digitsOnly.StartsWith("263") && digitsOnly.Length == 12)
                {
                    return "+" + digitsOnly;
                }

                // If it starts with 0 and has 10 digits (local format: 07XXXXXXXX)
                if (digitsOnly.StartsWith("0") && digitsOnly.Length == 10)
                {
                    // Remove the leading 0 and add +263
                    return "+263" + digitsOnly.Substring(1);
                }

                // Return original if we can't determine the format
                _logger.LogWarning("Unable to format phone number: {PhoneNumber}", phoneNumber);
                return phoneNumber;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error formatting phone number: {PhoneNumber}", phoneNumber);
                return phoneNumber;
            }
        }

        private IActionResult RedirectToSuccess(string email, string returnUrl)
        {
            // Store email in session (consistent with VerifyOtpModel)
            HttpContext.Session.SetString("OtpEmail", email);
            TempData["ReturnUrl"] = returnUrl;

            // Clear any previous OTP verification status
            HttpContext.Session.Remove("OtpPassword");
            HttpContext.Session.Remove("OtpRememberMe");

            _logger.LogInformation("Redirecting {Email} to OTP verification page", email);
            return RedirectToPage("./VerifyOtp");
        }
    }
}