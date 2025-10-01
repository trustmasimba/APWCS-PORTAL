using System.Collections.Generic;
using Portal.Services.Documents.Dtos;

namespace Portal.Services.Documents.PrepareViewDocumentsService
{
    public interface IPrepareViewDocumentsService
    {
        ViewDocumentsDto PrepareViewDocuments(IEnumerable<DocumentNameDto> documentNameDtos);
    }
}