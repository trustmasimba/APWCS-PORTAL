using System.Threading.Tasks;
using Portal.Claims.Dtos;

namespace Portal.Claims.Services.SaveNonMemberClaim
{
    public interface ISaveNonMemberClaimService
    {
        Task<InsertNonMemberClaimHeaderResponseDto> SaveNonMemberClaim(NonMemberClaimHeaderRequestDto nonMemberClaimHeaderRequestDto);
    }
}