using System;

namespace Portal.Accidents.Dtos
{
    public class SubmissionResultViewModel
    {

        public bool Success { get; set; }
        public string Message { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime SubmissionDate { get; set; } = DateTime.Now;
    }
}
