using System;

namespace Portal.Services.PrincipalMember.Dtos
{
    public class EmployeePrincipalMemberDto : PrincipalMemberDetailsDto
    {
        public string Region { get; set; }
        public string Currency { get; set; }
        public string Occupation { get; set; }
        public decimal BaseSalary { get; set; }
        public string TimeOfAccident { get; set; }
        public DateTime DateOfAccident { get; set; }
    }
}