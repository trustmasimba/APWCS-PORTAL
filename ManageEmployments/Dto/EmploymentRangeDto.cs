using System;

namespace Portal.ManageEmployments.Dto
{
    public class EmploymentRangeDto
    {
        public string SSRNumber { get; set; }

        public string SSNNumber { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }
    }
}
