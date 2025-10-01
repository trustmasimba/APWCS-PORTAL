using Portal.EmployerDetails.Models;
using Portal.Models;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.EmployerDetails.Services.Update
{
    public interface IUpdateEmployerService
    {
        Task<StatusResponse> UpdateEmployerDetails(UpdateEmployerViewModel updateEmployerViewModel, string userName);
    }
}
