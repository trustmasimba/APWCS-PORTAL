using System.Collections.Generic;
using Portal.Services.Benefits.Dtos;

namespace Portal.Services.PreparedClaim.AddBeneficiaryService
{
    public interface IAddBeneficiaryService
    {
        string AddBeneficiary(string accessToken, string preparedClaim, BenefitRequestDto benefitRequestDto,
            List<BenefitDto> benefitDtos);
    }
}