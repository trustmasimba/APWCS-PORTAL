using System.ComponentModel.DataAnnotations;

namespace Portal.EmployeeSignIn.Dto
{
    public class MemberLoginRequestDto
    {
        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }
}
