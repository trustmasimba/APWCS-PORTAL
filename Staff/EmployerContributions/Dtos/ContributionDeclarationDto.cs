using System;

namespace Portal.Staff.EmployerContributions.Dtos
{
    public class ContributionDeclarationDto
    {
        public long RowId { get; set; }
        public string Period { get; set; }
        public string Currency { get; set; }
        public string Comments { get; set; }
        public string Verified { get; set; }
        public string BilledBy { get; set; }
        public string SsrNumber { get; set; }
        public DateTime ValidTo { get; set; }
        public string CapturedBy { get; set; }
        public string VerifiedBy { get; set; }
        public DateTime ValidFrom { get; set; }
        public string InspectedBy { get; set; }
        public int InspectionYear { get; set; }
        public int InspectionMonth { get; set; }
        public string BilledStatus { get; set; }
        public DateTime DateBilled { get; set; }
        public string LastUpdatedBy { get; set; }
        public DateTime DateCaptured { get; set; }
        public DateTime DateVerified { get; set; }
        public DateTime DateInspected { get; set; }
        public string InspectionStatus { get; set; }
        public Guid ContributionsGuid { get; set; }
        public DateTime DateLastUpdated { get; set; }
        public int NumberOfEmployeesPobs { get; set; }
        public int NumberOfEmployeesApwcs { get; set; }
        public decimal TotalInsurableEarningsPobs { get; set; }
        public decimal TotalInsurableEarningsApwcs { get; set; }
    }
}
