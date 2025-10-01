using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class LifeCertificateStatus
    {
        /// <summary>
        /// </summary>
        [Key]
        public long SerialNumber { get; set; }

        /// <summary>
        /// </summary>
        public int BoxNumber { get; set; }

        /// <summary>
        /// </summary>
        public string SchemeType { get; set; }

        /// <summary>
        /// </summary>
        public string IdNumber { get; set; }

        /// <summary>
        /// </summary>
        public string SsnNumber { get; set; }

        /// <summary>
        /// </summary>
        public string BpNumber { get; set; }

        /// <summary>
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        ///     /
        /// </summary>
        public DateTime DateReceived { get; set; }

        /// <summary>
        /// </summary>
        public DateTime ExpiryDate { get; set; }

        /// <summary>
        /// </summary>
        public int NumberOfMonthsBeforeExpiration { get; set; }

        public int statusCode { get; set; }

        public string responseMessage { get; set; }
    }
}