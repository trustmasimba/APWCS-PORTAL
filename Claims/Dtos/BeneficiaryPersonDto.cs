using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Portal.CustomValidation;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Dtos
{
    /// <summary>
    /// PersonResponseDto class
    /// </summary>
    public class BeneficiaryPersonDto
    {
        //internal object businessPartnerNumber;
        //internal object ssnNumber;

        /// <summary>
        ///     Person's ssnNumber
        /// </summary>
        [Display(Name = "SSN Number")]
        public string SsnNumber { get; set; } // TODO: to discuss

        /// <summary>
        ///     Person's Business Partner Number
        /// </summary>
        [Display(Name = "Business Partner Number")]
        public long BusinessPartnerNumber { get; set; } // TODO: to discuss
        public long CalculationReference { get; set; } // TODO: to discuss
        public string RelationshipTypeCode  { get; set; } // TODO: to discuss

        /// <summary>
        ///     The person's employer business partner number (EmployerBusinessPartnerNumber)
        /// </summary>
        public long EmployerBusinessPartnerNumber { get; set; } = 0; // TODO: to discuss

        /// <summary>
        ///     Person's title
        /// </summary>
        [Required(ErrorMessage = "Title is required")]
        [Display(Name = "Title :")]
        public string Title { get; set; }

        /// <summary>
        ///     Person's first name
        /// </summary>
        [Required(ErrorMessage = "First Name is required.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [Display(Name = "First Name :")]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        public string FirstName { get; set; }

        /// <summary>
        ///     Person's name
        /// </summary>
        [Required(ErrorMessage = "Surname is required")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [Display(Name = "Surname :")]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        public string Surname { get; set; }

        /// <summary>
        ///     Person's other names
        /// </summary>
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z'.\s]{1,50}$", ErrorMessage = "Should not contain special characters.")]
        [Display(Name = "Other Name :")]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        public string OtherName { get; set; }

        /// <summary>
        ///     The person's sex
        /// </summary>
        [Required(ErrorMessage = "Gender is required")]
        [Display(Name = "Gender :")]
        public string Sex { get; set; }

        /// <summary>
        ///     Which UI application created the person object
        /// </summary>
        public string CreationSource { get; set; } = "PORTAL";

        /// <summary>
        ///     The person's date of birth
        /// </summary>
        [Required(ErrorMessage = "Birth Date is required")]
        [IsNotGreaterThanNow]
        [Display(Name = "Birth Date :")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; } = DateTime.Today;

        /// <summary>
        ///     The person's date of death where applicable.
        /// </summary>
        public DateTime DeathDate { get; set; } = new(9999, 12, 31);

        /// <summary>
        ///     Marital status
        /// </summary>
        [Required(ErrorMessage = "Marital Status is required")]
        [Display(Name = "Marital Status :")]
        public string MaritalStatusCode { get; set; }

        /// <summary>
        ///     The person's nationality.
        /// </summary>
        [Required(ErrorMessage = "Nationality is required")]
        [Display(Name = "Nationality :")]
        public string NationalityCode { get; set; }

        /// <summary>
        ///     The person's citizenship code
        /// </summary>
        [Required(ErrorMessage = "Citizenship is required")]
        [Display(Name = "Citizenship :")]
        public string CitizenshipCode { get; set; }


        /// <summary>
        ///     Birth date comment
        /// </summary>
        public string BirthDateComment { get; set; } = string.Empty;

        /// <summary>
        ///     Employment date comment
        /// </summary>
        public string EmploymentDateComment { get; set; } = string.Empty;

        /// <summary>
        ///     Type of person
        /// </summary>
        [Required(ErrorMessage = "Type of person is required")]
        [Display(Name = "Type Of Person :")]
        public string TypeOfPerson { get; set; } = "9";

        /// <summary>
        ///     Starting date
        /// </summary>
        //[Required(ErrorMessage = "Starting Date is required")]
        //[Required(ErrorMessage = "Starting Date is required")]
        //[IsNotGreaterThanNow(ErrorMessage = "Starting Date must be less than or equal to Today's Date.")]
        //[EmploymentAge]
        //[IsLessThanCompanyRegistationDate]
        [Display(Name = "Starting Date :")]
        [DataType(DataType.Date)]
        public DateTime? FromDate { get; set; } = new DateTime(1753, 01, 01); // TODO: to discuss

        //[Required]
        /// <summary>
        ///     To date
        /// </summary>
        [Display(Name = "End Date :")]
        [DataType(DataType.Date)]
        public DateTime? ToDate { get; set; } = new DateTime(9999, 12, 31); // TODO: to discuss

        /// <summary>
        ///     Address valid from which date
        /// </summary>
        public DateTime? AddressValidFromDate { get; set; } = new DateTime(9999, 12, 31);

        /// <summary>
        ///     Address valid to date
        /// </summary>
        public DateTime? AddressValidToDate { get; set; } = new DateTime(9999, 12, 31);

        //[Required]
        /// <summary>
        ///     Employment type
        /// </summary>
        //[StringLength(1, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Employment Type :")]
        public string EmploymentType { get; set; } = "4"; // TODO: to discuss

        /// <summary>
        ///     The person's works number
        /// </summary>
        //[StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Works No :")]
        public string WorksNumber { get; set; } = string.Empty; 

        /// <summary>
        ///     The ministry that the person work's for if applicable.
        /// </summary>
        //[StringLength(250, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Ministry :")]
        public string Ministry { get; set; } = string.Empty; 

        /// <summary>
        ///     The person's occupation
        /// </summary>
        //[StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Occupation :")]
        public string Occupation { get; set; } = string.Empty;

        /// <summary>
        ///     Nature of employment
        /// </summary>
        //[Required(ErrorMessage = "Nature of employment is required")]
        //[StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Nature Of Employment :")]
        public string NatureOfEmployment { get; set; } = "0";

        /// <summary>
        ///     Status of employment
        /// </summary>
        //[Required(ErrorMessage = "Status of Employment is required")]
        //[StringLength(250, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Status Of Employment")]
        public string StatusOfEmployment { get; set; } = "0";

        /// <summary>
        ///     Suffix
        /// </summary>
        public string Suffix { get; set; } = string.Empty;

        /// <summary>
        ///     Salary on commencement
        /// </summary>
        [Display(Name = "Starting Salary:")]
        //[Required(ErrorMessage = "Salary On Commencement is required.")]
        public decimal SalaryOnCommencement { get; set; } = 0; // TODO: to discuss

        /// <summary>
        ///     The person's work station
        /// </summary>
        //[StringLength(250, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Work Station :")]
        public string WorkStation { get; set; } = string.Empty;

        /// <summary>
        ///     Physical address part one.
        /// </summary>
        [Required(ErrorMessage = "Physical Address is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Physical Address:")]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Address1 { get; set; }

        /// <summary>
        ///     Physical address part two.
        /// </summary>
        [Required(ErrorMessage = "Physical Address is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Physical Address:")]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Address2 { get; set; }

        /// <summary>
        ///     Physical address part three.
        /// </summary>
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Address3 { get; set; } = string.Empty;

        /// <summary>
        ///     Physical address part four.
        /// </summary>
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string Address4 { get; set; } = string.Empty;

        /// <summary>
        ///     The person's town code.
        /// </summary>
        [Required(ErrorMessage = "Town/City is required")]
        [Display(Name = "Town/City :")]
        public string TownCode { get; set; } = "0";

        /// <summary>
        ///     The person's region code
        /// </summary>
        //[StringLength(10, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Region :")]
        public string RegionCode { get; set; } = string.Empty;

        /// <summary>
        ///     The person's country code
        /// </summary>
        [Required(ErrorMessage = "Country is required")]
        //[StringLength(3, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Country :")]
        public string CountryCode { get; set; }

        /// <summary>
        ///     The person's postal code part one
        /// </summary>
        [Required(ErrorMessage = "Postal Address is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Postal Address:")]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress1 { get; set; }

        /// <summary>
        ///     The person's postal code part two
        /// </summary>
        [Required(ErrorMessage = "Postal Address is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress2 { get; set; }

        /// <summary>
        ///     The person's postal code part three
        /// </summary>
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress3 { get; set; } = string.Empty;

        /// <summary>
        ///     The person's postal code part four
        /// </summary>
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        public string PostalAddress4 { get; set; } = string.Empty;

        /// <summary>
        ///     The person's postal town code
        /// </summary>
        [Required(ErrorMessage = "Town/City is required")]
        [Display(Name = "Town/City :")]
        public string PostalTownCode { get; set; }

        /// <summary>
        ///     The person's postal region code
        /// </summary>
        //[Required(ErrorMessage = "Region is required")]
        //[StringLength(10, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Region :")]
        public string PostalRegionCode { get; set; } = string.Empty;

        /// <summary>
        ///     The person's postal country code
        /// </summary>
        [Required(ErrorMessage = "Country is required")]
        [StringLength(3, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 1)]
        [Display(Name = "Country :")]
        public string PostalCountryCode { get; set; }

        /// <summary>
        ///     The person's zone code
        /// </summary>
        public string ZoneCode { get; set; } = string.Empty;

        /// <summary>
        ///     The person's mobile phone
        /// </summary>
        [Required(ErrorMessage = "Mobile Phone is required")]
        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [Display(Name = "Mobile phone :")]
        [RegularExpression(@"^0\d{9,9}$", ErrorMessage = "Input a valid phone number.")]
        public string MobilePhone { get; set; }

        /// <summary>
        ///     The person's website url
        /// </summary>
        public string Website { get; set; } = string.Empty;

        /// <summary>
        ///     The person's telephone number
        /// </summary>
        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [RegularExpression(@"^0\d{5,10}$", ErrorMessage = "Input a valid phone number.")]
        [Display(Name = "Telephone Number :")]
        public string TelephoneNumber { get; set; } = string.Empty;

        /// <summary>
        ///     The person's email address
        /// </summary>
        //[Required(ErrorMessage = "Email Address is required")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [Display(Name = "Email Address :")]
        [EmailAddress(ErrorMessage = "Not a valid email address")]
        public string EmailAddress { get; set; } = string.Empty;

        /// <summary>
        ///     The person's type of ID
        /// </summary>
        public string IdType { get; set; }

        /// <summary>
        ///     The person's ID number
        /// </summary>
        [Required(ErrorMessage = "ID Number is required")]
        [IdNumberSavePerson]
        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [Display(Name = "ID Number :")]
        public string IdNumber { get; set; }

        /// <summary>
        ///     The person's birth certificate number
        /// </summary>
        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Birth Certificate No :")]
        public string BirthCertificateNumber { get; set; } = string.Empty;

        /// <summary>
        ///     The person's passport number if applicable
        /// </summary>
        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Passport No :")]
        public string PassportNumber { get; set; } = string.Empty;

        /// <summary>
        ///     The person's driver's licence number
        /// </summary>
        [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [HasSpecialCharacters(ErrorMessage = "Only one single quote is allowed.")]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [Display(Name = "Drivers Licence No :")]
        public string DriversLicenceNumber { get; set; } = string.Empty;

        /// <summary>
        ///     Ids valid from date
        /// </summary>
        public DateTime IdsValidFromDate { get; set; } = DateTime.Today;

        /// <summary>
        ///     Ids valid to date
        /// </summary>
        public DateTime IdsValidToDate { get; set; } = new(9999, 12, 31);

        /// <summary>
        ///     Username
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        ///     UserId
        /// </summary>
        public string UserId { get; set; } = "0";


        [DataType(DataType.Upload)]
        [MaxFileSize(2 * 1024 * 1024)]
        [AllowedExtensions(new[] { ".jpg", ".jpeg", ".png", ".pdf", ".bmp" })]
        //[Required(ErrorMessage = "Please select a file.")]
        public List<IFormFile> FileUploads { set; get; }

        /// <summary>
        ///     An object that contains the dependant's relationship data to the employee.
        /// </summary>
        public RelationshipDto RelationshipDto { get; set; }

        /// <summary>
        ///     A list of the dependant's documents.
        /// </summary>
        public List<DependantDocumentDto> DependantDocumentDtos { get; set; }
    }
}