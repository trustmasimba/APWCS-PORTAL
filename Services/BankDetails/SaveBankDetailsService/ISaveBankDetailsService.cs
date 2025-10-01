using Portal.Services.BankDetails.Dtos;

namespace Portal.Services.BankDetails.SaveBankDetailsService
{
    public interface ISaveBankDetailsService
    {
        BankDetailResponseDto SaveBankDetails(string accessToken, SaveBankDetailsRequestDto saveBankDetailsRequestDto);
    }
}