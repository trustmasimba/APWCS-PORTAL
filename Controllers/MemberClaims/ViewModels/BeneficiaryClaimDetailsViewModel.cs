using System.Collections.Generic;
using Portal.Services.Benefits.Dtos;
using Portal.Services.PreparedClaim.Dtos;

namespace Portal.Controllers.MemberClaims.ViewModels
{
    public class BeneficiaryClaimDetailsViewModel
    {
        public List<BenefitDto> BenefitDtos { get; set; }
        public PreparedClaimDto PreparedClaimDto { get; set; }
    }
}