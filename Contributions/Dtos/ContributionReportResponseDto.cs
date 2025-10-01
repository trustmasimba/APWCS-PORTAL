using Portal.Contributions.Models;
using Portal.Models;
using System.Collections.Generic;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Contributions.Dtos
{
    public class ContributionReportResponseDto : StatusResponse
    {
        public List<Contribution> Contributions { get; set; }
    }
}
