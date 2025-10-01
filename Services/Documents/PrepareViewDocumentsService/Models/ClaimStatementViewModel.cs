using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class ClaimStatementViewModel
    {
        /// <summary>
        ///     Principal Member Business Partner Number
        /// </summary>
        public long PrincipalMemberBPNumber { get; set; }

        /// <summary>
        ///     Principal Member Social Secutrity Number
        /// </summary>
        public string PrincipalMemberSSNumber { get; set; }

        /// <summary>
        ///     Principal Member's Surname
        /// </summary>
        public string PrincipalMemberFirstName { get; set; }

        /// <summary>
        ///     Principal Member's Surname
        /// </summary>
        public string PrincipalMemberSurname { get; set; }

        /// <summary>
        ///     PensionerPayment sequence count
        /// </summary>
        public int ClaimSequence { get; set; }

        /// <summary>
        ///     Scheme type
        /// </summary>
        public string SchemeType { get; set; }

        /// <summary>
        ///     ClaimTypeCode type
        /// </summary>
        public string ClaimTypeCode { get; set; }

        /// <summary>
        ///     PensionerPayment type
        /// </summary>
        public string ClaimType { get; set; }

        /// <summary>
        ///     Beneficiary's BusinessPartnerNumber
        /// </summary>
        public long BeneficiaryBPNumber { get; set; }

        /// <summary>
        ///     Beneficiary's Social Security Number
        /// </summary>
        public string BeneficiarySSNumber { get; set; }

        /// <summary>
        ///     Beneficiary's First Name
        /// </summary>
        public string BeneficiaryFirstName { get; set; }

        /// <summary>
        ///     Beneficiary's Surname
        /// </summary>
        public string BeneficiarySurame { get; set; }

        /// <summary>
        ///     Total rate
        /// </summary>
        public decimal TotalRate { get; set; }

        /// <summary>
        ///     Pension Amount
        /// </summary>
        public decimal PensionAmount { get; set; }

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
        ///     Region code
        /// </summary>
        public string RegionName { get; set; }

        /// <summary>
        ///     Last payment date
        /// </summary>

        public DateTime LastPaymentDate { get; set; }

        /// <summary>
        ///     Date captured
        /// </summary>
        public DateTime DateCaptured { get; set; }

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

        [DataType(DataType.Date)] public DateTime FromDate { get; set; }

        [DataType(DataType.Date)] public DateTime ToDate { get; set; }
    }
}