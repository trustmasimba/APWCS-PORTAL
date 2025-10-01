namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class SchemeRates
    {
        public string SSRNumber { get; set; }
        public string IndustryCode { get; set; }
        public string WCIFRate { get; set; }
        public decimal PobsEERate { get; set; }
        public decimal PobsERRate { get; set; }
        public decimal PobsRate { get; set; }
        public decimal MaximumInsurableEarnings { get; set; }
    }
}