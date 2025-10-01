using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class ResetUser
    {
        [Required(ErrorMessage = "User Name is required")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 4)]
        [RegularExpression(@"^[a-zA-Z0-9 @.-]{1,50}$",
            ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)(@.-)")]
        public string Username { get; set; }
    }
}