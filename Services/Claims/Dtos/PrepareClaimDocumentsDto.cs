using Microsoft.AspNetCore.Http;

namespace Portal.Services.Claims.Dtos
{
    public class PrepareClaimDocumentsDto
    {
        public string AccessToken { get; set; }
        public string PreparedClaim { get; set; }
        public string DocumentsDetails { get; set; }
        public IFormFileCollection FormFileCollection { get; set; }
    }
}