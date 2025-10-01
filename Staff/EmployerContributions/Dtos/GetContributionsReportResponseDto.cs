using Portal.Models;
using System.Collections.Generic;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployerContributions.Dtos
{
    public class GetContributionsReportResponseDto : ResponseDto
    {
        public List<ContributionsDto> ContributionDtos { get; set; }
    }
}
