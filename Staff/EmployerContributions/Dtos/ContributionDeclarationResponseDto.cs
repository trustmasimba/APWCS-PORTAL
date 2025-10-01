using Portal.Models;
using System.Collections.Generic;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployerContributions.Dtos
{
    public class ContributionDeclarationResponseDto : ResponseDto
    {
        public List<ContributionDeclarationDto> ContributionDeclarationDtos { get; set; }
    }
}
