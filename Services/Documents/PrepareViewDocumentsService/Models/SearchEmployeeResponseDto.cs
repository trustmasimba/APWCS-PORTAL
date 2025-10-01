using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class SearchEmployeeResponseDto
    {
        [Key] public string Sex { get; set; }

        public string Town { get; set; }
        public string Title { get; set; }
        public string IDType { get; set; }
        public string Region { get; set; }
        public string Surname { get; set; }
        public string Country { get; set; }
        public string Address1 { get; set; }

        //[Required]
        //[StringLength(25, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        //[RegularExpression(@"^((?=.*[a-z])(?=.*[A-Z])(?=.*\d)).+$", ErrorMessage = "Password must include at least one upper case letter, one lower case letter, and one numeric digit.")]
        //[DataType(DataType.Password)]
        [Display(Name = "Password")] public string Password { get; set; }

        public string IdNumber { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Address4 { get; set; }
        public string FirstName { get; set; }
        public string SsnNumber { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime DeathDate { get; set; }
        public string Nationality { get; set; }

        [Display(Name = "MobilePhone :")]
        //[Required(ErrorMessage = "Mobile number is required for registration, please contact your employer or visit any NSSA office to update your details.")]
        public string MobilePhone { get; set; }

        [Display(Name = "Hash Mobile :")]
        [Required(ErrorMessage =
            "Mobile number is required for registration, please contact your employer or visit any NSSA office to update your details.")]

        public string HashedMobilePhone { get; set; }

        [EmailAddress]
        [Display(Name = "Email")]
        public string EmailAddress { get; set; }

        public string MaritalStatus { get; set; }
        public DateTime CreationDate { get; set; }

        //[DataType(DataType.Password)]
        [Display(Name = "Captcha Code")]
        [Required(ErrorMessage = "Captcha code is required.")]
        [StringLength(6, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [Compare("Password", ErrorMessage = "Wrong Captcha code!!")]

        public string ConfirmPassword { get; set; }

        public string TelephoneNumber { get; set; }

        [Required(ErrorMessage = "Please verify mobile phone to register")]
        [StringLength(20, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [Display(Name = "Mobile phone :")]
        [RegularExpression(@"^0\d{9,9}$", ErrorMessage = "Input a valid phone number.")]
        [Compare("MobilePhone", ErrorMessage = "The Mobile number and Verified Mobile number do not match.")]
        public string VerifiedPhoneNumber { get; set; } = string.Empty;

        public long BusinessPartnerNumber { get; set; }
    }
}