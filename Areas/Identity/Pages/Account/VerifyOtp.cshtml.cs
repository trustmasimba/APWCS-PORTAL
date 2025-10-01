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
using System.Linq;
using Portal.SelectLists.Services.Find;
using Portal.SelectLists.Models;
using Portal.Services.SendSms;
using Portal.Services.SendSms.Dtos;
using System.Collections.Generic;

namespace Portal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class VerifyOtpModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IOtpEmployerService _otpEmployerService;
        private readonly ILogger<VerifyOtpModel> _logger;
        private readonly IFindSelectListService _findSelectListService;
        private readonly ISendSmsService _sendSmsService;

        // Security configuration
        private const int MAX_OTP_ATTEMPTS = 5;
        private const int OTP_RESEND_LIMIT = 3;
        private const int OTP_RESEND_WINDOW_MINUTES = 5;
        private const int OTP_LOCKOUT_MINUTES = 15;
        private const int OTP_EXPIRY_MINUTES = 10;

        public VerifyOtpModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IOtpEmployerService otpEmployerService,
            ILogger<VerifyOtpModel> logger,
            IFindSelectListService findSelectListService,
            ISendSmsService sendSmsService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _otpEmployerService = otpEmployerService;
            _logger = logger;
            _findSelectListService = findSelectListService;
            _sendSmsService = sendSmsService;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string Email { get; set; }
        public string MaskedPhoneNumber { get; set; } // Add this property

        [TempData]
        public string StatusMessage { get; set; }

        public class InputModel
        {
            [Required]
            [Display(Name = "Verification Code")]
            [StringLength(6, MinimumLength = 6, ErrorMessage = "Verification code must be 6 digits.")]
            public string Code { get; set; }
        }

        public async Task<IActionResult> OnGet()
        {
            _logger.LogInformation("OTP Verification page accessed");

            var email = HttpContext.Session.GetString("OtpEmail");
            if (string.IsNullOrEmpty(email))
            {
                _logger.LogWarning("OTP verification accessed without email in session");
                return RedirectToPage("./Login");
            }

            Email = email;

            // Check if we have a masked phone number stored in TempData (from resend operation)
            if (TempData["MaskedPhoneNumber"] is string storedMaskedNumber)
            {
                MaskedPhoneNumber = storedMaskedNumber;
                TempData.Keep("MaskedPhoneNumber"); // Keep it for the next request
                _logger.LogInformation($"Using stored masked phone number: {MaskedPhoneNumber}");
            }
            else
            {
                // Get employer info to display masked phone number (only if not in TempData)
                var employerNameAndSsrs = await _findSelectListService.GetEmployersLinkedToUser(email);
                if (employerNameAndSsrs != null && employerNameAndSsrs.Count > 0)
                {
                    var employer = employerNameAndSsrs.FirstOrDefault();
                    if (!string.IsNullOrEmpty(employer?.CellNumber))
                    {
                        MaskedPhoneNumber = MaskPhoneNumber(employer.CellNumber);
                        _logger.LogInformation($"Calculated masked phone number: {MaskedPhoneNumber}");
                    }
                    else
                    {
                        _logger.LogInformation("No cell number available for employer: {Email}", email);
                    }
                }
            }

            _logger.LogInformation($"OTP verification for email: {email}, Masked Phone: {MaskedPhoneNumber}");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            _logger.LogInformation("Starting OTP verification process");

            var email = HttpContext.Session.GetString("OtpEmail");
            if (string.IsNullOrEmpty(email))
            {
                _logger.LogWarning("Missing email in session for OTP verification");
                return RedirectToPage("./Login");
            }

            // Get and preserve masked phone number before any potential redirects
            try
            {
                var employerNameAndSsrs = await _findSelectListService.GetEmployersLinkedToUser(email);
                if (employerNameAndSsrs != null && employerNameAndSsrs.Count > 0)
                {
                    var employer = employerNameAndSsrs.FirstOrDefault();
                    if (!string.IsNullOrEmpty(employer?.CellNumber))
                    {
                        TempData["MaskedPhoneNumber"] = MaskPhoneNumber(employer.CellNumber);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to retrieve employer cell number for preservation");
            }

            _logger.LogInformation($"Verifying OTP for email: {email}");

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                _logger.LogWarning("User not found for email: {Email}", email);
                ModelState.AddModelError(string.Empty, "Invalid verification attempt.");
                return Page();
            }

            // Add debug logging for user's OTP state
            _logger.LogInformation($"User OTP State - CurrentOTP: {user.CurrentOtp}, " +
                                 $"OTP Expiry: {user.OtpExpiry}, " +
                                 $"UTC Now: {DateTime.UtcNow}, " +
                                 $"Lockout End: {user.OtpLockoutEnd}");

            // Check OTP lockout status with more detailed message
            if (user.OtpLockoutEnd.HasValue && user.OtpLockoutEnd > DateTime.UtcNow)
            {
                var remainingTime = user.OtpLockoutEnd.Value - DateTime.UtcNow;
                var message = $"Too many failed attempts. Please try again in {remainingTime.Minutes} minutes and {remainingTime.Seconds} seconds.";
                _logger.LogWarning(message);
                ModelState.AddModelError(string.Empty, message);
                return Page();
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Model state invalid: {Errors}",
                    string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return Page();
            }

            // Enhanced OTP validation with trimming and time buffer
            bool isOtpValid = !string.IsNullOrEmpty(user.CurrentOtp) &&
                              user.OtpExpiry.HasValue &&
                              user.OtpExpiry.Value.AddMinutes(1) > DateTime.UtcNow && // Add 1 minute buffer
                              Input.Code.Trim() == user.CurrentOtp.Trim(); // Add trim() to avoid whitespace issues

            if (!isOtpValid)
            {
                _logger.LogWarning($"OTP validation failed. " +
                                  $"Input: '{Input.Code}', " +
                                  $"Stored: '{user.CurrentOtp}', " +
                                  $"Expired: {!user.OtpExpiry.HasValue || user.OtpExpiry <= DateTime.UtcNow}");

                // Update failed attempt count
                user.FailedOtpAttempts++;
                _logger.LogWarning("Invalid OTP attempt {AttemptCount} for user: {Email}",
                    user.FailedOtpAttempts, email);

                if (user.FailedOtpAttempts >= MAX_OTP_ATTEMPTS)
                {
                    user.OtpLockoutEnd = DateTime.UtcNow.AddMinutes(OTP_LOCKOUT_MINUTES);
                    _logger.LogWarning("OTP verification locked for user {Email} until {LockoutEnd}",
                        email, user.OtpLockoutEnd);
                }

                await _userManager.UpdateAsync(user);

                var attemptsRemaining = MAX_OTP_ATTEMPTS - user.FailedOtpAttempts;
                var errorMessage = attemptsRemaining > 0
                    ? $"Invalid code. {attemptsRemaining} attempt(s) remaining."
                    : "Account temporarily locked due to too many failed attempts.";

                ModelState.AddModelError(string.Empty, errorMessage);
                return Page();
            }

            // Successful verification
            _logger.LogInformation("OTP verification successful for {Email}", email);

            // Reset security counters
            user.FailedOtpAttempts = 0;
            user.OtpResendAttemptCount = 0;
            user.LastOtpResendAttempt = null;
            user.OtpLockoutEnd = null;
            user.CurrentOtp = null;
            user.OtpExpiry = null;
            user.LastOtpVerification = DateTime.UtcNow;

            await _userManager.UpdateAsync(user);

            // Retrieve session credentials with additional validation
            var password = HttpContext.Session.GetString("OtpPassword");
            var rememberMeStr = HttpContext.Session.GetString("OtpRememberMe");

            if (string.IsNullOrEmpty(password))
            {
                _logger.LogError("Missing password in session for {Email}", email);
                ModelState.AddModelError(string.Empty, "Session expired. Please login again.");
                return RedirectToPage("./Login");
            }

            // Add debug logging for session values
            _logger.LogInformation($"Session values - Email: {email}, RememberMe: {rememberMeStr}");

            bool rememberMe = rememberMeStr == "true";

            // Attempt sign-in
            var result = await _signInManager.PasswordSignInAsync(
                email,
                password,
                rememberMe,
                lockoutOnFailure: true);

            _logger.LogInformation($"SignIn result - Succeeded: {result.Succeeded}, " +
                                 $"IsLockedOut: {result.IsLockedOut}, " +
                                 $"Requires2FA: {result.RequiresTwoFactor}");

            if (result.Succeeded)
            {
                _logger.LogInformation("User {Email} successfully logged in after OTP verification", email);

                // Clear session data
                HttpContext.Session.Remove("OtpEmail");
                HttpContext.Session.Remove("OtpPassword");
                HttpContext.Session.Remove("OtpRememberMe");

                // Redirect to Home/Index
                return RedirectToPage("/Index", new { area = "Home" });
            }

            if (result.IsLockedOut)
            {
                _logger.LogWarning("Account locked out: {Email}", email);
                return RedirectToPage("./Lockout");
            }

            // Check if password is correct
            var passwordValid = await _userManager.CheckPasswordAsync(user, password);
            _logger.LogWarning($"Password validation result: {passwordValid}");

            if (!passwordValid)
            {
                _logger.LogError("Session password doesn't match user's actual password");
                ModelState.AddModelError(string.Empty, "Session expired. Please login again.");
                return RedirectToPage("./Login");
            }

            _logger.LogWarning("Sign-in failed after OTP verification for {Email}", email);
            ModelState.AddModelError(string.Empty, "Failed to sign in after OTP verification. Please try again.");
            return Page();
        }

        public async Task<IActionResult> OnPostResendAsync()
        {
            _logger.LogInformation("Resend OTP requested");

            var email = HttpContext.Session.GetString("OtpEmail");
            if (string.IsNullOrEmpty(email))
            {
                _logger.LogWarning("Resend OTP attempted without email in session");
                return RedirectToPage("./Login");
            }

            _logger.LogInformation($"Resending OTP to: {email}");

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                _logger.LogWarning("Resend OTP attempted for non-existent user: {Email}", email);
                return RedirectToPage("./Login");
            }

            // Get employer information for SMS
            var employerNameAndSsrs = await _findSelectListService.GetEmployersLinkedToUser(email);
            if (employerNameAndSsrs == null || employerNameAndSsrs.Count == 0)
            {
                _logger.LogWarning("Resend OTP attempted by non-registered employer: {Email}", email);
                StatusMessage = "You are not registered as Employer Representative.";
                return Page();
            }

            // Set masked phone number for display AND store it in TempData
            var employer = employerNameAndSsrs.FirstOrDefault();
            if (!string.IsNullOrEmpty(employer?.CellNumber))
            {
                MaskedPhoneNumber = MaskPhoneNumber(employer.CellNumber);
                TempData["MaskedPhoneNumber"] = MaskedPhoneNumber; // Store for redirect
            }

            // Check resend lockout status
            if (user.OtpLockoutEnd.HasValue && user.OtpLockoutEnd > DateTime.UtcNow)
            {
                var remainingTime = user.OtpLockoutEnd.Value - DateTime.UtcNow;
                StatusMessage = $"Too many resend attempts. Please try again in {remainingTime.Minutes} minutes.";
                _logger.LogWarning(StatusMessage);
                return Page();
            }

            // ... rest of the method remains the same ...

            // Return the current page to maintain form state
            return RedirectToPage();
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

                // Get the user's email (username)
                var userEmail = HttpContext.Session.GetString("OtpEmail");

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

        private string MaskPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber) || phoneNumber.Length <= 3)
                return phoneNumber;

            // Format the phone number first
            var formattedNumber = FormatPhoneNumber(phoneNumber);

            if (formattedNumber.Length <= 3)
                return formattedNumber;

            // For international numbers starting with +, preserve the country code
            if (formattedNumber.StartsWith("+"))
            {
                // Find where the actual phone number starts (after country code)
                // For +263 format, show last 4 digits of the actual number
                if (formattedNumber.StartsWith("+263") && formattedNumber.Length >= 12)
                {
                    var visiblePart = formattedNumber.Substring(formattedNumber.Length - 4);
                    var maskedPart = new string('*', formattedNumber.Length - 4);
                    return maskedPart + visiblePart;
                }
                else
                {
                    // For other international formats, show last 3 digits
                    var visiblePart = formattedNumber.Substring(formattedNumber.Length - 3);
                    var maskedPart = new string('*', formattedNumber.Length - 3);
                    return maskedPart + visiblePart;
                }
            }
            else
            {
                // For local numbers, show last 3 digits
                var visiblePart = formattedNumber.Substring(formattedNumber.Length - 3);
                var maskedPart = new string('*', formattedNumber.Length - 3);
                return maskedPart + visiblePart;
            }
        }
    }
}