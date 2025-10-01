using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Contributions.Dtos
{
    public class ContributionCeilingResponseDto : StatusResponse
    {
        public MaximumInsurablEarning maximumInsurablEarning { get; set; }
    }
}
