using System;

namespace Portal.EmployerAccident.Dtos
{
    public class ValidatedEmployerEmployeeDto
    {
        public DateTime ToDate { get; set; }
        public string Ministry { get; set; }
        public string CreatedBy { get; set; }
        public DateTime FromDate { get; set; }
        public string Occupation { get; set; }
        public string WorksNumber { get; set; }
        public string WorkStation { get; set; }
        public long EmploymentCount { get; set; }
        public DateTime CreationDate { get; set; }
        public string EmploymentType { get; set; }
        public string NatureOfEmployment { get; set; }
        public string StatusOfEmployment { get; set; }
        public long BusinessPartnerNumber { get; set; }
        public decimal SalaryOnCommencement { get; set; }
    }
}