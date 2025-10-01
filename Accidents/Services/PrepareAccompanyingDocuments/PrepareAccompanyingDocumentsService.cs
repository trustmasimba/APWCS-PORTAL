using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Portal.Accidents.Dtos;
using Portal.Services.Documents.Dtos;

namespace Portal.Accidents.Services.PrepareAccompanyingDocuments
{
    public class PrepareAccompanyingDocumentsService : IPrepareAccompanyingDocumentsService
    {
        public List<DependantDocumentDto> PrepareAccompanyingDocuments(List<IFormFile> formFiles, AccidentRequestDto accidentRequestDto)
        {
            return formFiles.Select(formFile =>
            {
                using (MemoryStream memoryStream = new())
                {
                    formFile.CopyTo(memoryStream);

                    return new DependantDocumentDto
                    {
                        Deleted = "N",
                        SourceModule = "APWCS",
                        DeletedBy = string.Empty,
                        VerifiedBy = string.Empty,
                        RegionCode = string.Empty,
                        DateUploaded = DateTime.Now,
                        DocumentType = string.Empty,
                        FileName = formFile.FileName,
                        DocumentNotes = string.Empty,
                        CancellationReason = string.Empty,
                        FileContent = memoryStream.ToArray(),
                        Reference = accidentRequestDto.Fatal,
                        SsnNumber = accidentRequestDto.Fatal,
                        FileExtension = Path.GetExtension(formFile.FileName),
                        DateDeleted = new DateTime(9999, 12, 31),
                        DateVerified = new DateTime(9999, 12, 31),
                        BusinessPartnerNumber = accidentRequestDto.ContributorBPNumber,
                        DocumentName = Path.GetFileNameWithoutExtension(formFile.FileName),
                        Username = ""
                    };
                }
            }).ToList();
        }
    }
}