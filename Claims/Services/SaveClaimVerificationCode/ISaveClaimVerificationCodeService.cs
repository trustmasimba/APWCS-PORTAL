using System.Threading.Tasks;
using Portal.Claims.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Services.SaveClaimVerificationCode;

public interface ISaveClaimVerificationCodeService
{
    Task<ApiResponseDto<ClaimVerificationOtpResponseDto>> SaveClaimVerificationOtpAsync(string beneficiaryDetails);
}