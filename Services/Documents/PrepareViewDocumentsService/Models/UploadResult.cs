namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class UploadResult
    {
        public int ContributionsCount { get; set; }
        public int RowsAffected { get; set; }
        public long ErrorNumber { get; set; }
        public string ErrorMessage { get; set; }
    }
}