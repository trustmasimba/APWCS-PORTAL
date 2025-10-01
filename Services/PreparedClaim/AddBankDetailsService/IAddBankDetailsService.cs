using Portal.Services.BankDetails.Dtos;

namespace Portal.Services.PreparedClaim.AddBankDetailsService
{
    public interface IAddBankDetailsService
    {
        string AddBankDetails(string preparedClaim, SaveBankDetailsRequestDto saveBankDetailsRequestDto);
    }
}