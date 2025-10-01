using System;

namespace Portal.Claims.Dtos
{
    public class EmploymentDeclarationDto
    {
        public DateTime EndDate { get; set; }
        public string SsrNumber { get; set; }
        public DateTime StartDate { get; set; }
        public string EmployerName { get; set; }
    }
}