using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Portal.Services.SendEmails;
using Portal.Services.SendEmails.Dtos;

namespace Portal.EmployerSignIn.Services
{
    public class OtpEmployerService : IOtpEmployerService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<OtpEmployerService> _logger;
        private readonly ISendEmailService _sendEmailService; // Your existing email service

        public OtpEmployerService(
            IConfiguration configuration,
            ILogger<OtpEmployerService> logger,
            ISendEmailService sendEmailService)
        {
            _configuration = configuration;
            _logger = logger;
            _sendEmailService = sendEmailService;
        }

        public string GenerateOtp()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        public async Task<bool> SendOtpEmailAsync(string email, string otp)
        {
            try
            {
                var subject = "NSSA Portal - Login Verification Required";
                var body = GenerateOtpEmailTemplate(otp);

                // Create the DTO that your existing service expects
                List<SendEmailRequestDto> emailRequest = [
                    new SendEmailRequestDto
                    {
                        RecipientEmailAddresses =
                        [
                            email
                        ],
                        CarbonCopyRecipientEmailAddresses = null,
                        RecipientName = "NSSA Portal User", // You could customize this if you have user name
                        EmailSubject = subject,
                        EmailBody = body,
                    }];

                // Use your existing email service with the correct method name
                EmailSentResponse emailSentResponse = await _sendEmailService.SendEmail(emailRequest);

                if (emailSentResponse.IsEmailSent)
                {
                    _logger.LogInformation($"OTP verification email sent successfully to {email}");
                    return true;
                }
                else
                {
                    _logger.LogError($"Failed to send OTP verification email to {email}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Exception occurred while sending OTP email to {email}");
                return false;
            }
        }

        public bool ValidateOtp(string providedOtp, string storedOtp, DateTime? expiry)
        {
            if (string.IsNullOrEmpty(providedOtp) || string.IsNullOrEmpty(storedOtp))
                return false;

            if (expiry.HasValue && DateTime.UtcNow > expiry.Value)
                return false;

            return providedOtp.Equals(storedOtp, StringComparison.OrdinalIgnoreCase);
        }

        public bool RequiresOtpVerification(DateTime? lastVerification)
        {
            if (!lastVerification.HasValue)
                return true;

            var verificationIntervalDays = _configuration.GetValue<int>("OtpSettings:VerificationIntervalDays", 30);
            return DateTime.UtcNow > lastVerification.Value.AddDays(verificationIntervalDays);
        }

        private string GenerateOtpEmailTemplate(string otp)
        {
            // Professional email template that will work with your existing NSSA banner
            return $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; background-color: #ffffff;'>
                    <!-- Header Section -->
                    <div style='background: linear-gradient(135deg, #1e3c72, #2a5298); color: white; padding: 30px 20px; text-align: center; border-radius: 8px 8px 0 0;'>
                        <h1 style='margin: 0; font-size: 28px; font-weight: bold;'>🛡️ Account Verification Required</h1>
                        <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>NSSA Self Service Portal - Security Verification</p>
                    </div>
                    
                    <!-- Content Section -->
                    <div style='padding: 40px 30px; background-color: #ffffff;'>
                        <h2 style='color: #333; margin-bottom: 20px;'>Security Verification Needed</h2>
                        <p style='font-size: 16px; line-height: 1.6; color: #555; margin-bottom: 25px;'>
                            Your account requires verification for continued access to the NSSA Portal. This is part of our enhanced security measures to protect your account and ensure the safety of your personal information.
                        </p>
                        
                        <!-- OTP Code Section -->
                        <div style='text-align: center; margin: 35px 0;'>
                            <p style='font-size: 18px; font-weight: bold; color: #333; margin-bottom: 15px;'>Your verification code is:</p>
                            <div style='display: inline-block; background: linear-gradient(135deg, #f8f9fa, #e9ecef); border: 3px solid #007bff; border-radius: 10px; padding: 25px 35px; font-size: 36px; font-weight: bold; color: #007bff; letter-spacing: 4px; margin: 20px 0; box-shadow: 0 4px 8px rgba(0,123,255,0.2);'>
                                {otp}
                            </div>
                            <p style='font-size: 14px; color: #666; margin-top: 15px;'>Enter this code on the verification page to continue</p>
                        </div>
                        
                        <!-- Information Box -->
                        <div style='background: #e3f2fd; border-left: 4px solid #2196f3; padding: 20px; margin: 25px 0; border-radius: 4px;'>
                            <h3 style='margin: 0 0 10px 0; color: #1565c0; font-size: 16px;'>ℹ️ Important Information:</h3>
                            <ul style='margin: 10px 0; padding-left: 20px; color: #333;'>
                                <li style='margin: 8px 0;'>This verification code expires in <strong>10 minutes</strong></li>
                                <li style='margin: 8px 0;'>Use this code only on the official NSSA Portal website</li>
                                <li style='margin: 8px 0;'>Do not share this code with anyone - NSSA staff will never ask for it</li>
                                <li style='margin: 8px 0;'>This verification is required every 30 days for security</li>
                            </ul>
                        </div>
                        
                        <!-- Security Warning -->
                        <div style='background: #fff3e0; border-left: 4px solid #ff9800; padding: 20px; margin: 25px 0; border-radius: 4px;'>
                            <h3 style='margin: 0 0 10px 0; color: #ef6c00; font-size: 16px;'>⚠️ Security Notice:</h3>
                            <p style='margin: 0; color: #333; line-height: 1.5;'>
                                If you didn't request this verification, please contact NSSA support immediately at your regional office or through the official website. Someone may be attempting to access your account.
                            </p>
                        </div>
                        
                        <!-- Help Section -->
                        <div style='background: #f8f9fa; padding: 20px; margin: 25px 0; border-radius: 6px; border: 1px solid #dee2e6;'>
                            <h3 style='margin: 0 0 15px 0; color: #495057; font-size: 16px;'>🔒 Security Best Practices:</h3>
                            <ul style='margin: 0; padding-left: 20px; color: #495057; font-size: 14px;'>
                                <li style='margin: 6px 0;'>Always verify you're on the official NSSA website before entering any codes</li>
                                <li style='margin: 6px 0;'>Never share your login credentials or verification codes via email or phone</li>
                                <li style='margin: 6px 0;'>Log out completely when using shared or public computers</li>
                                <li style='margin: 6px 0;'>Keep your contact information updated in your profile</li>
                            </ul>
                        </div>
                        
                        <!-- Action Steps -->
                        <div style='text-align: center; margin: 30px 0;'>
                            <p style='font-size: 16px; color: #333; margin-bottom: 15px;'><strong>What to do next:</strong></p>
                            <ol style='display: inline-block; text-align: left; color: #555; font-size: 14px; line-height: 1.6;'>
                                <li>Return to the NSSA Portal verification page</li>
                                <li>Enter the 6-digit code shown above</li>
                                <li>Complete the verification process</li>
                                <li>Access your account dashboard</li>
                            </ol>
                        </div>
                    </div>
                    
                    <!-- Footer will be added automatically by your existing service with NSSA banner -->
                    <div style='background: #f8f9fa; padding: 25px; text-align: center; border-radius: 0 0 8px 8px; border-top: 1px solid #dee2e6;'>
                        <p style='margin: 0 0 5px 0; font-weight: bold; color: #333; font-size: 16px;'>National Social Security Authority (NSSA)</p>
                        <p style='margin: 0 0 10px 0; color: #666; font-size: 14px;'>This is an automated security message from the NSSA Self Service Portal</p>
                        <p style='margin: 0; color: #888; font-size: 12px;'>
                            For technical support, contact your nearest NSSA regional office<br>
                            Please do not reply to this email - this mailbox is not monitored
                        </p>
                    </div>
                </div>";
        }
    }
}