using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class EmployeeDetailsDto
    {
        /// <summary>
        ///     Employee's City
        /// </summary>
        public string City { get; set; }

        /// <summary>
        ///     Employee's Gender
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        ///     Employee's Country
        /// </summary>
        public string Country { get; set; }

        /// <summary>
        ///     Employee's IdNumber
        /// </summary>
        public string IdNumber { get; set; }

        /// <summary>
        ///     Employee's Fullname
        /// </summary>
        public string Fullname { get; set; }

        /// <summary>
        ///     Employee's SsnNumber
        /// </summary>
        public string SsnNumber { get; set; }

        /// <summary>
        ///     Employee's SsrNumber
        /// </summary>
        public string SsrNumber { get; set; }

        /// <summary>
        ///     Employee's AddressOne
        /// </summary>
        public string AddressOne { get; set; }

        /// <summary>
        ///     Employee's AddressTwo
        /// </summary>
        public string AddressTwo { get; set; }

        /// <summary>
        ///     Employee's AddressThree
        /// </summary>
        public string AddressThree { get; set; }

        /// <summary>
        ///     The year for which the statement if requested for
        /// </summary>
        public string StatementYear { get; set; }

        /// <summary>
        ///     Employee's date of birth
        /// </summary>
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        ///     The date when the employee joined Nssa
        /// </summary>
        public DateTime MembershipDate { get; set; }
    }
}