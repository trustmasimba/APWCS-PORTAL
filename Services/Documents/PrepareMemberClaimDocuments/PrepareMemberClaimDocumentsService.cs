using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Portal.Claims.Enums;
using Portal.Services.Documents.Dtos;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.Documents.PrepareMemberClaimDocuments
{
    public class PrepareMemberClaimDocumentsService : IPrepareMemberClaimDocumentsService
    {
        public List<DependantDocumentDto> PrepareMemberClaimDocuments(
            HttpContext httpContext, 
            IFormFileCollection formFileCollection)
        {
            string stringifiedPrincipalMember = httpContext.Session.GetString(ClaimSessionVariables.PrincipalMember);
            FindPrincipalMemberResponseDto principalMember = 
                JsonConvert.DeserializeObject<FindPrincipalMemberResponseDto>(stringifiedPrincipalMember);

            List<DependantDocumentDto> dependantDocumentDtos = formFileCollection
                .Select(formFile =>
                {
                    using (MemoryStream memoryStream = new())
                    {
                        formFile.CopyTo(memoryStream);

                        return new DependantDocumentDto
                        {
                            Deleted = "N",
                            SourceModule = "POBS",
                            DeletedBy = string.Empty,
                            VerifiedBy = string.Empty,
                            RegionCode = string.Empty,
                            DateUploaded = DateTime.Now,
                            DocumentType = string.Empty,
                            FileName = formFile.FileName,
                            DocumentNotes = string.Empty,
                            CancellationReason = string.Empty,
                            FileContent = memoryStream.ToArray(),
                            Reference = "",
                            FileExtension = Path.GetExtension(formFile.FileName),
                            DateDeleted = new DateTime(9999, 12, 31),
                            DateVerified = new DateTime(9999, 12, 31),
                            BusinessPartnerNumber = principalMember.PrincipalMemberDetails.BpNumber,
                            SsnNumber = principalMember.PrincipalMemberDetails.SsnNumber,
                            DocumentName = Path.GetFileNameWithoutExtension(formFile.FileName),
                            Username = ""
                        };
                    }
                }).ToList();

            return dependantDocumentDtos;
        }
    }
}