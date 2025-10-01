using System.Threading.Tasks;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.FindPersonByIdNumber;

public interface IFindPersonByIdNumberService
{
    Task<GetPersonResponseDto> FindPersonByIdNumber(string idNumber);
}