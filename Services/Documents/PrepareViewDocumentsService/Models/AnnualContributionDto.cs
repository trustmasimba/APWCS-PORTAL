using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class AnnualContributionDto
    {
        /// <summary>
        ///     Employee SsrNumber
        /// </summary>
        public string SsrNumber { get; set; }

        /// <summary>
        ///     Date when Employee joined NSSA
        /// </summary>
        public DateTime MembershipDate { get; set; }

        /// <summary>
        ///     Employee's employer's BusinessPartnerNumber
        /// </summary>
        public int EmployerBusinessPartnerNumber { get; set; }

        /// <summary>
        ///     Employer's trade name
        /// </summary>
        public string TradeName { get; set; }

        /// <summary>
        ///     TradeName
        /// </summary>
        public string EmploymentPeriod { get; set; }

        /// <summary>
        ///     TradeName
        /// </summary>
        public decimal NpsInsEarning { get; set; }

        /// <summary>
        ///     TradeName
        /// </summary>
        public decimal BasicWcif { get; set; }

        /// <summary>
        ///     TradeName
        /// </summary>
        public decimal ActualInsEarning { get; set; }

        /// <summary>
        ///     TradeName
        /// </summary>
        public decimal InsEarningVariance { get; set; }

        /// <summary>
        ///     TradeName
        /// </summary>
        public decimal NpsContributionVariance { get; set; }

        /// <summary>
        ///     TradeName
        /// </summary>
        public decimal Contributions { get; set; }

        /// <summary>
        ///     SsrNumber of the current employer
        /// </summary>
        public string CurrentEmployer { get; set; }
    }
}