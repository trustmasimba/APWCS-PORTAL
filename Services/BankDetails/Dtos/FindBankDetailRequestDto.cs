namespace Portal.Services.BankDetails.Dtos
{
    public class FindBankDetailRequestDto
    {
        public long BpNumber { get; set; }
        public string SchemeType { get; set; }
    }
}