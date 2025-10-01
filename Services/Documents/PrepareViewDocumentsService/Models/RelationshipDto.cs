using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    // <summary>
    /// RelationshipDto class
    /// </summary>
    public class RelationshipDto
    {
	    /// <summary>
	    ///     User id of the person who created the record
	    /// </summary>
	    public long UserId { get; set; } = 0;

	    /// <summary>
	    ///     Source of creation e.g. GUI or WEB
	    /// </summary>
	    public string CreationSource { get; set; } = "PORTAL";

	    /// <summary>
	    ///     Date at which dependant last went to school.
	    /// </summary>
	    [EducationDateCompare]
        [DataType(DataType.Date)]

        public DateTime? EducationToDate { get; set; }

	    /// <summary>
	    ///     Shows if the dependant is still at school or not. If at school the indicator is Y Otherwise its N
	    /// </summary>
	    [Required(ErrorMessage = "Please specify if dependant is a student or not")]
        public string EducationIndicator { get; set; }

	    /// <summary>
	    ///     Shows if the dependant is disabled or not, Y is disabled otherwise its N
	    /// </summary>
	    [Required(ErrorMessage = "Disability Indicator is required.")]
        public string DisabilityIndicator { get; set; }

	    /// <summary>
	    ///     Date at which dependant started schooling
	    /// </summary>
	    [EducationDateCompare]
        [DataType(DataType.Date)]
        public DateTime? EducationFromDate { get; set; }

	    /// <summary>
	    ///     Date at which relationship ended with 31/12/9999 being the default. It can also be divorce date.
	    /// </summary>
	    [RelationshipDateCompare]
        [DataType(DataType.Date)]
        public DateTime? RelationshipToDate { get; set; }

	    /// <summary>
	    ///     Employee's BpNumber
	    /// </summary>
	    public long BusinessPartnerNumber1 { get; set; }

	    /// <summary>
	    ///     Dependant's BpNumber
	    /// </summary>
	    public long BusinessPartnerNumber2 { get; set; }

	    /// <summary>
	    ///     A code which is in number format describing the type of relationship.
	    /// </summary>
	    [Required(ErrorMessage = "Relationship is required.")]
        public string RelationshipTypeCode { get; set; }

	    /// <summary>
	    ///     For feature use. Use default value of 0.
	    /// </summary>
	    public long BusinessPartnerNumber3 { get; set; } = 0;

	    /// <summary>
	    ///     Date at which relationship started e.g. if it's a child DOB
	    /// </summary>
	    [Required(ErrorMessage = "Relationship start date is required if dependant is child use birth date.")]
        [RelationshipDateCompare]
        [DataType(DataType.Date)]
        public DateTime? RelationshipFromDate { get; set; }

        //public object EeducationFromDate { get; internal set; }

        public class RelationshipDateCompare : ValidationAttribute
        {
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                RelationshipDto relation = (RelationshipDto)validationContext.ObjectInstance;
                DateTime? startDate = relation.RelationshipFromDate;
                DateTime? endDate = relation.RelationshipToDate;

                if (endDate == null) endDate = new DateTime(9999, 12, 31);

                return endDate >= startDate
                    ? ValidationResult.Success
                    : new ValidationResult("Relationship end date cannot be less than start date.");
            }
        }

        public class EducationDateCompare : ValidationAttribute
        {
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                RelationshipDto relation = (RelationshipDto)validationContext.ObjectInstance;
                string Indicator = relation.EducationIndicator;
                DateTime? startDate = relation.EducationFromDate;
                DateTime? endDate = relation.EducationToDate;

                if (Indicator.Equals("Y") && startDate == null)
                    return new ValidationResult("Education start date is required.");

                if (Indicator.Equals("Y") && endDate == null)
                    return new ValidationResult("Education end date is required.");
                if (Indicator.Equals("Y") && startDate != null && endDate != null)
                    return endDate >= startDate
                        ? ValidationResult.Success
                        : new ValidationResult("Education end date cannot be less than start date.");
                return ValidationResult.Success;
            }
        }
    }
}