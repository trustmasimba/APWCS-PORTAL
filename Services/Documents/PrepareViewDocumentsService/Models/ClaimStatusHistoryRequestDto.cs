namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class ClaimStatusHistoryRequestDto
    {
        public long contributorBp { get; set; }
        public int ClaimSequence { get; set; }
        public string ClaimTypeCode { get; set; }
    }
}