using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class PensionerPaymentRequestDto
    {
        /// <summary>
        ///     PensionerPayment sequence
        /// </summary>
        public int ClaimSequence { get; set; }

        /// <summary>
        ///     Type of claim
        /// </summary>
        public string ClaimTypeCode { get; set; }

        /// <summary>
        ///     Payee BusinessPartnerNumber
        /// </summary>
        public long BeneficiaryBusinessPartnerNumber { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}