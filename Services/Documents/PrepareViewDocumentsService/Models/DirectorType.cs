using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class DirectorType
    {
        [Key] public string Code { get; set; }

        public string CodeDescription { get; set; }
    }
}