using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.StaffAuthentication.Dtos
{
    public class LoginResponse : ResponseDto
    {
        public StaffLoginResponseDto adLoginResponse { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } // e.g. "EmailSent"
        public string ResponseBody { get; set; }
    }
}
