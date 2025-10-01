using Portal.CustomValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.EmployerDetails.Models
{
    public class UpdateEmployerViewModel
    {
        [Key]

        [Display(Name = "BP Number")]
        public Int64 BusinessPartnerNumber { get; set; }

        [Display(Name = "SSR Number")]
        public string SSRNumber { get; set; }

        [Display(Name = "Employer Type:")]
       
        public string EmployerType { get; set; }
        
        [Display(Name = "Legal Name :")]
        [StringLength(60, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        public string LegalName { get; set; }

        [Display(Name = "Trade Name :")]
        [StringLength(60, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        
        public string TradeName { get; set; }

        [Display(Name = "Main Activity : ")]
        [StringLength(200, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
       
        public string MainBusinessActivity { get; set; }

        [IsNotGreaterThanNow]
        [Display(Name = "Start Date :")]
        [DataType(DataType.Date)]
        public DateTime? CommencementDate { get; set; } = System.DateTime.Today;


        [Display(Name = "Registration Date")]
        [IsNotGreaterThanNow]
        [DataType(DataType.Date)]
        public DateTime? RegistrationDate { get; set; }

        [Display(Name = "Industry Code :")]
        public string IndustryCode { get; set; }

        [Display(Name = "Company Type :")]
        public string CompanyType { get; set; }

        public string VoluntarySSN { get; set; }

        [Display(Name = "APWCS Employer : ")]
        public string WCIFEmployer { get; set; }

        [Display(Name = "Insurable Earnings - POBS")]
        [IsValidDecimal(ErrorMessageResourceName = "Invalid Insurable Earnings Amount.")]
        public decimal? NPSInsurableEarnings { get; set; }

        [Display(Name = "Total Wage Bill - APWCS :")]
        [Required(ErrorMessage = "Total Wage Bill - APWCS is required.")]
        [IsValidDecimal(ErrorMessageResourceName = "Invalid Total Wage Bill Amount.")]
        public decimal? WCIFWageBill { get; set; }

        [Display(Name = "Activity Status: ")]
        public string ActivityStatus { get; set; }

        [Display(Name = "APWCS Rate")]
        public string WCIFRate { get; set; }

        [Display(Name = "Zone Code :")]
        public string ZoneName { get; set; }

        [Display(Name = "Zone Name :")]
        public string ZoneCode { get; set; }


        [Display(Name = "Scheme: ")]
        public string SchemeType { get; set; }


        [Display(Name = "Total No. Workers POBS:")]
        public Int32? TotalNPSEmployees { get; set; }

        [Display(Name = "Total No. Workers APWCS :")]
        [Required(ErrorMessage = "Total No. Workers APWCS is required.")]
        public Int32? TotalWCIFEmployees { get; set; }

        [Required(ErrorMessage = "Physical Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Address1 { get; set; }

        [Required(ErrorMessage = "Physical Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Address2 { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Address3 { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Address4 { get; set; }

        [Display(Name = "Town/City :")]
        public Int16? City { get; set; }

        [Display(Name = "Region :")]
        public string RegionName { get; set; }

        [Display(Name = "Country :")]
        [Required(ErrorMessage = "Country is required")]
        public string CountryName { get; set; }

        [Required(ErrorMessage = "Postal Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress1 { get; set; }

        [Required(ErrorMessage = "Postal Address is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress2 { get; set; }
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress3 { get; set; }
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress4 { get; set; }

        [Required(ErrorMessage = "Town/City is required")]
        [Display(Name = "Town/City :")]
        public Int16? PostalTownCode { get; set; }

        [Display(Name = "Region :")]
        public string PostalRegion { get; set; }

        [Display(Name = "Country :")]
        [Required(ErrorMessage = "Country is required")]
        public string PostalCountry { get; set; }

        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Mobile phone :")]
        public string MobilePhone { get; set; }

        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Telephone Number :")]
        [Required(ErrorMessage = "Telephone number is required")]
        public string TelephoneNumber { get; set; }

        [Required(ErrorMessage = "Email Adddress is required")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [Display(Name = "Email Address :")]
        [EmailAddress(ErrorMessage = "Not a valid email address")]
        public string EmailAddress { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 3)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Website :")]
        public string Website { get; set; }

        [Display(Name = "Bank Name :")]
        [Required(ErrorMessage = "Bank Name is required")]
        public string BankName { get; set; }

        [Display(Name = "Branch")]
        [Required(ErrorMessage = "Branch is required")]
        public string BranchCode { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 5)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Account Number")]
        [Required(ErrorMessage = "Account Number is required")]
        public string AccountNumber { get; set; }
    }
}
