using System;

namespace Portal.EmploymentsConfirmation.Models
{
    public class EmploymentsConfirmationModel
    {
        public string MemberIdNumber { get; set; } = string.Empty;
        public long? ReferenceNumber { get; set; }
        public string? SSNNumber { get; set; }
        public string? Firstname { get; set; }
        public string? Surname { get; set; }
        public string? CauseOfClaim { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? NameOfEmployer { get; set; }
        public string? SSRNumber { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Currency { get; set; }
        public decimal? LastSalary { get; set; }
        public string? UserName { get; set; }
        public string? CreationSource { get; set; }
    }
}
