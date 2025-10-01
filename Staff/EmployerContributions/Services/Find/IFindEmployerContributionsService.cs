using Portal.Staff.EmployerContributions.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portal.Staff.EmployerContributions.Services.Find
{
    public interface IFindEmployerContributionsService
    {
        Task<List<ContributionsDto>> GetContributionsReportAsync(GetContributionsReportRequestDto req);
    }
}
