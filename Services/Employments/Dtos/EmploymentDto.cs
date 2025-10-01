using System;

namespace Portal.Services.Employments.Dtos
{
    public class EmploymentDto
    {
        public string EmpId { get; set; }
        public long BpNumber { get; set; }
        public string Ministry { get; set; }
        public string TradeName { get; set; }
        public string SsrNumber { get; set; }
        public string Occupation { get; set; }
        public string WorksNumber { get; set; }
        public string WorkStation { get; set; }
        public DateTime StartDate { get; set; }
        public long EmploymentSeq { get; set; }
        public long EmployerBPNumber { get; set; }
        public string? EmploymentEndDate { get; set; }
        public decimal SalaryOnCommencement { get; set; }
        public string EmploymentStatusDescription { get; set; }
        public string NatureOfEmploymentDescription { get; set; }
    }
    
    public class EmploymentViewModel
    {
        public string EmpId { get; set; }
        public string BpNumber { get; set; }
        public string Ministry { get; set; }
        public string StartDate { get; set; }
        public string TradeName { get; set; }
        public string SsrNumber { get; set; }
        public string Occupation { get; set; }
        public string WorksNumber { get; set; }
        public string WorkStation { get; set; }
        public string EmploymentSeq { get; set; }
        public string EmployerBpNumber { get; set; }
        public string EmploymentEndDate { get; set; }
        public string SalaryOnCommencement { get; set; }
        public string EmploymentStatusDescription { get; set; }
        public string NatureOfEmploymentDescription { get; set; }
    }
}