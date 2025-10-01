using System;
using System.ComponentModel.DataAnnotations;
using Portal.CustomValidation;
using Portal.ManageEmployments.Models;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class Member
    {
        [Display(Name = "SSN Number")] public string SSNNumber { get; set; }

        [Display(Name = "Business Partner Number")]
        public long BusinessPartnerNumber { get; set; }

        [Required(ErrorMessage = "Title is required")]
        //[StringLength(5, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        [Display(Name = "Title :")]
        public string Title { get; set; }

        //public SelectList TitleSelectList { get; set; }

        [Required(ErrorMessage = "First Name is required.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        //[RegularExpression(@"^[a-zA-Z '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)('.-)")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [Display(Name = "First Name :")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Surname is required")]
        //[RegularExpression(@"^[a-zA-Z '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)('.-)")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [Display(Name = "Surname :")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        public string Surname { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z'.\s]{1,50}$", ErrorMessage = "Should not contain special characters.")]
        [Display(Name = "Other Name :")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        public string OtherName { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [Display(Name = "Gender :")]
        public string Sex { get; set; }

        //public SelectList SexSelectList { get; set; }

        [Required(ErrorMessage = "Birth Date is required")]
        [IsNotGreaterThanNow]
        [Display(Name = "Birth Date :")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Marital Status is required")]
        [Display(Name = "Marital Status :")]
        public string MaritalStatusCode { get; set; }
        //public SelectList MaritalStatusSelectList { get; set; }


        [Required(ErrorMessage = "Nationality is required")]
        [Display(Name = "Nationality :")]
        public int? NationalityCode { get; set; }
        //public SelectList NationalitySelectList { get; set; }


        [Required(ErrorMessage = "Citizenship is required")]
        [Display(Name = "Citizenship :")]
        public int? CitizenshipCode { get; set; }
        //public SelectList CitizenshipSelectList { get; set; }


        //public SelectList TypeOfPersonSelectList { get; set; }

        [Required(ErrorMessage = "Type of person is required")]
        [Display(Name = "Type Of Person :")]
        public int? TypeOfPerson { get; set; } = 0;

        [Required(ErrorMessage = "Starting Date is required")]
        [IsNotGreaterThanNow(ErrorMessage = "Starting Date must be less than or equal to Today's Date.")]
        [EmploymentAge]
        [IsLessThanCompanyRegistationDate]
        [Display(Name = "Starting Date :")]
        [DataType(DataType.Date)]

        public DateTime FromDate { get; set; } = DateTime.Today;


        //[Required]
        [Display(Name = "End Date :")]
        [DataType(DataType.Date)]
        public DateTime? ToDate { get; set; } = null;


        //[Required]
        //[StringLength(1, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Employment Type :")] public string EmploymentType { get; set; }


        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Works No :")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string WorksNumber { get; set; }


        //[StringLength(250, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Ministry :")] public string Ministry { get; set; }

        //public SelectList MinistrySelectList { get; set; }

        [Required(ErrorMessage = "Occupation is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Occupation :")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Occupation { get; set; }

        [Required(ErrorMessage = "Nature of employment is required")]
        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Nature Of Employment :")]
        public string NatureOfEmployment { get; set; }

        [Required(ErrorMessage = "Status of Employment is required")]
        //[StringLength(250, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Status Of Employment")]
        public string StatusOfEmployment { get; set; }

        [Display(Name = "Starting Salary:")]
        [Required(ErrorMessage = "Salary On Commencement is required.")]
        [Range(1.0, double.MaxValue, ErrorMessage = "The field {0} must be greater than {1}.")]
        //[RegularExpression(@"^[0-9]+(\.[0-9]{1,2})$", ErrorMessage = "Valid Starting salary number with maximum 2 decimal places.")]
        [IsValidDecimal(ErrorMessageResourceName = "Invalid Starting Salary Amount.")]
        public decimal SalaryOnCommencement { get; set; }

        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Work Station :")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string WorkStation { get; set; }


        [Required(ErrorMessage = "Physical Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Physical Address:")]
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

        [Required(ErrorMessage = "Town/City is required")]
        [Display(Name = "Town/City :")]
        public int? TownCode { get; set; }

        //public SelectList TownSelectList { get; set; }

        [Required(ErrorMessage = "Region is required")]
        [Display(Name = "Region :")]

        public string RegionCode { get; set; }

        //public SelectList RegionSelectList { get; set; }

        [Required(ErrorMessage = "Country is required")]
        [StringLength(3, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Country :")]
        public string CountryCode { get; set; }

        [Required(ErrorMessage = "Postal Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Postal Address:")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress1 { get; set; }

        [Required(ErrorMessage = "Postal Adddress is required")]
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
        public int? PostalTownCode { get; set; }

        [Required(ErrorMessage = "Region is required")]
        [Display(Name = "Region :")]
        public string PostalRegionCode { get; set; }

        [Required(ErrorMessage = "Country is required")]
        [StringLength(3, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Country :")]
        public string PostalCountryCode { get; set; }

        [Required(ErrorMessage = "Mobile Phone is required")]
        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [Display(Name = "Mobile phone :")]
        [RegularExpression(@"^0\d{9,9}$", ErrorMessage = "Input a valid phone number.")]
        public string MobilePhone { get; set; }

        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [RegularExpression(@"^0\d{5,10}$", ErrorMessage = "Input a valid phone number.")]
        [Display(Name = "Telephone Number :")]
        public string TelephoneNumber { get; set; }

        //[Required(ErrorMessage = "Email Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [Display(Name = "Email Address :")]
        [EmailAddress(ErrorMessage = "Not a valid email address")]
        public string EmailAddress { get; set; }

        //[Required(ErrorMessage = "I is required")]
        //[StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        //[Display(Name = "ID Type")]
        //public string IDType { get; set; }


        [Required(ErrorMessage = "ID Number is required")]
        [IdNumber]
        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [Display(Name = "ID Number :")]
        public string IDNumber { get; set; }

        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [Display(Name = "Birth Certificate No :")]
        public string BirthCertificateNumber { get; set; }

        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [Display(Name = "Passport No :")]
        public string PassportNumber { get; set; }

        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [Display(Name = "Drivers Licence No :")]
        public string DriversLicenceNumber { get; set; }

        //public DateTime RegistrationDate { get; set; }


        public class EmploymentAge : ValidationAttribute
        {
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                Person person = (Person)validationContext.ObjectInstance;

                if (person.BirthDate == null)
                    return new ValidationResult("Date of Birth is required.");

                TimeSpan age = person.FromDate - person.BirthDate;
                double preciseAge = age.Days / 365.25;

                return preciseAge >= 16 && preciseAge <= 65
                    ? ValidationResult.Success
                    : new ValidationResult("Person should be between 0 and 200 years.");
            }
        }

        public class IsLessThanCompanyRegistationDate : ValidationAttribute
        {
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                Person person = (Person)validationContext.ObjectInstance;

                if (person.FromDate == null)
                    return new ValidationResult("Start Date is required.");

                if (person.RegistrationDate == null) person.RegistrationDate = DateTime.Now.AddDays(1);

                return person.FromDate >= person.RegistrationDate
                    ? ValidationResult.Success
                    : new ValidationResult("Employee start date cannot be less that Employer registration date.");
            }
        }
    }
}