using System.Collections.Generic;

namespace Portal.Services.Documents.Dtos
{
    public class DocumentNameResponseDto
    {
        public int StatusCode { get; set; }
        public string ResponseMessage { get; set; }
        public List<DocumentNameDto> DocumentNames { get; set; }
    }
}