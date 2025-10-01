using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class EmployerEstimateBillRequest
    {
        [Required(ErrorMessage = "Please select the period.")]
        public string SelectedPeriod { get; set; }
    }
}