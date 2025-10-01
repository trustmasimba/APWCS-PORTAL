namespace Portal.Staff.EmployerStatement.Dtos
{
    public class GetEmployerStatementRequestDto
    {
        public string EndDate { get; set; }
        public string SsrNumber { get; set; }
        public string StartDate { get; set; }
        public long BusinessPartnerNumber { get; set; }
    }
}
