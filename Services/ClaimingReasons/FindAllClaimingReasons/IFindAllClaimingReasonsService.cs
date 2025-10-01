using System.Collections.Generic;
using Portal.Services.ClaimingReasons.Dtos;

namespace Portal.Services.ClaimingReasons.FindAllClaimingReasons
{
    public interface IFindAllClaimingReasonsService
    {
        List<ClaimingReason> FindAllClaimingReasons();
    }
}