using Portal.Claims.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using System.Threading.Tasks;

namespace Portal.Accidents.Services.SubmitAccidentDetails
{
    public interface ISaveAPWCSClaimVerificationCodeService
    {
        Task<ApiResponseDto<ClaimVerificationOtpResponseDto>> SaveClaimVerificationOtpAsync(string beneficiaryDetails);
    }
}
