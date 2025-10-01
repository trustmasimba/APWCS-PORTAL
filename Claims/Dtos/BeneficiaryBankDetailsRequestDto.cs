using System;

namespace Portal.Claims.Dtos
{
    /// <summary>
    /// BeneficiaryBankDetailsRequestDto
    /// </summary>
    public class BeneficiaryBankDetailsRequestDto
    {
        public long CalculationReference { get; set; }
        
        /// <summary>
        /// Business PartnerNumber
        /// </summary>
        public long BusinessPartnerNumber { get; set; }

        /// <summary>
        /// Scheme Type
        /// </summary>
        public string SchemeType { get; set; } = "POBS";

        /// <summary>
        /// Bank Code
        /// </summary>
        public string BankCode { get; set; }

        /// <summary>
        /// IdNumber
        /// </summary>
        public string IdNumber { get; set; }

        /// <summary>
        /// Branch Code
        /// </summary>
        public string BranchCode { get; set; }
        /// <summary>
        /// Account Number
        /// </summary>
        public string AccountNumber { get; set; }

        /// <summary>
        /// User ID
        /// </summary>
        public int UserId { get; set; } = 0;

        /// <summary>
        /// Username
        /// </summary>
        public string Username { get; set; } = "Portal Non Member User";

        /// <summary>
        /// Date Captured
        /// </summary>
        public DateTime DateCaptured { get; set; } = DateTime.Now;
        /// <summary>
        /// Date LastUpdated
        /// </summary>
        public DateTime DateLastUpdated { get; set; } = DateTime.Now;

        /// <summary>
        /// Last Updated By UserID
        /// </summary>
        public long LastUpdatedByUserId { get; set; } = 0;

        /// <summary>
        ///     Account Currency
        /// </summary>
        public string AccountCurrency { get; set; }

        /// <summary>
        /// NPDGUID
        /// </summary>
        public Guid NPDGUID { get; set; }
    }
}
