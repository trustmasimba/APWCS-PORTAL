using Portal.Models;
using System.Collections.Generic;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployerInspections.Dtos
{
    public class GetInspectionSheetResponseDto : ResponseDto
    {
        public List<InspectionSheetDto> InspectionSheetDtos { get; set; }
    }
}
