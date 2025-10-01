using Portal.Services.BankDetails.Dtos;

namespace Portal.Services.BankDetails.FindBankDetailsService
{
    public interface IFindBankDetailsService
    {
        BankDetailResponseDto FindBankDetails(string accessToken, FindBankDetailRequestDto findBankDetailRequestDto);
    }
}