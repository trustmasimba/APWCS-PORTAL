using System.Collections.Generic;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class ContributionResponseDto
    {
        public int StatusCode { get; set; }
        public string ResponseMessage { get; set; }
        public decimal ContributionsTotal { get; set; }
        public IEnumerable<Contributions> Contributions { get; set; }
    }
}