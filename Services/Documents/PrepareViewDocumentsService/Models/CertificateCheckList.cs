namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class CertificateCheckList
    {
        public string SSRnumber { get; set; }

        public string TradeName { get; set; }

        //public string SSRnumber { get; set; }
        //public string SSRnumber { get; set; }
        ////public string SSRnumber { get; set; }
        public string ValidityStartDate { get; set; }
        public string ValidityEndDate { get; set; }
        public string CommencementDate { get; set; }
        public string ClosingDate { get; set; }
    }
}