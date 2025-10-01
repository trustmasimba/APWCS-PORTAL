using System.Threading.Tasks;
using Portal.Services.SendSms.Dtos;

namespace Portal.Services.SendOtp;

public interface ISendOtpService
{
    Task<ResponseDto<bool>> SendOtp(SavedOtpResponse savedOtpResponse);
}