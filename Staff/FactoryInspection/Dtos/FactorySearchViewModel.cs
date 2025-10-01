using System.ComponentModel.DataAnnotations;

namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactorySearchViewModel
    {
        // ───────────────────────────────────────────────
        // 1) INPUTS: either CertificateNumber or BusinessPartnerNumber
        // ───────────────────────────────────────────────
        [Display(Name = "Factory Certificate Number")]
        [StringLength(10, ErrorMessage = "Max length is 10 characters.")]
        public string FactoryCertificateNumber { get; set; }

        [Display(Name = "Business Partner Number")]
        [Range(1, long.MaxValue, ErrorMessage = "Enter a valid positive number.")]
        public long? BusinessPartnerNumber { get; set; }


        // ───────────────────────────────────────────────
        // 2) OUTPUTS: The four fields we want to populate
        // ───────────────────────────────────────────────

        [Display(Name = "Factory Name")]
        public string FactoryName { get; set; }

        [Display(Name = "Address")]
        public string Address { get; set; }

        [Display(Name = "Trading Status")]
        public string TradingStatus { get; set; }

        [Display(Name = "Registration Year")]
        public string RegistrationYear { get; set; }


        // ───────────────────────────────────────────────
        // 3) INTERNAL: to check for “not found” or SP errors
        // ───────────────────────────────────────────────

        public int? ErrorNumber { get; set; }
        public string ErrorMessage { get; set; }
        public int? RowsAffected { get; set; }
    }
}
