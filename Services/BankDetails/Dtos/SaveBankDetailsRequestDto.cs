using System;

namespace Portal.Services.BankDetails.Dtos
{
    public class SaveBankDetailsRequestDto
    {
        public string BankCode { get; set; }
        public string Username { get; set; }
        public long UserId { get; set; } = 0;
        public string SchemeType { get; set; }
        public string BranchCode { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentDetails { get; set; }
        public long BusinessPartnerNumber { get; set; }
        public long LastUpdatedByUserId { get; set; } = 0;
        public DateTime DateCaptured { get; set; } = DateTime.Now;
        public DateTime DateLastUpdated { get; set; } = DateTime.Now;
    }

    public class DocumentDetail
    {
        public string Filename { get; set; }
        public string DocumentType { get; set; }
    }
}