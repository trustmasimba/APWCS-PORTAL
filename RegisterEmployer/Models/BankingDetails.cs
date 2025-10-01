using System.ComponentModel.DataAnnotations;

namespace Portal.RegisterEmployer.Models
{
    public class BankingDetails
    {
        [Display(Name = "Bank Name :")]
        [Required(ErrorMessage = "Bank Name is required")]
        public string BankName { get; set; }

        [Display(Name = "Branch")]
        [Required(ErrorMessage = "Branch is required")]
        public string BranchCode { get; set; }

        [Display(Name = "Account Number")]
        [Required(ErrorMessage = "Account Number is required")]
        //[RegularExpression(@"^\d$", ErrorMessage = "Account number should be digits only.")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "Account number should be digits only.")]
        [StringLength(30, ErrorMessage = "The Account number must be at least {2} and at max {1} characters long.", MinimumLength = 4)]
        public string AccountNumber { get; set; }
    }
}
