using Portal.Staff.EmployerInspections.Dtos;
using System.Threading.Tasks;

namespace Portal.Staff.EmployerInspections.Services.Save
{
    public interface ISaveApprovalDecisionService
    {
        Task<bool> SaveApprovalDecisionAsync(ApproveOrDeclineInspectionReportRequestDto req);
    }
}
