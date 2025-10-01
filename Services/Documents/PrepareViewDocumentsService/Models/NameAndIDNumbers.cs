using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class NameAndIDNumbers
    {
        [Display(Name = "Social Security Number :")]
        [Required(ErrorMessage = "Social Security Number is required")]
        public string SSNNumber { get; set; }

        [Display(Name = "Business Pertner Number :")]
        [Required(ErrorMessage = "Business Pertner Number is required")]
        public long BusinessPartnerNumber { get; set; }

        [Display(Name = "National Identity Number :")]
        //[Required(ErrorMessage = "National Identity Number is required")]
        public string IDNumber { get; set; }

        [Display(Name = "ID Type :")]
        //[Required(ErrorMessage = "National Identity Number is required")]
        public string IDType { get; set; }

        [Display(Name = "Gender :")]
        //[Required(ErrorMessage = "National Identity Number is required")]
        public string Gender { get; set; }


        //[Required(ErrorMessage = "Birth Date is required")]
        //[Min18YearsEdit]
        [Display(Name = "Birth Date :")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; } = DateTime.Today;

        [Display(Name = "Full Name :")]
        [Required(ErrorMessage = "Full Name is required")]
        public string FullName { get; set; }

        [Display(Name = "Address :")]
        //[Required(ErrorMessage = "Full Name is required")]
        public string Address { get; set; }
    }
}