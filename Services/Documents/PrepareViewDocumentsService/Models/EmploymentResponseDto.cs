using System.Collections.Generic;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class EmploymentResponseDto
    {
        public int StatusCode { get; set; }
        public string ResponseMessage { get; set; }
        public IEnumerable<Employmnt> Employments { get; set; }
    }
}