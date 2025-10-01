using Portal.CustomValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ManageEmployments.Models
{
    public class Employment
    {
        [Display(Name = "Business Partner Number")]
        public Int64 BPNumber { get; set; }

        [Display(Name = "Employment Sequence")]
        public Int64 EmploymentSeq { get; set; }


        [Display(Name = "Employer Business Partner Number")]
        public Int64 EmployerBPNumber { get; set; }


        [Display(Name = "Social Security Registration Number")]
        public string SSRNumber { get; set; }


        [Required(ErrorMessage = "Starting Date is required")]
        [IsNotGreaterThanNow(ErrorMessage = "Starting Date must be less than or equal to Today's Date.")]
        [Display(Name = "Starting Date :")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = System.DateTime.Today;


        //[Required]
        [Display(Name = "End Date :")]
        [DataType(DataType.Date)]
        public string EmploymentEndDate { get; set; } = "";


        [Display(Name = "GUID :")]
        public Guid EmpId { get; set; }

        
        ////[Required]
        //[StringLength(1, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        //[Display(Name = "Employment Type :")]
        //public string EmploymentType { get; set; }


        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Works No :")]
        public string WorksNumber { get; set; }


        [StringLength(250, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Ministry :")]
        public string Ministry { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Occupation :")]
        public string Occupation { get; set; }

        [Required(ErrorMessage = "Nature of employment is required")]
        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Nature Of Employment :")]
        public string NatureOfEmployment { get; set; }
        
        [Display(Name = "Nature Of Employment Description:")]
        public string EmploymentStatusDescription { get; set; }

        [Required(ErrorMessage = "Status of Employment is required")]
        [StringLength(250, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Status Of Employment")]
        public string StatusOfEmployment { get; set; }


        [Display(Name = "Status Of Employment Description")]
        public string NatureOfEmploymentDescription { get; set; }

        [Display(Name = "Currency")]
        public string Currency { get; set; }


        [Display(Name = "Starting Salary:")]
        [Required(ErrorMessage = "Salary On Commencement is required.")]
        //[RegularExpression(@"^[0-9]+(\.[0-9]{1,2})$", ErrorMessage = "Valid Decimal number with maximum 2 decimal places.")]
        [IsValidDecimal(ErrorMessageResourceName = "Invalid Salary Amount.")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public Decimal SalaryOnCommencement { get; set; }

          [StringLength(250, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Work Station :")]
        public string WorkStation { get; set; }



    }
}
