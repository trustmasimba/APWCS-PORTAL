using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class ActiveEmp
    {
        public long EmployerBusinessPartnerNumber { get; set; }

        [Key] public string SSNNumber { get; set; }

        public string Surname { get; set; }
        public string Firstname { get; set; }

        public string WorksNumber { get; set; }
        public string Sex { get; set; }

        public string BirthDate { get; set; }

        public string IdNumber { get; set; }

        public string Fromdate { get; set; }
    }
}