using System.Collections.Generic;
using Portal.Services.Claims.Dtos;
using Portal.Services.Documents.Dtos;

namespace Portal.Services.Documents.PrepareClaimDocumentsService
{
    public interface IPrepareClaimDocumentsService
    {
        List<DependantDocumentDto> PrepareClaimDocuments(PrepareClaimDocumentsDto prepareClaimDocumentsDto);
    }
}