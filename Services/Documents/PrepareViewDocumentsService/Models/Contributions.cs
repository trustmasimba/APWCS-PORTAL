namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class Contributions
    {
        public string period { get; set; }
        public string ssrNumber { get; set; }
        public string tradeName { get; set; }
        public int employerBPNumber { get; set; }
        public decimal ContributionsAmount { get; set; }
        public float totalContributions { get; set; }
    }
}