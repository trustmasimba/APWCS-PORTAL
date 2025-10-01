namespace Portal.Staff.EmployerContributions.Dtos
{
    public class GetContributionsViewModel
    {
        public string PeriodEnd { get; set; }
        public string SsrNumber { get; set; }
        public string PeriodStart { get; set; }
        public long BusinessPartnerNumber { get; set; }
    }
}
