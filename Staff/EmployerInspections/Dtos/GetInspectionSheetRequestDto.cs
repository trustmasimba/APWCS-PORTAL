using System;

namespace Portal.Staff.EmployerInspections.Dtos
{
    public class GetInspectionSheetRequestDto
    {
        public DateTime ToDate { get; set; }
        public string BatchNumber { get; set; }
        public DateTime CommencementDate { get; set; }
        public string SsrNumber { get; set; }
        public DateTime FromDate { get; set; }
    }
}
