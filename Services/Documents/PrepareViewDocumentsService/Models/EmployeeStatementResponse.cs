using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class EmployeeStatementResponse
    {
        public string EmploymentPeriod { get; set; }
        public string SSRNumber { get; set; }
        public string TradeName { get; set; }
        public decimal Contributions { get; set; }
        public DateTime MembershipDate { get; set; }
        public string CurrentEmployer { get; set; }
    }
}