using System;

namespace Portal.Staff.EmployerRegistration.Dto
{
    public class Fbcemployerdetailsdto
    {

        public string ssNumber { get; set; }
        public string createdBy { get; set; }
        public string ssr { get; set; }
        public string legalName { get; set; }
        public string tradeName { get; set; }
        public string inspector { get; set; }
        public string verifiedBy { get; set; }
        public string regionCode { get; set; }
        public string regionName { get; set; }
        public string zoneCode { get; set; }
        public string mobilePhone { get; set; }
        public string industryCode { get; set; }
        public string emailAddress { get; set; }
        public DateTime dateCreated { get; set; }
        public string postalAddress { get; set; }
        public DateTime dateVerified { get; set; }
        public int totalNpsEmployees { get; set; }
        public string telephoneNumber { get; set; }
        public int totalWcifEmployees { get; set; }
        public string seniorInspector { get; set; }
        public string physicalAddress { get; set; }
        public string zoneDescription { get; set; }
        public DateTime commencementDate { get; set; }
        public DateTime registrationDate { get; set; }
        public int bpNumber { get; set; }
        public string mainBusinessActivity { get; set; }
    }
}