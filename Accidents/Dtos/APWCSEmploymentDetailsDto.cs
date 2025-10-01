namespace Portal.Accidents.Dtos
{
    public class APWCSEmploymentDetailsDto
    {
        public string EmployerName { get; set; }
        public string SsrNumber { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }


        // Add missing properties
        public string Occupation { get; set; }
        public string Currency { get; set; }
        public decimal BasicMonthlyEarnings { get; set; }
        public string Region { get; set; } // Add this property
    }
}
