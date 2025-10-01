using System;

namespace Portal.Staff.EmployerInspections.Dtos
{
    public class InspectionSheetDto
    {
        public string Year { get; set; }
        public string Month { get; set; }
        public string Period { get; set; }
        public string SsrNumber { get; set; }
        public string CapturedBy { get; set; }
        public decimal TotalPaid { get; set; }
        public string LastEditedBy { get; set; }
        public decimal PobsVariance { get; set; }
        public decimal ApwcsPenalty { get; set; }
        public DateTime DateCaptured { get; set; }
        public decimal ApwcsPremiums { get; set; }
        public decimal PobsSurcharge { get; set; }
        public decimal ApwcsVariance { get; set; }
        public decimal P4SLatePenalty { get; set; }
        public decimal PobsAmountPaid { get; set; }
        public decimal ApwcsAmountPaid { get; set; }
        public string DateLastPaidPobs { get; set; }
        public DateTime DateLastEdited { get; set; }
        public decimal PobsContribution { get; set; }
        public decimal TotalForTheMonth { get; set; }
        public string DateLastPaidApwcs { get; set; }
        public string PobsReceiptNumber { get; set; }
        public string ApwcsReceiptNumber { get; set; }
        public int NumberOfEmployeesPobs { get; set; }
        public int NumberOfEmployeesApwcs { get; set; }
        public decimal PobsBillAdjustment { get; set; }
        public decimal ApwcsBillAdjustment { get; set; }
        public decimal TotalInsurableEarningsPobs { get; set; }
        public decimal TotalInsurableEarningsApwcs { get; set; }
    }
}
