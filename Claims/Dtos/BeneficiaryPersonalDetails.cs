// using System.ComponentModel.DataAnnotations;
// using Portal.CustomValidation;
//
// namespace Portal.Claims.Dtos
// {
//     public class BeneficiaryPersonalDetails
//     {
//         /// <summary>
//         ///     Physical address part one.
//         /// </summary>
//         [Required(ErrorMessage = "Physical Adddress is required")]
//         [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 1)]
//         [Display(Name = "Physical Address:")]
//         [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
//         [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
//             ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
//         public string Address1 { get; set; }
//
//         /// <summary>
//         ///     Physical address part two.
//         /// </summary>
//         [Required(ErrorMessage = "Physical Adddress is required")]
//         [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 1)]
//         [Display(Name = "Physical Address:")]
//         [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
//         [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
//             ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
//         public string Address2 { get; set; }
//
//         /// <summary>
//         ///     Physical address part three.
//         /// </summary>
//         [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 1)]
//         [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
//         [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
//             ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
//         public string Address3 { get; set; } = string.Empty;
//
//         /// <summary>
//         ///     Physical address part four.
//         /// </summary>
//         [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 1)]
//         [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
//         [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
//             ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
//         public string Address4 { get; set; } = string.Empty;
//
//         /// <summary>
//         ///     The person's town code.
//         /// </summary>
//         [Required(ErrorMessage = "Town/City is required")]
//         [Display(Name = "Town/City :")]
//         public short? TownCode { get; set; } = 0;
//
//         /// <summary>
//         ///     The person's region code
//         /// </summary>
//         //[StringLength(10, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
//         [Display(Name = "Region :")]
//         public string RegionCode { get; set; } = string.Empty;
//
//         /// <summary>
//         ///     The person's country code
//         /// </summary>
//         [Required(ErrorMessage = "Country is required")]
//         //[StringLength(3, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
//         [Display(Name = "Country :")]
//         public string CountryCode { get; set; }
//
//         /// <summary>
//         ///     The person's postal code part one
//         /// </summary>
//         [Required(ErrorMessage = "Postal Adddress is required")]
//         [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 1)]
//         [Display(Name = "Postal Address:")]
//         [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
//         [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
//             ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
//         public string PostalAddress1 { get; set; }
//
//         /// <summary>
//         ///     The person's postal code part two
//         /// </summary>
//         [Required(ErrorMessage = "Postal Adddress is required")]
//         [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 1)]
//         [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
//         [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
//             ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
//         public string PostalAddress2 { get; set; }
//
//         /// <summary>
//         ///     The person's postal code part three
//         /// </summary>
//         [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 1)]
//         [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
//         [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
//             ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
//         public string PostalAddress3 { get; set; } = string.Empty;
//
//         /// <summary>
//         ///     The person's postal code part four
//         /// </summary>
//         [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 1)]
//         [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
//         [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
//             ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
//         public string PostalAddress4 { get; set; } = string.Empty;
//
//         /// <summary>
//         ///     The person's postal town code
//         /// </summary>
//         [Required(ErrorMessage = "Town/City is required")]
//         [Display(Name = "Town/City :")]
//         public short? PostalTownCode { get; set; }
//
//         /// <summary>
//         ///     The person's postal region code
//         /// </summary>
//         //[Required(ErrorMessage = "Region is required")]
//         //[StringLength(10, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
//         [Display(Name = "Region :")]
//         public string PostalRegionCode { get; set; } = string.Empty;
//
//         /// <summary>
//         ///     The person's postal country code
//         /// </summary>
//         [Required(ErrorMessage = "Country is required")]
//         [StringLength(3, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 1)]
//         [Display(Name = "Country :")]
//         public string PostalCountryCode { get; set; }
//
//         /// <summary>
//         ///     The person's zone code
//         /// </summary>
//         public string ZoneCode { get; set; } = string.Empty;
//
//         /// <summary>
//         ///     The person's mobile phone
//         /// </summary>
//         [Required(ErrorMessage = "Mobile Phone is required")]
//         [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 6)]
//         [Display(Name = "Mobile phone :")]
//         [RegularExpression(@"^0\d{9,9}$", ErrorMessage = "Input a valid phone number.")]
//         public string MobilePhone { get; set; }
//
//         /// <summary>
//         ///     The person's website url
//         /// </summary>
//         public string Website { get; set; } = string.Empty;
//
//         /// <summary>
//         ///     The person's telephone number
//         /// </summary>
//         [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 6)]
//         [RegularExpression(@"^0\d{5,10}$", ErrorMessage = "Input a valid phone number.")]
//         [Display(Name = "Telephone Number :")]
//         public string TelephoneNumber { get; set; } = string.Empty;
//
//         /// <summary>
//         ///     The person's email address
//         /// </summary>
//         //[Required(ErrorMessage = "Email Adddress is required")]
//         [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 6)]
//         [Display(Name = "Email Address :")]
//         [EmailAddress(ErrorMessage = "Not a valid email address")]
//         public string EmailAddress { get; set; } = string.Empty;
//
//         /// <summary>
//         ///     The person's type of ID
//         /// </summary>
//         public string IdType { get; set; }
//
//         /// <summary>
//         ///     The person's ID number
//         /// </summary>
//         [Required(ErrorMessage = "ID Number is required")]
//         [IdNumberSavePerson]
//         [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 4)]
//         [Display(Name = "ID Number :")]
//         public string IdNumber { get; set; }
//
//         /// <summary>
//         ///     The person's birth certificate number
//         /// </summary>
//         [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 4)]
//         [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
//         [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
//             ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
//         [Display(Name = "Birth Certificate No :")]
//         public string BirthCertificateNumber { get; set; } = string.Empty;
//
//         /// <summary>
//         ///     The person's passport number if applicable
//         /// </summary>
//         [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 4)]
//         [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
//         [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
//             ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
//         [Display(Name = "Passport No :")]
//         public string PassportNumber { get; set; } = string.Empty;
//
//         /// <summary>
//         ///     The person's driver's licence number
//         /// </summary>
//         [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
//             MinimumLength = 4)]
//         [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
//         [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$",
//             ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
//         [Display(Name = "Drivers Licence No :")]
//         public string DriversLicenceNumber { get; set; } = string.Empty;
//
//     }
// }