using System.Net.Http;
using Microsoft.AspNetCore.Http;
using Portal.Claims.Dtos;
using Portal.Services.Claims.Dtos;

namespace Portal.Services.PreparedMemberClaimObject
{
    public interface IPreparedMemberClaimObjectService
    {
        SaveClaimRequestDto PreparedMemberClaimObject(
            HttpContext httpContext,
            SaveMemberClaimRequestDto saveMemberClaimRequestDto);
    }
}