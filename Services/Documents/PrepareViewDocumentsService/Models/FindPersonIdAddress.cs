using System;
using System.ComponentModel.DataAnnotations;
using Portal.CustomValidation;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class FindPerson
    {
        [Key]
        [Display(Name = "SSN Number :")]
        [Required(ErrorMessage = "SSN Number is required")]
        public string SSNNumber { get; set; }

        [Display(Name = "BP Number :")]
        [Required(ErrorMessage = "BP Number is required")]
        public long BusinessPartnerNumber { get; set; }

        [Required(ErrorMessage = "Title is required")]
        // [StringLength(5, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        [Display(Name = "Title :")]
        public string Title { get; set; }

        // public SelectList TitleSelectList { get; set; }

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
            MinimumLength = 1)]
        [RegularExpression(@"^[a-zA-Z'.\s]{1,50}$", ErrorMessage = "Should not contain special characters.")]
        [Display(Name = "Other Name :")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        public string OtherName { get; set; }
        // public string CreationSource { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [Display(Name = "Gender :")]
        public string Sex { get; set; }

        // public SelectList SexSelectList { get; set; }

        [Required(ErrorMessage = "Birth Date is required")]
        [IsNotGreaterThanNow]
        [Display(Name = "Birth Date :")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; } = DateTime.Today;

        [Display(Name = "Birth Date")] public DateTime DeathDate { get; set; }

        [Required(ErrorMessage = "Marital Status is required")]
        [Display(Name = "Marital Status :")]
        public string MaritalStatusCode { get; set; }
        // public SelectList MaritalStatusSelectList { get; set; }


        [Required(ErrorMessage = "Nationality is required")]
        [Display(Name = "Nationality :")]
        public short? NationalityCode { get; set; }
        // public SelectList NationalitySelectList { get; set; }

        [Required(ErrorMessage = "Citizenship is required")]
        [Display(Name = "Citizenship :")]
        public short? CitizenshipCode { get; set; }
        // public SelectList CitizenshipSelectList { get; set; }
        //
        // public SelectList TypeOfPersonSelectList { get; set; }

        [Required(ErrorMessage = "Type of person is required")]
        [Display(Name = "Type Of Person :")]
        public short? TypeOfPerson { get; set; }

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
        public short? TownCode { get; set; }

        // public SelectList TownSelectList { get; set; }

        [Required(ErrorMessage = "Region is required")]
        [Display(Name = "Region :")]
        public string RegionCode { get; set; }

        // public SelectList RegionSelectList { get; set; }

        [Required(ErrorMessage = "Country is required")]
        [StringLength(3, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Country :")]
        public string CountryCode { get; set; }

        // public SelectList CountrySelectList { get; set; }

        [Required(ErrorMessage = "Postal Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Postal Address:")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress1 { get; set; }
        // public string AddressValidFromDate { get; set; }
        // public string AddressValidToDate { get; set; }

        [Required(ErrorMessage = "Postal Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Postal Address:")]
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

        [Required(ErrorMessage = "Email Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [Display(Name = "Email Address :")]
        [EmailAddress(ErrorMessage = "Not a valid email address")]
        public string EmailAddress { get; set; }

        [Required(ErrorMessage = "ID Number is required")]
        // [IdNumberEdit]
        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [Display(Name = "ID Number :")]
        public string IDNumber { get; set; }

        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,25}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Birth Certificate No :")]
        public string BirthCertificateNumber { get; set; }

        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,25}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Passport No :")]
        public string PassportNumber { get; set; }

        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,25}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Drivers Licence No :")]
        public string DriversLicenceNumber { get; set; }
    }
}