using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class isValidResult
    {
        [Key] public string IsValidEmployer { get; set; }

        public string IsValidEmployee { get; set; }
        public string IsValidPayment { get; set; }
    }
}