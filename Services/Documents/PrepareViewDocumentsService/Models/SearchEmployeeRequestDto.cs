namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class SearchEmployeeRequestDto
    {
        public string IdNumber { get; set; }
        public string BpNumber { get; set; }
        public string SsnNumber { get; set; }
        public string ForeignIdNumber { get; set; }
    }
}