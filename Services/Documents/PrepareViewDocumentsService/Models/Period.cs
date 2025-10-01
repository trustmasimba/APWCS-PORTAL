using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class Period
    {
        [Required] public int contribPeriod { get; set; }
    }
}