using System;

namespace Portal.Services.Beneficiaries.Dtos
{
    public class BeneficiaryDto
    {
        public string Sex { get; set; }
        public string Surname { get; set; }
        public string SsnNumber { get; set; }
        public string FirstName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Relationship { get; set; }
        public string DependentSsn { get; set; }
        public int DependentBpNumber { get; set; }
        public string EducationToDate { get; set; }
        public string EducationFromDate { get; set; }
        public string RelationshipToDate { get; set; }
        public string EducationIndicator { get; set; }
        public string DisabilityIndicator { get; set; }
        public string RelationshipTypeCode { get; set; }
        public DateTime RelationshipFromDate { get; set; }
        public string RelationshipTypeDescription { get; set; }
    }
}