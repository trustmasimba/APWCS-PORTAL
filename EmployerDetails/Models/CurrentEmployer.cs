using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.EmployerDetails.Models
{
    public class CurrentEmployer
    {
        [Key]
        [Display(Name = "BP Number")]
        public long BusinessPartnerNumber { get; set; }

        [Display(Name = "SSR Number")]
        public string SSRNumber { get; set; }
       
        [Display(Name = "Employer Type")]
        public string EmployerType { get; set; }
        
        [Display(Name = "APWCS ")]
        public string WCIFEmployer { get; set; }
        [Display(Name = "Legal Name")]
        public string LegalName { get; set; }

        [Display(Name = "Trade Name")]
        public string TradeName { get; set; }

        [Display(Name = "Business Activity")]
        public string MainBusinessActivity { get; set; }

        [Display(Name = "Commencement Date")]
        [DisplayFormat(DataFormatString = "{0:dd MMM yyyy}")]
        public DateTime CommencementDate { get; set; }

        [Display(Name = "Registration Date")]
        [DisplayFormat(DataFormatString = "{0:dd MMM yyyy}")]
        public DateTime RegistrationDate { get; set; }

        [Display(Name = "Industry Code")]
        public string IndustryCode { get; set; }

        [Display(Name = "Industry Code")]
        public string IndustryName { get; set; }

        [Display(Name = "Company Type")]
        public string CompanyType { get; set; }

        [Display(Name = "Verified")]
        public string Verified { get; set; }

        [Display(Name = "POBS Insurable Earnings")]
        public decimal NPSInsurableEarnings { get; set; }

        [Display(Name = "APWCS Wage Bill")]
        public decimal WCIFWageBill { get; set; }

        [Display(Name = "Activity Status")]
        public string ActivityStatus { get; set; }

        [Display(Name = "POBS Employees")]
        public int TotalNPSEmployees { get; set; }

        [Display(Name = "APWCS Employees")]
        public int TotalWCIFEmployees { get; set; }

        [Display(Name = "Registration Date")]
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Address4 { get; set; }
        public string CityName { get; set; }

        [Display(Name = "Region Name")]
        public string RegionName { get; set; }
        [Display(Name = "Country")]
        public string CountryName { get; set; }
        public string PostalAddress1 { get; set; }
        public string PostalAddress2 { get; set; }
        public string PostalAddress3 { get; set; }
        public string PostalAddress4 { get; set; }
        public string PostalTown { get; set; }
        //public string ZoneCode { get; set; }
        public string PostalRegion { get; set; }
        public string PostalCountry { get; set; }
        [Display(Name = "Contact Number")]
        public string MobilePhone { get; set; }

        [Display(Name = "Alternative Contact Number ")]
        public string TelephoneNumber { get; set; }
        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }
        [Display(Name = "Website")]
        public string Website { get; set; }
        [Display(Name = "Bank Name")]
        public string BankName { get; set; }

        [Display(Name = "Branch")]
        public string BranchCode { get; set; }
        [Display(Name = "Account Number")]
        public string AccountNumber { get; set; }

        [Display(Name = "APWCS Rate")]
        public string WCIFRate { get; set; }
    }
}
