using System.Threading.Tasks;
using Portal.Services.Claims.Dtos;

namespace Portal.Services.Claims.FindClaimDuplicateByContributorId;

public interface IFindClaimDuplicateByContributorIdService
{
    Task<ClaimDuplicateResponseDto> FindClaimDuplicateByContributorId(string contributorId);
}