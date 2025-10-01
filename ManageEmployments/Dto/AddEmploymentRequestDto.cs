using System;

namespace Portal.ManageEmployments.Dto
{
    public class AddEmploymentRequestDto
    {
        /*
         * string empStartDate,
            string empEndDate, string empCurrency, string empStartSalary, string empWorksNumber, string empWorkStation,
            string empOccupation, string empNatureOfEmp, string empStatusEmp,
            string empMinistry, string personBP
         */  
        public string Currency { get; set; }
        public string Ministry { get; set; }
        public string TradeName { get; set; }
        public DateTime? EndDate { get; set; } 
        public string Occupation { get; set; }  
        public DateTime StartDate { get; set; }
        public string CurrentUser { get; set; }
        public string StartSalary { get; set; }
        public string WorksNumber { get; set; }
        public string WorkStation { get; set; }
        public string EmploymentStatus { get; set; }
        public string NatureOfEmployment { get; set; }
        public long EmployerBusinessPartnerNumber { get; set; }
        public long EmployeeBusinessPartnerNumber { get; set; }
    }
}