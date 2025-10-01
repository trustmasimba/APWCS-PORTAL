namespace Portal.Staff.EmployerContributions.Dtos
{
    public class GetContributionsReportRequestDto
    {
        public string PeriodTo { get; set; }
        public string UserName { get; set; }
        public string SsrNumber { get; set; }
        public string PeriodFrom { get; set; }
        public long BusinessPartnerNumber { get; set; }
    }
}
