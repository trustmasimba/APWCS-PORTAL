using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Dtos
{
    public class ClaimsAndPaymentsResponseDto
    {
        public ClaimStatusHistoryResponseDto ClaimStatusHistoryResponseObj { get; set; }

        public FindPensionerPaymentResponseDto FindPensionerPaymentResponseObj { get; set; }
    }
}