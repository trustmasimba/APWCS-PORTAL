using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class Dependant
    {
        public string SsnNumber { get; set; }

        /// <summary>
        /// </summary>
        public string Surname { get; set; }

        /// <summary>
        /// </summary>
        public string Sex { get; set; }

        /// <summary>
        /// </summary>
        public DateTime BirthDate { get; set; }

        /// <summary>
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// </summary>
        public string RelationshipToDate { get; set; }

        /// <summary>
        /// </summary>
        public string Relationship { get; set; }

        /// <summary>
        /// </summary>
        public string DependentSsn { get; set; }

        /// <summary>
        /// </summary>
        public string EducationToDate { get; set; }

        /// <summary>
        /// </summary>
        public string EducationIndicator { get; set; }

        /// <summary>
        /// </summary>
        public DateTime RelationshipFromDate { get; set; }

        /// <summary>
        /// </summary>
        public string EducationFromDate { get; set; }

        /// <summary>
        /// </summary>
        public string DisabilityIndicator { get; set; }

        /// <summary>
        /// </summary>
        public long DependentBpNumber { get; set; }
    }
}