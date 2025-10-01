using System;

namespace Portal.RegisterEmployer.Models
{
    public class ValidateMinimumWageRequestDto
    {
        public string Currency { get; set; }
        public DateTime PeriodDate { get; set; }
        public decimal TotalWageBill { get; set; }
        public int NumberOfEmployees { get; set; }
        public string IndustryCategory { get; set; }    
    }
}