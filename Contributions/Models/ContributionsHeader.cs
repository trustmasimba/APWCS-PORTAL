using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Models
{
    public class ContributionsHeader
    {
        public string Period { get; set; }
        public string SsrNumber { get; set; }
        public int NumberOfEmployeesPobs { get; set; }
        public int NumberOfEmployeesApwcs { get; set; }
        public decimal TotalInsurableEarningsPobs { get; set; }
        public decimal TotalInsurableEarningsApwcs { get; set; }
        public decimal ContributionPercentage { get; set; }
        public decimal MaximumInsurableEarnings { get; set; }
        public DateTime DateCaptured { get; set; }
        public string InspectionStatus { get; set; }
        public string Currency { get; set; }
        public decimal ContributionsConversionRate { get; set; }
    }
}
