using Portal.CustomValidation;
using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.RegisterEmployer.Models
{
    public class ContactDetails
    {
        [Required(ErrorMessage = "Physical Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]

        [Display(Name = "Physical Address:")]
        public string Address1 { get; set; }

        [Required(ErrorMessage = "Physical Adddress is required")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        public string Address2 { get; set; }
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        public string Address3 { get; set; }
        //[HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        //[StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        //public string Address4 { get; set; }

        [Required(ErrorMessage = "Town/City is required")]
        [Display(Name = "Town/City :")]
        public Int32? TownCode { get; set; }

        [Display(Name = "Region :")]
        public string RegionName { get; set; }

        [Display(Name = "Country :")]
        [Required(ErrorMessage = "Country is required")]
        public string CountryName { get; set; }

        [Required(ErrorMessage = "Postal Adddress is required")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        [Display(Name = "Postal Address:")]
        public string PostalAddress1 { get; set; }

        [Required(ErrorMessage = "Postal Address is required")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        public string PostalAddress2 { get; set; }
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        public string PostalAddress3 { get; set; }
        //[HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        //[StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 1)]
        //public string PostalAddress4 { get; set; }

        [Required(ErrorMessage = "Town/City is required")]
        [Display(Name = "Town/City :")]
        public Int32? PostalTownCode { get; set; }

        [Display(Name = "Region :")]
        public string PostalRegion { get; set; }

        [Display(Name = "Country :")]
        [Required(ErrorMessage = "Country is required")]
        public string PostalCountry { get; set; }

        [StringLength(10, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 10)]
        [Required(ErrorMessage = "Mobile Phone is required")]
        [Display(Name = "Mobile phone :")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Not a valid phone number")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        public string MobilePhone { get; set; }

        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [Display(Name = "Telephone Number :")]
        public string TelephoneNumber { get; set; }

        [Required(ErrorMessage = "Email Adddress is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [Display(Name = "Email Address :")]
        [EmailAddress(ErrorMessage = "Not a valid email address")]
        public string EmailAddress { get; set; }

        [Display(Name = "Website :")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        [DataType(DataType.Url, ErrorMessage = "The website url entered is not a valid url")]
        [StringLength(80, ErrorMessage = "The Website Url cannot exceed 80 characters")]
        public string Website { get; set; }
    }
}
