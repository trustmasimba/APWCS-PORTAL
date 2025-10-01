using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System;

namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactoryInspectionViewModel
    {
        // Existing search properties
        public string FactoryNumber { get; set; } = "";
        public string BusinessPartner { get; set; } = "";

        // Existing result properties
        public string FactoryName { get; set; } = "";
        public string Address { get; set; } = "";
        public string TradingStatus { get; set; } = "";
        public string RegistrationYear { get; set; } = ""; // Keep as string to match your existing implementation

        // Additional properties for inspection submission (matching your view)
        public string ContactName { get; set; } = "";
        public string EmailAddress { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public DateTime? InspectionDate { get; set; }
        public string InspectedBy { get; set; } = "";
        public DateTime? NextInspectionDate { get; set; }
        public string Currency { get; set; } = "ZWL";
        public decimal? CurrencyAmount { get; set; } // This matches your view
        public decimal? RegistrationFee { get; set; }
        public string ReceiptNumber { get; set; } = "";
        public string ComplianceStatus { get; set; } = "";

        // Additional tab properties
        // Ablution Facilities tab - Updated structure
        public DateTime? AblutionFromDate { get; set; }
        public DateTime? AblutionToDate { get; set; }
        public string AblutionComments { get; set; } = "";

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

        // Notes on Findings tab
        public string GeneralFindings { get; set; } = "";
        public string SafetyObservations { get; set; } = "";
        public string ComplianceNotes { get; set; } = "";
        public string RecommendedActions { get; set; } = "";
        public string TimelineForCorrections { get; set; } = "";

        // Documents tab
        public string CertificatesCopied { get; set; } = "";
        public string DocumentsVerified { get; set; } = "";
        public string PhotosTaken { get; set; } = "";
        public string AdditionalDocuments { get; set; } = "";

        // Document uploads - ADDED MISSING PROPERTIES
        public List<string> DocumentNames { get; set; } = new List<string>();
        public List<IFormFile> DocumentFiles { get; set; } = new List<IFormFile>();

        // Defects list
        public List<FactoryDefectItemDto> Defects { get; set; } = new List<FactoryDefectItemDto>();
    }
}
