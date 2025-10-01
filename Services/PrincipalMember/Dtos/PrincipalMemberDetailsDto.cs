using System;

namespace Portal.Services.PrincipalMember.Dtos
{
    public class PrincipalMemberDetailsDto
    {
        public byte Age { get; set; }
        public string Sex { get; set; }
        public string Title { get; set; }   
        public long BpNumber { get; set; }
        public string Surname { get; set; }
        public string IdNumber { get; set; }
        public string SsnNumber { get; set; }
        public string OtherNames { get; set; }
        public string FirstName { get; set; }
        public DateTime BirthDate { get; set; }
        public string LastEmployer { get; set; }
        public string PassportNumber { get; set; }
        public string CitizenshipCode { get; set; }
        
        public string NationalityCode { get; set; }
        public string RelationshipType { get; set; }
        public string BirthEntryNumber { get; set; }
        public string LastEmployerName { get; set; }
        public string MaritalStatusCode { get; set; }
        public short ContributionPeriod { get; set; }
        
        public string NatureOfEmployment { get; set; }
        public string DriversLicenceNumber { get; set; }
        public string NatureOfEmploymentValue { get; set; }
        public decimal LastInsurableEarning { get; set; }
        public decimal AnnualInsurableEarnings { get; set; }
    }
}