using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class AccountInputModel
    {
        //[CheckDate(ErrorMessage = "Enter date")]
        [Required(ErrorMessage = "Start date and time cannot be empty")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        //[CheckDate(ErrorMessage = "Enter date")]
        [Required(ErrorMessage = "End date and time cannot be empty")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }   

        public int Year { get; set; }
        public string EmployerStatementCurrency { get; set; }

        //public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        //{
        //    List<ValidationResult> results = new List<ValidationResult>();

        //    if (StartDate < DateTime.Now)
        //    {
        //        results.Add(new ValidationResult("Start date and time must be greater than current time", new[] { "StartDateTime" }));
        //    }

        //    if (EndDate <= StartDate)
        //    {
        //        results.Add(new ValidationResult("EndDateTime must be greater that StartDateTime", new[] { "EndDateTime" }));
        //    }

        //    return results;
        //}
    }
}