namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class EmployerEstimateBillResponse
    {
        //[Key]
        //public long BPNumber { get; set; }
        public string SSRNumber { get; set; }

        //public string TradeName { get; set; }

        //public Int64 IndustryCode { get; set; }

        public decimal APWCS { get; set; }

        public decimal POBS { get; set; }
        //public string Period { get; set; }
        //public DateTime StartDate { get; set; }
        //public DateTime EndDate { get; set; }

        //public decimal CurrentBalance { get; set; }
    }
}