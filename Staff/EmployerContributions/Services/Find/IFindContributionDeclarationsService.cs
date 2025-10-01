using Portal.Staff.EmployerContributions.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portal.Staff.EmployerContributions.Services.Find
{
    public interface IFindContributionDeclarationsService
    {
        Task<List<ContributionDeclarationDto>> GetDeclarationsReportAsync(ContributionDeclarationRequestDto req);
    }
}
