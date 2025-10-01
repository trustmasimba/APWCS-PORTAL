using System.Threading.Tasks;
using Portal.Services.Claims.Dtos;

namespace Portal.Services.Claims.SaveMemberClaimService
{
    public interface ISaveMemberClaimService
    {
        Task<SaveClaimResponseDto> SaveMemberClaim(SaveClaimRequestDto saveClaimRequestDto);
    }
}