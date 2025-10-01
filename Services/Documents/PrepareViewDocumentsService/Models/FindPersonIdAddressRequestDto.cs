namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class FindPersonIdAddressRequestDto
    {
        public string IdNumber { get; set; }
        public string BpNumber { get; set; }
        public string SsnNumber { get; set; }
    }
}