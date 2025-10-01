using System.Threading.Tasks;
using System;

namespace Portal.EmployerSignIn.Services
{
    public interface IOtpEmployerService
    {
        string GenerateOtp();
        Task<bool> SendOtpEmailAsync(string email, string otp);
        bool ValidateOtp(string providedOtp, string storedOtp, DateTime? expiry);
        bool RequiresOtpVerification(DateTime? lastVerification);
    }
}