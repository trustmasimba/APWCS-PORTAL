using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class RegisterViewModel
    {
        [Display(Name = "FirstName")]
        [Required(ErrorMessage = "Firstname is required")]
        public string Username { get; set; }

        [Display(Name = "LastName")]
        public string Email { get; set; }

        [Display(Name = "LastName")]
        [Required(ErrorMessage = "Phone number is required")]
        public string PhoneNumber { get; set; }

        [Display(Name = "FirstName")]
        [Required(ErrorMessage = "Firstname is required")]
        public string FirstName { get; set; }

        [Display(Name = "LastName")]
        [Required(ErrorMessage = "Lastname is required")]
        public string LastName { get; set; }

        [Display(Name = "ID Number")]
        [Required(ErrorMessage = "The ID Number is required")]
        public string IdNumber { get; set; }

        [Display(Name = "SSN Number")]
        [Required(ErrorMessage = "The SSN number is required")]
        public string SsnNumber { get; set; }

        public long BusinessPartnerNumber { get; set; }

        public string MachineName { get; set; }

        //[Required]
        //[StringLength(100, ErrorMessage = "The password must be at least 6 and at max 12 characters long.")]
        //[DataType(DataType.Password)]
        //[Display(Name = "Password")]
        //public string Password { get; set; }

        //[DataType(DataType.Password)]
        //[Display(Name = "Confirm password")]
        //[Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        //public string ConfirmPassword { get; set; }
    }
}