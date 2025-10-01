using System.Collections.Generic;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class DependantResponseDto
    {
        public IEnumerable<Dependant> dependants { get; set; }
        public int statusCode { get; set; }
        public string responseMessage { get; set; }
    }
}