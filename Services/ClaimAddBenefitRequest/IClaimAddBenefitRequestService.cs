using Portal.Services.Benefits.Dtos;

namespace Portal.Services.ClaimAddBenefitRequest
{
    public interface IClaimAddBenefitRequestService
    {
        string AddBenefitRequest(string preparedClaim, BenefitRequestDto benefitRequestDto);
    }
}