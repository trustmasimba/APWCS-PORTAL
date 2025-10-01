using System;

namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactoryInspectionRequestDto
    {
        // Factory Information
        public string FactoryNumber { get; set; }
        public string BusinessPartner { get; set; }
        public string FactoryAddress { get; set; }
        public string FactoryName { get; set; }
        public string TradingStatus { get; set; }
        public int? RegistrationYear { get; set; }

        // Contact Information
        public string ContactName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNumber { get; set; }

        // Inspection Details
        public DateTime InspectionDate { get; set; }
        public string InspectedBy { get; set; }
        public DateTime? NextInspectionDate { get; set; }
        public string Currency { get; set; }
        public decimal Amount { get; set; }
        public decimal RegistrationFee { get; set; }
        public string ReceiptNumber { get; set; }
        public string ComplianceStatus { get; set; }

        // Defects as comma-separated string (e.g., "1,5,8,12")
        public string DefectIds { get; set; }

        // Additional tab properties
        // Ablution Facilities - Updated structure
        public DateTime? AblutionFromDate { get; set; }
        public DateTime? AblutionToDate { get; set; }
        public string AblutionComments { get; set; }

        // Number of Employees
        public int MaleManagement { get; set; }
        public int FemaleManagement { get; set; }
        public int MaleStaff { get; set; }
        public int FemaleStaff { get; set; }

        // Toilet Facilities - Management
        public int MgmtUrinals { get; set; }
        public int MgmtWashBasins { get; set; }
        public int MgmtShower { get; set; }
        public int MgmtWaterCistern { get; set; }

        // Toilet Facilities - Staff
        public int StaffUrinals { get; set; }
        public int StaffWashBasins { get; set; }
        public int StaffShower { get; set; }
        public int StaffWaterCistern { get; set; }

        // Lockers/Change/Meal/Rest Room - Management
        public int MgmtChangeRoom { get; set; }
        public int MgmtLockers { get; set; }
        public int MgmtMealRooms { get; set; }
        public int MgmtRestRooms { get; set; }

        // Lockers/Change/Meal/Rest Room - Staff
        public int StaffChangeRoom { get; set; }
        public int StaffLockers { get; set; }
        public int StaffMealRooms { get; set; }
        public int StaffRestRooms { get; set; }

        public int AblutionSeq { get; set; }

        // Notes on Findings
        public string GeneralFindings { get; set; }
        public string SafetyObservations { get; set; }
        public string ComplianceNotes { get; set; }
        public string RecommendedActions { get; set; }
        public string TimelineForCorrections { get; set; }

        // Documents
        public string CertificatesCopied { get; set; }
        public string DocumentsVerified { get; set; }
        public string PhotosTaken { get; set; }
        public string AdditionalDocuments { get; set; }

    }
}
