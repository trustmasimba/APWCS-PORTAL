using System;

namespace Portal.Accidents.Dtos
{
    public class LateSubmissionRequestDto
    {
        public DateTime ReportingDate { get; set; }
        public DateTime DateOfAccident { get; set; }
    }
}