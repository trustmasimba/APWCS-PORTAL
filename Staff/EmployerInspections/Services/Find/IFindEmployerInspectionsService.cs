using Portal.Staff.EmployerContributions.Dtos;
using Portal.Staff.EmployerInspections.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portal.Staff.EmployerInspections.Services.Find
{
    public interface IFindEmployerInspectionsService
    {
        Task<InspectionsResponseDto> GetInspectionsAsync(GetInspectionSheetRequestDto req);
    }
}
