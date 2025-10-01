using System;
using System.ComponentModel.DataAnnotations;
using Portal.CustomValidation;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class EmployerViewModel
    {
        [Key] [Display(Name = "BP Number")] public long BusinessPartnerNumber { get; set; }

        [Display(Name = "SSR Number")] public string SSRNumber { get; set; }

        [Display(Name = "Employer Type:")]
        //[Required(ErrorMessage = "Employer Type is required")]
        public string EmployerType { get; set; }
        //public string SSN { get; set; }

        [Display(Name = "Legal Name :")]
        [StringLength(60, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        //[Required(ErrorMessage = "Legal Name is required")]
        public string LegalName { get; set; }

        [Display(Name = "Trade Name :")]
        [StringLength(60, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        //[Required(ErrorMessage = "Trade Name is required")]
        public string TradeName { get; set; }

        [Display(Name = "Main Activity : ")]
        [StringLength(200, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        //[Required(ErrorMessage = "Main Activity is required")]
        public string MainBusinessActivity { get; set; }

        //[Required(ErrorMessage = "Commencement Date is required")]
        [IsNotGreaterThanNow]
        [Display(Name = "Start Date :")]
        [DataType(DataType.Date)]
        public DateTime? CommencementDate { get; set; } = DateTime.Today;


        [Display(Name = "Registration Date")]
        //[Required(ErrorMessage = "Registration Date is required")]
        [IsNotGreaterThanNow]
        [DataType(DataType.Date)]
        public DateTime? RegistrationDate { get; set; }

        [Display(Name = "Industry Code :")]
        //[Required(ErrorMessage = "Industry Code is required")]
        public string IndustryCode { get; set; }

        [Display(Name = "Company Type :")]
        //[Required(ErrorMessage = "Company Type is required")]
        public string CompanyType { get; set; }

        public string VoluntarySSN { get; set; }


        //[Required(ErrorMessage = "Company Type is required")]
        [Display(Name = "APWCS Employer : ")] public string WCIFEmployer { get; set; }

        [Display(Name = "Insurable Earnings - POBS")]
        //[Required(ErrorMessage = "Insurable Earnings - POBS is required.")]
        //[RegularExpression(@"^[0-9]+(\.[0-9]{1,2})$", ErrorMessage = "Insurable Earnings - POBS with maximum 2 decimal places.")]
        [IsValidDecimal(ErrorMessageResourceName = "Invalid Insurable Earnings Amount.")]
        public decimal? NPSInsurableEarnings { get; set; }

        [Display(Name = "Total Wage Bill - APWCS :")]
        [Required(ErrorMessage = "Total Wage Bill - APWCS is required.")]
        //[RegularExpression(@"^[0-9]+(\.[0-9]{1,2})$", ErrorMessage = "Total Wage Bill - APWCS with maximum 2 decimal places.")]
        [IsValidDecimal(ErrorMessageResourceName = "Invalid Total Wage Bill Amount.")]
        public decimal? WCIFWageBill { get; set; }

        [Display(Name = "Activity Status: ")]
        //[Required(ErrorMessage = "Activity Status is required")]
        public string ActivityStatus { get; set; }

        [Display(Name = "APWCS Rate")] public string WCIFRate { get; set; }


        [Display(Name = "Zone Code :")] public string ZoneName { get; set; }

        [Display(Name = "Zone Name :")] public string ZoneCode { get; set; }


        [Display(Name = "Scheme: ")]
        //[Required(ErrorMessage = "Scheme is required")]
        public string SchemeType { get; set; }


        [Display(Name = "Total No. Workers POBS:")]
        //[Required(ErrorMessage = "Total No. Workers POBS is required.")]
        public int? TotalNPSEmployees { get; set; }

        [Display(Name = "Total No. Workers APWCS :")]
        [Required(ErrorMessage = "Total No. Workers APWCS is required.")]
        public int? TotalWCIFEmployees { get; set; }

        [Required(ErrorMessage = "Physical Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Address1 { get; set; }

        [Required(ErrorMessage = "Physical Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Address2 { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Address3 { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Address4 { get; set; }

        //[Required(ErrorMessage = "Town/City is required")]
        [Display(Name = "Town/City :")] public short? City { get; set; }

        [Display(Name = "Region :")] public string RegionName { get; set; }

        [Display(Name = "Country :")]
        [Required(ErrorMessage = "Country is required")]
        public string CountryName { get; set; }

        [Required(ErrorMessage = "Postal Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress1 { get; set; }

        [Required(ErrorMessage = "Postal Address is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress2 { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress3 { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress4 { get; set; }

        [Required(ErrorMessage = "Town/City is required")]
        [Display(Name = "Town/City :")]
        public short? PostalTownCode { get; set; }

        [Display(Name = "Region :")] public string PostalRegion { get; set; }

        [Display(Name = "Country :")]
        [Required(ErrorMessage = "Country is required")]
        public string PostalCountry { get; set; }

        //[Required(ErrorMessage = "Mobile Phone is required")]
        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Mobile phone :")]
        public string MobilePhone { get; set; }

        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Telephone Number :")]
        [Required(ErrorMessage = "Telephone number is required")]
        public string TelephoneNumber { get; set; }

        [Required(ErrorMessage = "Email Adddress is required")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [Display(Name = "Email Address :")]
        [EmailAddress(ErrorMessage = "Not a valid email address")]
        public string EmailAddress { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 3)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Website :")]
        public string Website { get; set; }

        [Display(Name = "Bank Name :")]
        [Required(ErrorMessage = "Bank Name is required")]
        public string BankName { get; set; }

        [Display(Name = "Branch")]
        [Required(ErrorMessage = "Branch is required")]
        public string BranchCode { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 5)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Account Number")]
        [Required(ErrorMessage = "Account Number is required")]
        public string AccountNumber { get; set; }

        //public List<IFormFile> FileUploads { set; get; }
    }
}