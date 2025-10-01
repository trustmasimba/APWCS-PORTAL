using System.Threading.Tasks;
using Portal.Areas.Identity.Pages.Account.Dtos;

namespace Portal.Email.Send
{
    public interface ISendEmailService
    {
        Task<bool> Sendmail(SendEmailRequestDto sendEmailRequestDto);
    }
}
