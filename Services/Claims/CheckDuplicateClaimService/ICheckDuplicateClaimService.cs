using System.Threading.Tasks;
using Portal.Services.Claims.Dtos;

namespace Portal.Services.Claims.CheckDuplicateClaimService
{
    public interface ICheckDuplicateClaimService
    {
        Task<CheckDuplicateResponseDto> IsDuplicateClaim(CheckDuplicateRequestDto checkDuplicateRequestDto);
    }
}