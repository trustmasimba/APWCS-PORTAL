using System.Threading.Tasks;
using Portal.Claims.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Services.ClaimSubmissionValidation
{
    public interface IValidateNonMemberClaimSubmissionService
    {
        Task<ApiResponseDto<bool>> ValidateNonMemberClaimSubmission(
            ValidateNonMemberClaimRequestDto validateNonMemberClaimRequestDto);
    }
}