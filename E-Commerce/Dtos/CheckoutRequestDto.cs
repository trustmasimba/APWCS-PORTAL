using System.ComponentModel.DataAnnotations;
using Portal.E_Commerce.Enum;

namespace Portal.E_Commerce.Dtos
{
    public class CheckoutRequestDto
    {
        [Required(ErrorMessage = "Amount is required")]
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Currency is required")]
        public Currency Currency { get; set; }

        [Required(ErrorMessage = "ReturnUrl is required")]
        public string? ReturnUrl { get; set; }

        [Required(ErrorMessage = "SsrNumber is required")]
        public string? SsrNumber { get; set; }

        [Required(ErrorMessage = "ApwcsAmount is required")]
        public decimal ApwcsAmount { get; set; }

        [Required(ErrorMessage = "PobsAmount is required")]
        public decimal PobsAmount { get; set; }
    }
}