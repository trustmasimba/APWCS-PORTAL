using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class P4Header
    {
        public string Period { get; set; }

        public string SSRNumber { get; set; }

        public int NumberOfEmployeesPOBS { get; set; }

        public int NumberOfEmployeesAPWCS { get; set; }

        public decimal TotalInsurableEarningsPOBS { get; set; }

        public decimal TotalInsurableEarningsAPWCS { get; set; }

        public decimal ContributionPercentage { get; set; }

        public decimal MaximumInsurableEarnings { get; set; }

        public DateTime DateCaptured { get; set; }
        public string InspectionStatus { get; set; }
    }
}