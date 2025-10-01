using Microsoft.AspNetCore.Http;

namespace Portal.Accidents.Dtos
{
    public class APWCSUploadedDocument
    {
        public IFormFile File { get; set; }
        public string DocumentType { get; set; }
        public string Description { get; set; }
    }
}
