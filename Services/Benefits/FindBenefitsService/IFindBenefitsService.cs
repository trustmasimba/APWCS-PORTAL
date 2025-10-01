using System.Collections.Generic;
using System.Threading.Tasks;
using Portal.Services.Benefits.Dtos;

namespace Portal.Services.Benefits.FindBenefitsService
{
    public interface IFindBenefitTypesService
    {
        List<BenefitDto> FindBenefitTypes(string accessToken, BenefitRequestDto benefitRequestDto);
    }
}