using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class PersonIDNumber
    {
        public string SSNNumber { get; set; }
        public long BPNumber { get; set; }
        public string IDNumber { get; set; }
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public DateTime BirthDate { get; set; }
    }
}