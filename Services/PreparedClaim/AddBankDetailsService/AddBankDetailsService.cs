using Newtonsoft.Json;
using Portal.Services.BankDetails.Dtos;
using Portal.Services.PreparedClaim.Dtos;

namespace Portal.Services.PreparedClaim.AddBankDetailsService
{
    public class AddBankDetailsService : IAddBankDetailsService
    {
        public string AddBankDetails(string preparedClaim, SaveBankDetailsRequestDto saveBankDetailsRequestDto)
        {
            PreparedClaimDto preparedClaimDto = JsonConvert.DeserializeObject<PreparedClaimDto>(preparedClaim);

            saveBankDetailsRequestDto.SchemeType = "POBS";
            saveBankDetailsRequestDto.BusinessPartnerNumber = preparedClaimDto.BeneficiaryDto.DependentBpNumber;

            preparedClaimDto.SaveBankDetailsRequestDto = saveBankDetailsRequestDto;

            return JsonConvert.SerializeObject(preparedClaimDto);
        }
    }
}