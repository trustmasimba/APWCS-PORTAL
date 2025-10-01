using System.Collections.Generic;
using System.Threading.Tasks;
using Portal.Claims.Dtos;

namespace Portal.Claims.Services.Find
{
    public interface IFindClaimsService
    {
        Task<IEnumerable<ClaimsResponseDto>> GetAllIndividualClaims(ClaimRequestDto claimRequest);
    }
}