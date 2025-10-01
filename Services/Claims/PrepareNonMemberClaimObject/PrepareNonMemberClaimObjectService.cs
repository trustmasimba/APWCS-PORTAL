using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using Newtonsoft.Json;
using Portal.Services.BankDetails.Dtos;
using Portal.Services.Beneficiaries.Dtos;
using Portal.Services.Benefits.Dtos;
using Portal.Services.Claims.Dtos;
using Portal.Services.Claims.PrepareNonMemberClaimObject;
using Portal.Services.Documents.Dtos;
using Portal.Services.PreparedClaim.Dtos;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.Claims.PrepareNonMemberClaimObjectService
{
    public class PrepareNonMemberClaimObjectService : IPrepareNonMemberClaimObjectService
    {
        public List<SaveClaimRequestDto> PrepareClaimObject(
            string accessToken,
            string preparedClaim,
            IEnumerable<DependantDocumentDto> dependantDocumentDtos)
        {
            JwtSecurityTokenHandler jwtSecurityTokenHandler = new();
            JwtSecurityToken jwtSecurityToken = jwtSecurityTokenHandler.ReadJwtToken(accessToken);

            string username = jwtSecurityToken.Claims.First(claim => claim.Type == "username").Value;

            PreparedClaimDto preparedClaimDto = JsonConvert.DeserializeObject<PreparedClaimDto>(preparedClaim);

            List<BenefitDto> benefitDtos = preparedClaimDto.BenefitDtos;
            BeneficiaryDto beneficiaryDto = preparedClaimDto.BeneficiaryDto;

            PrincipalMemberDetailsDto principalMemberDetailsDto =
                preparedClaimDto.FindPrincipalMemberResponseDto.PrincipalMemberDetails;

            SaveBankDetailsRequestDto saveBankDetailsRequestDto =
                UpdateBankDetailsRequestDto(username, preparedClaimDto.SaveBankDetailsRequestDto);

            return benefitDtos.Select(localBenefitDto =>
            {
                return new SaveClaimRequestDto
                {
                    UserId = 0,
                    Credits = 0,
                    WithSp = "N",
                    ClaimSeq = 1,
                    Percentage = 0,
                    PensionType = 0,
                    DoubleOrphan = "N",
                    RegionCode = "HRE",
                    OfficeCode = "HRE",
                    WciF14Reference = 1,
                    SchemeType = "POBS",
                    Username = username,
                    PayeeStatusCode = "ACP",
                    DateReceived = DateTime.Now,
                    RefundOption = string.Empty,
                    OtherDocument = string.Empty,
                    OverrideReason = string.Empty,
                    Formula = localBenefitDto.Formula,
                    ClaimType = localBenefitDto.BenefitCode,
                    StartDate = preparedClaimDto.DateOfEvent,
                    TotalRate = localBenefitDto.PensionAmount,
                    DateOfEvent = preparedClaimDto.DateOfEvent,
                    EffectiveDate = preparedClaimDto.DateOfEvent,
                    PayeeStartDate = preparedClaimDto.DateOfEvent,
                    BankCode = saveBankDetailsRequestDto.BankCode,
                    RelationshipType = beneficiaryDto.Relationship,
                    AssignedAmount = localBenefitDto.PensionAmount,
                    PayeeBpNumber = beneficiaryDto.DependentBpNumber,
                    EndDate = new DateTime(9999, 12, 31),
                    BranchCode = saveBankDetailsRequestDto.BranchCode,
                    DateOfBirth = principalMemberDetailsDto.BirthDate,
                    CalculationProcedure = localBenefitDto.BenefitCode,
                    ClaimantBpNumber = beneficiaryDto.DependentBpNumber,
                    PayeeEndDate = new DateTime(9999, 12, 31),
                    AccountNumber = saveBankDetailsRequestDto.AccountNumber,
                    ContributorBpNumber = principalMemberDetailsDto.BpNumber,
                    LastPaymentDate = new DateTime(9999, 12, 31),
                    LastSalary = principalMemberDetailsDto.LastInsurableEarning,
                    ContributionPeriod = principalMemberDetailsDto.ContributionPeriod,
                    LastEmployerBp = long.Parse(principalMemberDetailsDto.LastEmployer),
                    AverageInsurableEarnings = principalMemberDetailsDto.AnnualInsurableEarnings,
                    Documents = string.Join(",", benefitDtos
                        .Select(benefitDto => benefitDto.BenefitCode)
                        .ToList()),

                    DependantDocumentDtos = dependantDocumentDtos,
                    SaveBeneficiaryBankDetailsRequestDto = null  //preparedClaimDto.SaveBankDetailsRequestDto
                };
            }).ToList();
        }

        private static SaveBankDetailsRequestDto UpdateBankDetailsRequestDto(
            string username,
            SaveBankDetailsRequestDto saveBankDetailsRequestDto)
        {
            saveBankDetailsRequestDto.Username = username;

            return saveBankDetailsRequestDto;
        }
    }
}