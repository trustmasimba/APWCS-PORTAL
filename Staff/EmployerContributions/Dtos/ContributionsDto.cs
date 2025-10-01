using System;

namespace Portal.Staff.EmployerContributions.Dtos
{
    public class ContributionsDto
    {
        public string Period { get; set; }
        public string Surname { get; set; }
        public string FirstName { get; set; }
        public DateTime EndDate { get; set; }
        public string SsrNumber { get; set; }
        public string SsnNumber { get; set; }
        public string NationalId { get; set; }
        public string CapturedBy { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime BirthDate { get; set; }
        public string AuthorizedBy { get; set; }
        public DateTime DateCaptured { get; set; }
        public decimal NpsContribution { get; set; }
        public DateTime DateAuthorized { get; set; }
        public decimal ActualContribution { get; set; }
        public long BusinessPartnerNumber { get; set; }
        public decimal NpsInsurableEarning { get; set; }
        public string ActualInsurableEarning { get; set; }
        public string InsurableEarningVariance { get; set; }
        public decimal NpsContributionVariance { get; set; }
    }
}
