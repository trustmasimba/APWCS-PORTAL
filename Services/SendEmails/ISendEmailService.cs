using System.Collections.Generic;
using System.Threading.Tasks;
using Portal.Services.SendEmails.Dtos;

namespace Portal.Services.SendEmails;

public interface ISendEmailService
{
    Task<EmailSentResponse> SendEmail(List<SendEmailRequestDto> sendEmailRequestDtos);
}
