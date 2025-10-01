using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Portal.Claims.Dtos;
using Portal.Claims.Enums;
using Portal.Services.Claims.Dtos;
using Portal.Services.Documents.PrepareMemberClaimDocuments;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.PreparedMemberClaimObject
{
    public class PreparedMemberClaimObjectService : IPreparedMemberClaimObjectService
    {
        private readonly IPrepareMemberClaimDocumentsService _prepareMemberClaimDocumentsService;

        public PreparedMemberClaimObjectService(IPrepareMemberClaimDocumentsService prepareMemberClaimDocumentsService)
        {
            _prepareMemberClaimDocumentsService = prepareMemberClaimDocumentsService;
        }

        public SaveClaimRequestDto PreparedMemberClaimObject(
            HttpContext httpContext,
            SaveMemberClaimRequestDto saveMemberClaimRequestDto)
        {
            string causeOfClaim = httpContext.Session.GetString("cause-of-claim");

            FindPrincipalMemberResponseDto findPrincipalMemberResponseDto = GetPrincipalMember(httpContext);
            List<BeneficiaryBankDetailsRequestDto> beneficiaryBankDetailsRequestDtos =
                GetBeneficiaryBankDetails(httpContext, findPrincipalMemberResponseDto);

            SaveClaimRequestDto saveClaimRequestDto = new SaveClaimRequestDto
            {
                UserId = 0,
                Credits = 0,
                WithSp = "N",
                ClaimSeq = 1,
                Percentage = 0,
                Formula = null,
                PensionType = 0,
                BankCode = "10",
                DoubleOrphan = "N",
                RegionCode = "HRE",
                OfficeCode = "HRE",
                WciF14Reference = 1,
                SchemeType = "POBS",
                PayeeStatusCode = "ACT",
                RelationshipType = "SLF",
                TotalRate = decimal.Zero,
                DateReceived = DateTime.Now,
                RefundOption = string.Empty,
                OtherDocument = string.Empty,
                OverrideReason = string.Empty,
                AssignedAmount = decimal.Zero,
                Username = GetUsernameFromToken(httpContext),
                ClaimType = ResolveClaimReasonCode(causeOfClaim),
                StartDate = new DateTime(9999, 12, 31),
                DateOfEvent = new DateTime(9999, 12, 31),
                EffectiveDate = new DateTime(9999, 12, 31),
                PayeeStartDate = new DateTime(9999, 12, 31),
                PayeeBpNumber = 0,
                EndDate = new DateTime(9999, 12, 31),
                BranchCode = "02172",
                DateOfBirth = findPrincipalMemberResponseDto.PrincipalMemberDetails.BirthDate,
                CalculationProcedure = "",
                ClaimantBpNumber = findPrincipalMemberResponseDto.PrincipalMemberDetails.BpNumber,
                PayeeEndDate = new DateTime(9999, 12, 31),
                AccountNumber = "53543535",
                ContributorBpNumber = findPrincipalMemberResponseDto.PrincipalMemberDetails.BpNumber,
                LastPaymentDate = new DateTime(9999, 12, 31),
                LastSalary = findPrincipalMemberResponseDto.PrincipalMemberDetails.LastInsurableEarning,
                ContributionPeriod = findPrincipalMemberResponseDto.PrincipalMemberDetails.ContributionPeriod,
                LastEmployerBp = long.Parse(findPrincipalMemberResponseDto.PrincipalMemberDetails.LastEmployer),
                AverageInsurableEarnings =
                    findPrincipalMemberResponseDto.PrincipalMemberDetails.AnnualInsurableEarnings,
                Documents = null,
                DependantDocumentDtos = _prepareMemberClaimDocumentsService.PrepareMemberClaimDocuments(
                    httpContext,
                    saveMemberClaimRequestDto.Files),
                SaveMemberBankDetailsRequestDtos = beneficiaryBankDetailsRequestDtos
            };

            return saveClaimRequestDto;
        }

        private static List<BeneficiaryBankDetailsRequestDto> GetBeneficiaryBankDetails(
            HttpContext httpContext,
            FindPrincipalMemberResponseDto findPrincipalMemberResponseDto)
        {
            string stringifiedBeneficiaryBankDetails = httpContext.Session.GetString("beneficiary-bank-details");
            List<BeneficiaryBankDetailsRequestDto> beneficiaryBankDetailsRequestDtos = JsonConvert
                .DeserializeObject<List<BeneficiaryBankDetailsRequestDto>>(stringifiedBeneficiaryBankDetails);

            List<BeneficiaryBankDetailsRequestDto> banks = new();

            beneficiaryBankDetailsRequestDtos.ForEach(bankDetails =>
            {
                bankDetails.BusinessPartnerNumber = findPrincipalMemberResponseDto.PrincipalMemberDetails.BpNumber;
                
                banks.Add(bankDetails);
            });

            return banks;
        }

        private static FindPrincipalMemberResponseDto GetPrincipalMember(HttpContext httpContext)
        {
            string stringifiedPrincipalMember = httpContext.Session.GetString(ClaimSessionVariables.PrincipalMember);
            return JsonConvert.DeserializeObject<FindPrincipalMemberResponseDto>(stringifiedPrincipalMember);
        }

        private static string ResolveClaimReasonCode(string causeOfClaim)
        {
            return causeOfClaim.Equals("Invalidity") ? "NIP" : causeOfClaim.Equals("Death") ? "NFG" : "NRP";
        }

        private static string GetUsernameFromToken(HttpContext httpContext)
        {
            string serializedToken = httpContext.Session.GetString("access_token");
            
            JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
            SecurityToken securityToken = jwtSecurityTokenHandler.ReadToken(serializedToken);
            JwtSecurityToken jwtSecurityToken = jwtSecurityTokenHandler.ReadToken(serializedToken) as JwtSecurityToken;
            string fullname = jwtSecurityToken?.Claims.First(claim => claim.Type == "email").Value;

            return fullname;
        }
    }
}