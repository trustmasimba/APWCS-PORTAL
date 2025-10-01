namespace Portal.Staff.EmployerInspections.Dtos
{
    public class ApproveOrDeclineInspectionReportRequestDto
    {
        public string Username { get; set; }
        public string IsApprove { get; set; }
        public string BatchNumber { get; set; }
        public string DeclineReason { get; set; }
        public long BatchReferenceNumber { get; set; }
        public long BusinessPartnerNumber { get; set; }
    }
}
