using Microsoft.AspNetCore.Http;
using Portal.Claims.Dtos;

namespace Portal.Claims.Services.PrepareNonMemberClaim
{
    public interface IPrepareNonMemberClaimService
    {
        NonMemberClaimHeaderRequestDto PrepareNonMemberClaim(NonMemberClaimRegistrationStages nonMemberClaimRegistrationStages);
    }
}
