using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class GetDateLastPaid
    {
        public int ValidMonths { get; set; }
        public DateTime DateLastPaid { get; set; }
        public decimal TotalPaid { get; set; }
        public string EmployerClass { get; set; }
        public int NumberOfActiveEmployees { get; set; }

        public int NumberOfUploadedP4Employees { get; set; }

        public DateTime LastDateOfP4Uploads { get; set; }
    }
}