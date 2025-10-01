using System.Collections.Generic;
using Portal.Services.Claims.Dtos;

namespace Portal.Services.Claims.SaveClaimService
{
    public interface ISaveClaimService
    {
        SaveClaimResponseDto SaveClaim(string accessToken, List<SaveClaimRequestDto> saveClaimRequestDtos);
    }
}