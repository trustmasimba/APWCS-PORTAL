using System;
using System.Collections.Generic;
using Portal.Services.BankDetails.Dtos;
using Portal.Services.Beneficiaries.Dtos;
using Portal.Services.Benefits.Dtos;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.PreparedClaim.Dtos
{
    public class PreparedClaimDto
    {
        public string CauseOfClaim { get; set; }
        public DateTime DateOfEvent { get; set; }
        public BankDetailDto BankDetails { get; set; }
        public List<BenefitDto> BenefitDtos { get; set; }
        public BeneficiaryDto BeneficiaryDto { get; set; }
        public string CauseOfClaimDescription { get; set; }
        public SaveBankDetailsRequestDto SaveBankDetailsRequestDto { get; set; }
        public FindPrincipalMemberResponseDto FindPrincipalMemberResponseDto { get; set; }
    }
}