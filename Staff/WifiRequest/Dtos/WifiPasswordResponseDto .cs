using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.WifiRequest.Dtos
{
    public class WifiPasswordResponseDto : ResponseDto
    {
        public WifiPasswordDto WifiPasswordDto { get; set; }
    }
}
