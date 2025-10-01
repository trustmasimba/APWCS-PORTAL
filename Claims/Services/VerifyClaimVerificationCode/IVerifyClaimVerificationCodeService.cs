using System.Threading.Tasks;
using Portal.Claims.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Services.VerifyClaimVerificationCode;

public interface IVerifyClaimVerificationCodeService
{
    Task<ApiResponseDto<VerificationCodeResponseDto>> VerifyClaimVerificationCodeAsync(string enteredOneTimePassword);
}