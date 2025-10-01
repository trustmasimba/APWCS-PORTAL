namespace Portal.Services.BankDetails.Dtos
{
    public class BankDetailDto
    {
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchCode { get; set; }
        public string SchemeType { get; set; }
        public string BranchName { get; set; }
        public string AccountNumber { get; set; }
        public int BankPrioritySequence { get; set; }
        public long BusinessPartnerNumber { get; set; }
    }
}