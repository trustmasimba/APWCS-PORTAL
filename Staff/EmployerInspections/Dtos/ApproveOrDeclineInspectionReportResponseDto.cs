using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployerInspections.Dtos
{
    public class ApproveOrDeclineInspectionReportResponseDto : ResponseDto
    {
        public string BatchReferenceNumber { get; set; }
    }
}
