using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class ClaimStatusHistoryDto
    {
        /// <summary>
        ///     Contributor Business Partner Number
        /// </summary>
        public long contributorBpNumber { get; set; }

        /// <summary>
        ///     Scheme Type
        /// </summary>
        public string SchemeType { get; set; }

        /// <summary>
        /// </summary>
        public int ClaimSequence { get; set; }

        /// <summary>
        /// </summary>
        public string ClaimTypeCode { get; set; }

        /// <summary>
        /// </summary>
        public string ClaimTypeDescription { get; set; }

        /// <summary>
        /// </summary>
        public string ClaimStatusCode { get; set; }

        /// <summary>
        /// </summary>
        public string ClaimStatusDescription { get; set; }

        /// <summary>
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// </summary>
        public string ReasonCode { get; set; }

        /// <summary>
        /// </summary>
        public DateTime DateCaptured { get; set; }

        /// <summary>
        /// </summary>

        public int Sequence { get; set; }

        /// <summary>
        /// </summary>
        public Guid ClaimGUID { get; set; }
    }
}