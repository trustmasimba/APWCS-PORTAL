namespace Portal.Services.BankDetails.Dtos
{
    public class BankDetailResponseDto
    {
        public int StatusCode { get; set; }
        public string ResponseMessage { get; set; }
        public BankDetailDto BeneficiaryBankDetails { get; set; }
    }
}