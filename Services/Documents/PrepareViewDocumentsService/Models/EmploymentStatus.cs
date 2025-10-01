using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class EmploymentStatus
    {
        [Key] public string StatusOfEmploymentCode { get; set; }

        public string StatusOfEmploymentDescription { get; set; }
    }
}