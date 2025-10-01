namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class InsertEERResult
    {
        public long? BusinessPartnerNumber { get; set; }
        public string SSRNumber { get; set; }
        public int? RowsAffected { get; set; }
        public string ErrorMessage { get; set; }
    }
}