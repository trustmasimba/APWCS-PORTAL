namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class CheckP4UploadTOT
    {
        //public Int64 BusinessPartnerNumber { get; set; } 
        public string Period { get; set; }

        public string SSRNumber { get; set; }

        public int EmpCount { get; set; }

        public decimal NPSInsurableEarningsTOT { get; set; }

        public decimal NPSContributionsTOT { get; set; }
        public decimal BasicWCIFTOT { get; set; }

        public decimal ActualInsurableEarningsTOT { get; set; }
    }
}