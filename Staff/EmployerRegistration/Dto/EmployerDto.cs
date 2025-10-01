using System;

namespace Portal.Staff.EmployerRegistration.Dto
{
    public class EmployerDto
    {
        public long? City { get; set; }
        public string Website { get; set; }
        public string WCIFRate { get; set; }
        public string ZoneName { get; set; }
        public string ZoneCode { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Address4 { get; set; }
        public string BankName { get; set; }
        public string Currency { get; set; }    
        public string SSRNumber { get; set; }
        public string LegalName { get; set; }
        public string TradeName { get; set; }
        public string BranchCode { get; set; }
        public string RegionName { get; set; }
        public string SchemeType { get; set; }
        public string MobilePhone { get; set; }
        public string CountryName { get; set; }
        public string CompanyType { get; set; }
        public string EmailAddress { get; set; }
        public string VoluntarySSN { get; set; }
        public string WCIFEmployer { get; set; }
        public string IndustryCode { get; set; }
        public string EmployerType { get; set; }
        public string PostalRegion { get; set; }
        public long? PostalTownCode { get; set; }
        public string PostalCountry { get; set; }
        public decimal? WCIFWageBill { get; set; }
        public string ActivityStatus { get; set; }
        public string PostalAddress1 { get; set; }
        public string PostalAddress2 { get; set; }
        public string PostalAddress3 { get; set; }
        public string PostalAddress4 { get; set; }
        public string AccountNumber { get; set; }
        public string TelephoneNumber { get; set; }
        public int? TotalNPSEmployees { get; set; }
        public int? TotalWCIFEmployees { get; set; }
        public long BusinessPartnerNumber { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Today;
        public string MainBusinessActivity { get; set; }
        public decimal? NPSInsurableEarnings { get; set; }
        public DateTime CommencementDate { get; set; } = DateTime.Today;
    }
}
