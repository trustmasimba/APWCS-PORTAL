using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class ValidateP4
    {
        public string SystemSSN { get; set; }
        public long PersonBP { get; set; }
        public string ErrorList { get; set; }

        [Key] public string HasErrors { get; set; }
    }
}