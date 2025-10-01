using Portal.CustomValidation;
using System.ComponentModel.DataAnnotations;

namespace Portal.Staff.WifiRequest.Dtos
{
    public class WifiRequestDto
    {
        public string JobTitle { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        public string GuestName { get; set; }
        public string RequestedBy { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        public string CompanyName { get; set; }
        public string PersonVisited { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
        [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
        public string ReasonForAccess { get; set; }

        [Required]
        public string NumberOfTickets { get; set; }
    }
}
