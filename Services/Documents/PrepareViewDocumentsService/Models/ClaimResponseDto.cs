using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class ClaimResponseDto
    {
        /// <summary>
        ///     Contributor BusinessPartnerNumber
        /// </summary>
        public long ContributorBusinessPartnerNumber { get; set; }


        public string statusDescription { get; set; }

        /// <summary>
        ///     Claimant BusinessPartnerNumber
        /// </summary>
        public long ClaimantBusinessPartnerNumber { get; set; }

        /// <summary>
        ///     PensionerPayment sequence count
        /// </summary>
        public int ClaimSequence { get; set; }

        /// <summary>
        ///     Scheme type
        /// </summary>
        public string SchemeType { get; set; }

        /// <summary>
        ///     PensionerPayment type
        /// </summary>
        public string ClaimType { get; set; }

        /// <summary>
        ///     Payee BusinessPartnerNumber
        /// </summary>
        public long PayeeBusinessPartnerNumber { get; set; }

        /// <summary>
        ///     Payee SsnNumber
        /// </summary>
        public string PayeeSsnNumber { get; set; }

        /// <summary>
        ///     Payee's first name
        /// </summary>
        public string PayeeFirstName { get; set; }

        /// <summary>
        ///     Payee's surname
        /// </summary>
        public string PayeeSurname { get; set; }

        /// <summary>
        ///     Total rate
        /// </summary>
        public decimal TotalRate { get; set; }

        /// <summary>
        ///     Payee amount
        /// </summary>
        public decimal PayeeAmount { get; set; }

        /// <summary>
        ///     Status description
        /// </summary>
        public string StatusDescription { get; set; }

        /// <summary>
        ///     Date received
        /// </summary>
        public DateTime DateReceived { get; set; }

        /// <summary>
        ///     Effective date
        /// </summary>
        public DateTime EffectiveDate { get; set; }

        /// <summary>
        ///     Start date
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        ///     End date
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        ///     Last payment date
        /// </summary>
        public DateTime LastPaymentDate { get; set; }

        /// <summary>
        ///     Date captured
        /// </summary>
        public DateTime DateCaptured { get; set; }

        /// <summary>
        ///     Region code
        /// </summary>
        public string RegionName { get; set; }

        /// <summary>
        ///     Captured by
        /// </summary>
        public string CapturedBy { get; set; }

        /// <summary>
        ///     Office code
        /// </summary>
        public string OfficeName { get; set; }

        /// <summary>
        ///     Payee sequence count
        /// </summary>
        public int PayeeSequence { get; set; }
    }
}