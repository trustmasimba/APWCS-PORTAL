
using Portal.Claims.Dtos;

namespace Portal.Services.Claims.Dtos
{
    public class SaveClaimResponseDto
    {
        public int StatusCode { get; set; }
        public string ResponseMessage { get; set; }
        public InsertClaimHeaderResponseDto InsertClaimHeaderResponse { get; set; }
        public InsertNonMemberClaimHeaderResponseDto InsertNonMemberClaimHeaderResponseDto { get; set; }
    }
}