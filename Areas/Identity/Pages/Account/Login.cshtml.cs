using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Portal.Areas.Identity.Data;
using Portal.Data;
using Microsoft.AspNetCore.Http;
using Serilog.Context;
using Portal.SelectLists.Services.Find;
using Portal.SelectLists.Models;
using Portal.EmployerSignIn.Services;
// Add these using statements
using Portal.Services.SendSms;
using Portal.Services.SendSms.Dtos; // Your SMS service namespace

namespace Portal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class LoginModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly AuthDbContext _context;
        private readonly IHttpContextAccessor _accessor;
        private readonly IOtpEmployerService _otpEmployerService;
        private readonly IFindSelectListService _findSelectListService;
        private readonly ISendSmsService _sendSmsService;

        // Security configuration
        private const int OTP_RESEND_LIMIT = 3;
        private const int OTP_RESEND_WINDOW_MINUTES = 5;
        private const int OTP_LOCKOUT_MINUTES = 15;
        private const int OTP_EXPIRY_MINUTES = 10;

        public LoginModel(
            SignInManager<ApplicationUser> signInManager,
            ILogger<LoginModel> logger,
            UserManager<ApplicationUser> userManager,
            AuthDbContext context,
            IHttpContextAccessor accessor,
            IFindSelectListService findSelectListService,
            IOtpEmployerService otpEmployerService,
            ISendSmsService sendSmsService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _context = context;
            _accessor = accessor;
            _findSelectListService = findSelectListService;
            _otpEmployerService = otpEmployerService;
            _sendSmsService = sendSmsService;
        }

        [BindProperty]
        public InputModel Input { get; set; } // This was missing

        public IList<AuthenticationScheme> ExternalLogins { get; set; }
        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel // This class was missing
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Remember me")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl = returnUrl ?? Url.Content("~/");

            // Clear any existing session data
            HttpContext.Session.Remove("OtpEmail");
            HttpContext.Session.Remove("OtpPassword");
            HttpContext.Session.Remove("OtpRememberMe");

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");

            // Check if Input is null (model binding failed)
            if (Input == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid form data.");
                return Page();
            }

            using (LogContext.PushProperty("Username", Input.Email))
            using (LogContext.PushProperty("HostMachine", _accessor.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "unknown"))
            {
                if (!ModelState.IsValid)
                {
                    return Page();
                }

                var user = await _userManager.FindByEmailAsync(Input.Email);
                if (user == null)
                {
                    _logger.LogWarning("Login attempt with non-existent email: {Email}", Input.Email);
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page();
                }

                // Check OTP lockout status FIRST
                if (user.OtpLockoutEnd.HasValue && user.OtpLockoutEnd > DateTime.UtcNow)
                {
                    var remainingTime = user.OtpLockoutEnd.Value - DateTime.UtcNow;
                    ModelState.AddModelError(string.Empty,
                        $"Too many OTP attempts. Please try again in {remainingTime.Minutes} minutes and {remainingTime.Seconds} seconds.");
                    _logger.LogWarning("User {Email} attempted login during OTP lockout", Input.Email);
                    return Page();
                }

                // Handle OTP verification requirement (check this BEFORE employer validation)
                if (_otpEmployerService.RequiresOtpVerification(user.LastOtpVerification))
                {
                    _logger.LogInformation("OTP required for user {Email}", Input.Email);

                    // Validate employer registration ONLY if OTP is required
                    var employerNameAndSsrs = await _findSelectListService.GetEmployersLinkedToUser(Input.Email);
                    if (employerNameAndSsrs == null || employerNameAndSsrs.Count == 0)
                    {
                        _logger.LogWarning("Login attempt by non-registered employer: {Email}", Input.Email);
                        ModelState.AddModelError(string.Empty, "You are not registered as Employer Representative.");
                        return Page();
                    }

                    // Check resend rate limit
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

                    // Generate and store new OTP
                    var otp = _otpEmployerService.GenerateOtp();
                    _logger.LogInformation("Generated OTP for {Email}: {OTP}", Input.Email, otp);

                    // Send OTP via email
                    var emailSent = await _otpEmployerService.SendOtpEmailAsync(Input.Email, otp);
                    if (!emailSent)
                    {
                        _logger.LogError("Failed to send OTP email to {Email}", Input.Email);
                        ModelState.AddModelError(string.Empty, "Failed to send OTP. Please try again.");
                        return Page();
                    }

                    // Send OTP via SMS to cell number
                    var smsSent = await SendOtpSmsAsync(employerNameAndSsrs, otp);
                    if (!smsSent)
                    {
                        _logger.LogWarning("Failed to send OTP SMS for {Email}", Input.Email);
                        // Note: We don't fail the entire process if SMS fails, just log it
                    }

                    // Update user OTP data
                    user.CurrentOtp = otp;
                    user.OtpExpiry = DateTime.UtcNow.AddMinutes(OTP_EXPIRY_MINUTES);
                    user.OtpResendAttemptCount++;
                    user.LastOtpResendAttempt = DateTime.UtcNow;
                    user.FailedOtpAttempts = 0;
                    await _userManager.UpdateAsync(user);

                    // Store credentials in session for verification page
                    HttpContext.Session.SetString("OtpEmail", Input.Email);
                    HttpContext.Session.SetString("OtpPassword", Input.Password);
                    HttpContext.Session.SetString("OtpRememberMe", Input.RememberMe.ToString());

                    _logger.LogInformation("Redirecting {Email} to OTP verification", Input.Email);
                    return RedirectToPage("./VerifyOtp");
                }

                // Proceed with normal login if OTP not required
                var result = await _signInManager.PasswordSignInAsync(
                    Input.Email,
                    Input.Password,
                    Input.RememberMe,
                    lockoutOnFailure: true);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User {Email} logged in successfully", Input.Email);

                    if (user.RequiresPasswordChange)
                    {
                        user.RequiresPasswordChange = false;
                        await _userManager.UpdateAsync(user);
                        TempData["ShowPasswordChangeModal"] = true;
                        _logger.LogInformation("Password change required for {Email}", Input.Email);
                    }

                    return LocalRedirect(returnUrl);
                }

                if (result.RequiresTwoFactor)
                {
                    _logger.LogInformation("2FA required for {Email}", Input.Email);
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                }

                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account {Email} locked out", Input.Email);
                    return RedirectToPage("./Lockout");
                }

                _logger.LogWarning("Invalid login attempt for {Email}", Input.Email); 
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }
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
                    Username = userEmail,
                    BatchNumber = Guid.NewGuid().ToString(),
                    MessageSource = "NSSA",
                    MessageProcess = "OTPVerification"
                };

                var result = await _sendSmsService.SendSms(smsRequest);

                // Check if the SMS was sent successfully
                if (result != null && result.StatusCode == 200)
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

              
                var digitsOnly = new string(phoneNumber.Where(c => char.IsDigit(c) || c == '+').ToArray());

                
                if (digitsOnly.StartsWith("+263") && digitsOnly.Length == 13)
                {
                    return digitsOnly;
                }

               
                if (digitsOnly.StartsWith("263") && digitsOnly.Length == 12)
                {
                    return "+" + digitsOnly;
                }

                
                if (digitsOnly.StartsWith("0") && digitsOnly.Length == 10)
                {
                  
                    return "+263" + digitsOnly.Substring(1);
                }

               
                _logger.LogWarning("Unable to format phone number: {PhoneNumber}", phoneNumber);
                return phoneNumber;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error formatting phone number: {PhoneNumber}", phoneNumber);
                return phoneNumber;
            }
        }
    }
}