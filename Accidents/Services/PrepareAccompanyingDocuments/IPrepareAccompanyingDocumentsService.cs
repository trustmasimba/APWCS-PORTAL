using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Portal.Accidents.Dtos;
using Portal.Services.Documents.Dtos;

namespace Portal.Accidents.Services.PrepareAccompanyingDocuments
{
    public interface IPrepareAccompanyingDocumentsService
    {
        List<DependantDocumentDto> PrepareAccompanyingDocuments(List<IFormFile> formFiles, AccidentRequestDto accidentRequestDto);
    }
}