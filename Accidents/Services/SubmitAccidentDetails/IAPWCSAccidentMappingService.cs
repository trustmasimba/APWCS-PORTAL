using System;
using System.Collections.Generic;
using System.Linq;
using Portal.Accidents.Dtos;
using Portal.Services.Documents.Dtos;
using Portal.Services.PreparedClaim.Dtos;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Accidents.Services.Mapping
{
    public interface IAPWCSAccidentMappingService
    {
        AccidentRequestDto MapToAccidentRequestDto(PreparedAPWCSClaimDto preparedClaim, List<DependantDocumentDto> documents);
    }
}
    