using System.Collections.Generic;
using Portal.Services.Claims.Dtos;
using Portal.Services.Documents.Dtos;

namespace Portal.Services.Claims.PrepareNonMemberClaimObject
{
    public interface IPrepareNonMemberClaimObjectService
    {
        List<SaveClaimRequestDto> PrepareClaimObject(string accessToken, string preparedClaim,
            IEnumerable<DependantDocumentDto> dependantDocumentDtos);
    }
}