using System;

namespace Portal.Claims.Dtos
{
    public class EmploymentDeclaration
    {
        public string Surname { get; set; }
        public string Currency { get; set; }
        public string Username { get; set; }
        public DateTime ToDate { get; set; }
        public string SsrNumber { get; set; }
        public string SsnNumber { get; set; }
        public string FirstName { get; set; }
        public DateTime FromDate { get; set; }
        public decimal LastSalary { get; set; }
        public string CauseOfClaim { get; set; }
        public long ReferenceNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string MemberIdNumber { get; set; }
        public string NameOfEmployer { get; set; }
        public string CreationSource { get; set; }
    }
}