using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.Claims.Dtos
{
    public class ClaimDuplicateResponseDto : ResponseDto
    {
        public string DateCreated { get; set; }
        public ClaimDuplicate ClaimDuplicate { get; set; }
    }
}