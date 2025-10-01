using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Portal.Claims.Dtos;
using Portal.Claims.Enums;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.Documents.PrepareClaimSupportingDocuments
{
    public class PrepareClaimSupportingDocumentsService(IHttpContextAccessor httpContextAccessor) 
        : IPrepareClaimSupportingDocumentsService
    {
        public void PrepareClaimSupportingDocuments(string documentTitleTypes, IFormFileCollection formFileCollection)
        {
            ISession session = httpContextAccessor.HttpContext!.Session;
            
            string principalMemberString = session.GetString(ClaimSessionVariables.PrincipalMember);
            FindPrincipalMemberResponseDto findPrincipalMemberResponseDto = 
                JsonConvert.DeserializeObject<FindPrincipalMemberResponseDto>(principalMemberString!);
            
            string nonMemberClaimString = session.GetString(ClaimSessionVariables.NonMemberClaim);
            NonMemberClaimHeaderRequestDto nonMemberClaimHeaderRequestDto =
                JsonConvert.DeserializeObject<NonMemberClaimHeaderRequestDto>(nonMemberClaimString!);

            List<DocumentTitleTypeDto> documentTitleTypeDtos =
                JsonConvert.DeserializeObject<List<DocumentTitleTypeDto>>(documentTitleTypes);

            nonMemberClaimHeaderRequestDto.DependantDocumentDtos = formFileCollection
                .Select(formFile =>
                {
                    using MemoryStream memoryStream = new();
                    
                    formFile.CopyTo(memoryStream);

                    string fileName = formFile.FileName.Split(".")[0].ToLower();
                    
                    DocumentTitleTypeDto documentTitleTypeDto = documentTitleTypeDtos?
                        .Find(documentTitleTypeDto => documentTitleTypeDto.FileName
                            .Equals(fileName, StringComparison.CurrentCultureIgnoreCase));

                    if (documentTitleTypeDto == null)
                        throw new NullReferenceException("DocumentTitleTypeDto cannot be now.");

                    return new DependantDocumentDto
                    {
                        Deleted = "N",
                        Username = "",
                        SourceModule = "POBS",
                        DeletedBy = string.Empty,
                        VerifiedBy = string.Empty,
                        DateUploaded = DateTime.Now,
                        FileName = formFile.FileName,
                        DocumentNotes = string.Empty,
                        CancellationReason = string.Empty,
                        FileContent = memoryStream.ToArray(),
                        DocumentName = documentTitleTypeDto.FileTitle,
                        DocumentType = documentTitleTypeDto.DocumentType,
                        FileExtension = Path.GetExtension(formFile.FileName),
                        RegionCode = nonMemberClaimHeaderRequestDto.RegionCode,
                        DateDeleted = new DateTime(9999, 12, 31),
                        DateVerified = new DateTime(9999, 12, 31),
                        Reference = findPrincipalMemberResponseDto.PrincipalMemberDetails.SsnNumber,
                        SsnNumber = findPrincipalMemberResponseDto.PrincipalMemberDetails.SsnNumber,
                        BusinessPartnerNumber = findPrincipalMemberResponseDto.PrincipalMemberDetails.BpNumber
                    };
                })
                .ToList();

            string nonMemberClaimHeaderString = JsonConvert.SerializeObject(nonMemberClaimHeaderRequestDto);
            session.SetString(ClaimSessionVariables.NonMemberClaim, nonMemberClaimHeaderString);
        }
    }
}