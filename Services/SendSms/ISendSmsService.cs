using System.Threading.Tasks;
using Portal.Services.SendSms.Dtos;

namespace Portal.Services.SendSms;

public interface ISendSmsService
{
    Task<ResponseDto<bool>> SendSms(SendSmsRequestDto sendSmsRequestDto);
}