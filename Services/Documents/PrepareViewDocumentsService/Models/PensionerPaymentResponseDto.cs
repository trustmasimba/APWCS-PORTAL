using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class PensionerPaymentResponseDto
    {
        /// <summary>
        ///     Date of payment
        /// </summary>
        public DateTime PaymentDate { get; set; }

        /// <summary>
        ///     Claims counter
        /// </summary>
        public int ClaimSequence { get; set; }

        /// <summary>
        ///     Type of claim
        /// </summary>
        public string ClaimType { get; set; }

        /// <summary>
        ///     Type of rate
        /// </summary>
        public string RateType { get; set; }

        /// <summary>
        ///     Rate sub type
        /// </summary>
        public string RateSubType { get; set; }

        /// <summary>
        ///     Payee amount
        /// </summary>
        public decimal PayableAmount { get; set; }

        /// <summary>
        ///     Calculation date
        /// </summary>
        public DateTime CalculationDate { get; set; }

        /// <summary>
        ///     Name of bank
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        ///     Branch code
        /// </summary>
        public string BranchCode { get; set; }

        /// <summary>
        ///     Bank account number
        /// </summary>
        public string AccountNumber { get; set; }

        /// <summary>
        ///     Region code
        /// </summary>
        public string RegionCode { get; set; }

        /// <summary>
        ///     Office code
        /// </summary>
        public string OfficeCode { get; set; }

        /// <summary>
        ///     Run date
        /// </summary>
        public DateTime RunDate { get; set; }
    }
}