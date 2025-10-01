using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class PersonEmployment
    {
        public string TradeName { get; set; }
        public string SSRNumber { get; set; }
        public DateTime StartDate { get; set; }
        public string EndDate { get; set; }
        public string EmploymentStatusDescriptiuon { get; set; }
    }
}