using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Portal.Claims.Dtos;
using Portal.Claims.Enums;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Claims.Services.PrepareNonMemberClaim
{
    public class PrepareNonMemberClaimService(
        IHttpContextAccessor httpContextAccessor,
        ILogger<PrepareNonMemberClaimService> logger) : IPrepareNonMemberClaimService
    {
        public NonMemberClaimHeaderRequestDto PrepareNonMemberClaim(
            NonMemberClaimRegistrationStages nonMemberClaimRegistrationStages)
        {
            HttpContext httpContext = httpContextAccessor.HttpContext;

            if (httpContext == null)
            {
                throw new NullReferenceException("HttpContext object null");
            }

            if (nonMemberClaimRegistrationStages == NonMemberClaimRegistrationStages.PRINCIPAL_MEMBER_MAIN_DETAILS)
            {
                string principalMemberString = httpContext.Session.GetString(ClaimSessionVariables.PrincipalMember);

                FindPrincipalMemberResponseDto findPrincipalMemberResponseDto =
                    JsonConvert.DeserializeObject<FindPrincipalMemberResponseDto>(principalMemberString!);

                NonMemberClaimHeaderRequestDto nonMemberClaimHeaderRequestDto = new ()
                {
                    UserId = 0,
                    Credits = 0,
                    WithSP = "N",
                    ClaimSeq = 1,
                    Percentage = 0,
                    Formula = null,
                    PensionType = 0,
                    BankCode = null,
                    DoubleOrphan = "N",
                    RegionCode = "HRE",
                    OfficeCode = "HRE",
                    PayeeBpNumber =  0,
                    WCIF14Reference = 1,
                    SchemeType = "POBS",
                    PayeeStatusCode = "ACT",
                    RelationshipType = null,
                    TotalRate = decimal.Zero,
                    DateReceived = DateTime.Now,
                    RefundOption = string.Empty,
                    OtherDocument = string.Empty,
                    OverrideReason = string.Empty,
                    AssignedAmount = decimal.Zero,
                    Username = "Portal Non Member User",
                    ClaimType = ResolveClaimReasonCode(httpContext),
                    StartDate = new DateTime(9999, 12, 31),
                    PayeeStartDate = new DateTime(9999, 12, 31),
                    EndDate = new DateTime(9999, 12, 31),
                    BranchCode = null,
                    CalculationProcedure = null,
                    ClaimantBPNumber = 0,
                    LastPaymentDate = new DateTime(9999, 12, 31),
                    PayeeEndDate = new DateTime(9999, 12, 31),
                    AccountNumber = null,
                    DateOfBirth = findPrincipalMemberResponseDto.PrincipalMemberDetails.BirthDate,
                    ContributorIdNumber = findPrincipalMemberResponseDto.PrincipalMemberDetails.IdNumber,
                    ContributorBpNumber = findPrincipalMemberResponseDto.PrincipalMemberDetails.BpNumber,
                    LastSalary = findPrincipalMemberResponseDto.PrincipalMemberDetails.LastInsurableEarning,
                    ContributionPeriod = findPrincipalMemberResponseDto.PrincipalMemberDetails.ContributionPeriod,
                    LastEmployerBP = long.Parse(findPrincipalMemberResponseDto.PrincipalMemberDetails.LastEmployer),
                    AverageInsurableEarnings = findPrincipalMemberResponseDto.PrincipalMemberDetails.AnnualInsurableEarnings,
                    Documents = null,
                    DependantDocumentDtos = null,
                    BeneficiaryBankDetailsRequestDtos = null
                };

                string nonMemberClaimHeaderRequestDtoString = JsonConvert.SerializeObject(nonMemberClaimHeaderRequestDto);
                httpContext.Session.SetString(ClaimSessionVariables.NonMemberClaim, nonMemberClaimHeaderRequestDtoString);
            }
            else if (nonMemberClaimRegistrationStages == NonMemberClaimRegistrationStages.SAVE_CLAIM)
            {
                DateTime dateOfEvent = DateTime.Now;
                
                ISession session = httpContext.Session;

                if (session.GetString(ClaimSessionVariables.DateOfEvent) is not null)
                {
                    CultureInfo cultureInfo = CultureInfo.InvariantCulture;
                    string dateOfEventString = session.GetString(ClaimSessionVariables.DateOfEvent);
                    dateOfEvent = DateTime.ParseExact(dateOfEventString!, "mm/dd/yyyy", cultureInfo);
                }
                
                string claimReason = session.GetString(ClaimSessionVariables.ClaimReason);

                bool isSelf = !claimReason!.Equals(nameof(ClaimReasonType.Death));

                string principalMemberString = session.GetString(ClaimSessionVariables.PrincipalMember);

                FindPrincipalMemberResponseDto findPrincipalMemberResponseDto =
                    JsonConvert.DeserializeObject<FindPrincipalMemberResponseDto>(principalMemberString!);

                PrincipalMemberDetailsDto principalMemberDetailsDto = 
                    findPrincipalMemberResponseDto.PrincipalMemberDetails;

                string nonMemberClaimHeaderString = session.GetString(ClaimSessionVariables.NonMemberClaim);
                NonMemberClaimHeaderRequestDto nonMemberClaimHeaderRequestDto =
                    JsonConvert.DeserializeObject<NonMemberClaimHeaderRequestDto>(nonMemberClaimHeaderString!);

                long referenceNumber = long.Parse(session.GetString(ClaimSessionVariables.ReferenceNumber)!);
                int reasonForClaimCode = int.Parse(session.GetString(ClaimSessionVariables.ClaimReasonCode!)!);
                
                List<BeneficiaryBankDetailsRequestDto> beneficiaryBankDetailsRequestDtos =
                    nonMemberClaimHeaderRequestDto.BeneficiaryBankDetailsRequestDtos;

                List<BeneficiaryPersonDto> beneficiaryPersonDtos = nonMemberClaimHeaderRequestDto.BeneficiaryPersonDtos;
                BeneficiaryPersonDto beneficiaryPersonDto = beneficiaryPersonDtos[0];

                nonMemberClaimHeaderRequestDto.RelationshipType = isSelf
                    ? "SLF"
                    : beneficiaryPersonDto.RelationshipTypeCode;
                nonMemberClaimHeaderRequestDto.DateOfEvent = dateOfEvent;
                nonMemberClaimHeaderRequestDto.EffectiveDate = dateOfEvent;
                nonMemberClaimHeaderRequestDto.CalculationReference = referenceNumber;
                nonMemberClaimHeaderRequestDto.ReasonForClaimCode = reasonForClaimCode;
                nonMemberClaimHeaderRequestDto.BankCode = beneficiaryBankDetailsRequestDtos[0].BankCode;
                nonMemberClaimHeaderRequestDto.BranchCode = beneficiaryBankDetailsRequestDtos[0].BankCode;
                nonMemberClaimHeaderRequestDto.AccountNumber = beneficiaryBankDetailsRequestDtos[0].AccountNumber;

                List<DependantDocumentDto> dependantDocumentDtos = nonMemberClaimHeaderRequestDto.DependantDocumentDtos;
                foreach (DependantDocumentDto dependantDocumentDto in dependantDocumentDtos)
                {
                    dependantDocumentDto.Reference = referenceNumber.ToString();
                    dependantDocumentDto.Username = beneficiaryPersonDto.MobilePhone;
                }

                string username = isSelf
                    ? principalMemberDetailsDto.FirstName + " " + principalMemberDetailsDto.Surname
                    : beneficiaryPersonDto.FirstName + " " + beneficiaryPersonDto.Surname;

                nonMemberClaimHeaderRequestDto.Username = username;
                nonMemberClaimHeaderRequestDto.PayeeIdNumber = beneficiaryPersonDto.IdNumber;

                foreach (BeneficiaryBankDetailsRequestDto beneficiaryBankDetailsRequestDto in beneficiaryBankDetailsRequestDtos)
                {
                    beneficiaryBankDetailsRequestDto.CalculationReference = referenceNumber;
                    beneficiaryBankDetailsRequestDto.Username = beneficiaryPersonDto.MobilePhone;
                }

                foreach (BeneficiaryPersonDto beneficiaryPersonDto1 in beneficiaryPersonDtos)
                {
                    beneficiaryPersonDto1.CalculationReference = referenceNumber;
                }
                
                return nonMemberClaimHeaderRequestDto;
            }

            return new();
        }

        private static string ResolveClaimReasonCode(HttpContext httpContext)
        {
            string claimReason = httpContext.Session.GetString(ClaimSessionVariables.ClaimReason);

            if (claimReason is null)
            {
                throw new Exception("Claim reason required");
            }

            return claimReason.Equals("Invalidity") ? "NIP" : claimReason.Equals("Death") ? "NFG" : "NRP";
        }

        // private static BeneficiaryPersonalDetailsDto getBeneficiaryPersonalDetailsDto(HttpContext httpContext)
        // {
        //     const string beneficiaryPersonalDetailsName = ClaimSessionVariables.BeneficiaryPersonalDetails;
        //     string stringifiedBeneficiaryPersonalDetailsRequestDtos =
        //         httpContext.Session.GetString(beneficiaryPersonalDetailsName);
        //
        //     return JsonConvert
        //             .DeserializeObject<BeneficiaryPersonalDetailsDto>(stringifiedBeneficiaryPersonalDetailsRequestDtos);
        // }
    }
}
