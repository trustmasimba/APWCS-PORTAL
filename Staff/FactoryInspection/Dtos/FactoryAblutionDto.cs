using System;

namespace Portal.Staff.FactoryInspection.Dtos
{
    public class FactoryAblutionDto
    {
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

        // Date and Comments fields from actual table
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Comments { get; set; } = "";
    }
}
