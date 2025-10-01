using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class InActiveEmp
    {
        [Key] public string SSNNumber { get; set; }

        public string Surname { get; set; }
        public string Firstname { get; set; }

        public string IdNumber { get; set; }

        public string Sex { get; set; }

        public string BirthDate { get; set; }

        public string Fromdate { get; set; }

        public string ToDate { get; set; }

        //public Int64 RowNum { get; set; }

        //public Int32 TotalCount { get; set; }
    }
}