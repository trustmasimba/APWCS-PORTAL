using System.Threading.Tasks;
using Portal.Claims.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Services.SaveClaimantDeclaredEmployments
{
    public interface ISaveClaimantDeclaredEmploymentsService
    {
        Task<ApiResponseDto<long>> SaveClaimantDeclaredEmployments(NonMemberClaimHeaderRequestDto nonMemberClaimHeaderRequestDto);
    }
}