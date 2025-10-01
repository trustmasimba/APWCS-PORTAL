using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class Nationality
    {
        [Key] public short NationalityCode { get; set; }

        public string NationalityDescription { get; set; }
    }
}