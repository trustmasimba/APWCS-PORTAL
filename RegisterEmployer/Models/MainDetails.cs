using Portal.CustomValidation;
using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.RegisterEmployer.Models
{
    public class MainDetail
    {
        [Key]

        [Display(Name = "Employer Type:")]
        [Required(ErrorMessage = "Employer Type is required")]
        public string EmployerType { get; set; }

        [Display(Name = "Legal Name :")]
        [StringLength(60, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        [Required(ErrorMessage = "Legal Name is required")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        public string LegalName { get; set; }

        [Display(Name = "Trade Name :")]
        [StringLength(60, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        [Required(ErrorMessage = "Trade Name is required")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        public string TradeName { get; set; }

        [Display(Name = "Main Activity : ")]
        [StringLength(200, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        [Required(ErrorMessage = "Main Activity is required")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        public string MainBusinessActivity { get; set; }

        [Required(ErrorMessage = "Commencement Date is required")]
        [IsNotGreaterThanNow(ErrorMessage = "Start date cannot be greater than today's date.")]
        [Display(Name = "Start Date of First Employee(s):")]
        [DataType(DataType.Date)]
        public DateTime CommencementDate { get; set; } = System.DateTime.Today;

        [Display(Name = "Registration Date :")]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [Display(Name = "Industry Code :")]
        [Required(ErrorMessage = "Industry Code is required")]
        public string IndustryCode { get; set; }
        
        [Display(Name = "Currency")]
        [Required(ErrorMessage = "Currency is required")]
        public string Currency { get; set; }

        [Display(Name = "Company Type :")]
        [Required(ErrorMessage = "Company Type is required")]
        public string CompanyType { get; set; }

        public string VoluntarySSN { get; set; }

        [Required(ErrorMessage = "Company Type is required")]
        
       
        [Display(Name = "APWCS Employer : ")]
        public string WCIFEmployer { get; set; }

        [Display(Name = "Insurable Earnings - POBS")]
        [Required(ErrorMessage = "Total Wage bill is required.")]
        [Range(1, 1000000000, ErrorMessage = "Total wage bill should be greater than zero to a maximum of 1 000 000 00.00.")]
        [IsValidDecimal(ErrorMessage = "Invalid Insurable Earnings Amount.")]
        public decimal NPSInsurableEarnings { get; set; }

        [Display(Name = "Activity Status: ")]
        public string ActivityStatus { get; set; }

        [Display(Name = "Scheme: ")]
        public string SchemeType { get; set; }


        [Display(Name = "Total No. Workers POBS:")]
        [Range(1, 100000, ErrorMessage = "Total employee be number between 1 and  100000")]
        [Required(ErrorMessage = "Total No. Workers is required.")]
        public Int32 TotalNPSEmployees { get; set; }
    }
}
