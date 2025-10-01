using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Portal.Services.BankDetails.Dtos;
using Portal.Services.Beneficiaries.Dtos;
using Portal.Services.Claims.Dtos;
using Portal.Services.Documents.Dtos;
using Portal.Services.PreparedClaim.Dtos;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.Documents.PrepareClaimDocumentsService
{
    public class PrepareClaimDocumentsService : IPrepareClaimDocumentsService
    {
        public List<DependantDocumentDto> PrepareClaimDocuments(PrepareClaimDocumentsDto prepareClaimDocumentsDto)
        {
            string preparedClaim = prepareClaimDocumentsDto.PreparedClaim;

            JwtSecurityTokenHandler jwtSecurityTokenHandler = new();

            JwtSecurityToken jwtSecurityToken =
                jwtSecurityTokenHandler.ReadJwtToken(prepareClaimDocumentsDto.AccessToken);

            BeneficiaryDto beneficiaryDto =
                JsonConvert.DeserializeObject<PreparedClaimDto>(preparedClaim).BeneficiaryDto;

            PrincipalMemberDetailsDto principalMemberDetailsDto =
                JsonConvert.DeserializeObject<PreparedClaimDto>(preparedClaim).FindPrincipalMemberResponseDto
                    .PrincipalMemberDetails;

            List<DependantDocumentDto> dependantDocumentDtos = prepareClaimDocumentsDto.FormFileCollection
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
                            Reference = beneficiaryDto.SsnNumber,
                            SsnNumber = principalMemberDetailsDto.SsnNumber,
                            FileExtension = Path.GetExtension(formFile.FileName),
                            DateDeleted = new DateTime(9999, 12, 31),
                            DateVerified = new DateTime(9999, 12, 31),
                            BusinessPartnerNumber = principalMemberDetailsDto.BpNumber,
                            DocumentName = Path.GetFileNameWithoutExtension(formFile.FileName),
                            Username = jwtSecurityToken.Claims.First(claim => claim.Type == "username").Value
                        };
                    }
                }).ToList();

            return AssignDocumentType(prepareClaimDocumentsDto.DocumentsDetails, dependantDocumentDtos);
        }

        private static List<DependantDocumentDto> AssignDocumentType(
            string documentsDetails,
            IEnumerable<DependantDocumentDto> dependantDocumentDtos)
        {
            if (documentsDetails == null) return new List<DependantDocumentDto>();

            List<DocumentDetail> documentDetails =
                JsonConvert.DeserializeObject<List<DocumentDetail>>(documentsDetails);

            return dependantDocumentDtos.Select(dependantDocumentDto =>
            {
                DocumentDetail localDocumentDetail = documentDetails
                    .Find(documentDetail => documentDetail.Filename.Equals(dependantDocumentDto.FileName));

                dependantDocumentDto.DocumentType = localDocumentDetail?.DocumentType;

                return dependantDocumentDto;
            }).ToList();
        }
    }
}