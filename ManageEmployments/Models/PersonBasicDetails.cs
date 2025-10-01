using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ManageEmployments.Models
{
    public class PersonBasicDetails
    {
        [Display(Name = "Social Security Number :")]
        [Required(ErrorMessage = "Social Security Number is required")]
        public string SSNNumber { get; set; }

        [Display(Name = "Business Pertner Number :")]
        [Required(ErrorMessage = "Business Pertner Number is required")]
        public Int64 BusinessPartnerNumber { get; set; }

        [Display(Name = "National Identity Number :")]
        public string IDNumber { get; set; }

        [Display(Name = "ID Type :")]
       public string IDType { get; set; }

        [Display(Name = "Gender :")]
        public string Gender { get; set; }

        [Display(Name = "Birth Date :")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; } = System.DateTime.Today;

        [Display(Name = "Full Name :")]
        [Required(ErrorMessage = "Full Name is required")]
        public string FullName { get; set; }

        [Display(Name = "Address :")]
        public string Address { get; set; }
    }
}
