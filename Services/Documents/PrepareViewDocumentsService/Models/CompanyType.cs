using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class CompanyType
    {
        [Key] public string CompanyTypeCode { get; set; }

        public string CompanyTypeDescription { get; set; }
    }
}