using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class AnnualContributionRequestDto
    {
        [Required(ErrorMessage = "Year is required")]
        [StringLength(4, ErrorMessage = "The year must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        public string period { get; set; }

        public string ssnNumber { get; set; }
    }
}