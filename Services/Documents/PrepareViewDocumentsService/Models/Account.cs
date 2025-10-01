using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    //[Keyless]
    public class Account
    {
        //[Key]
        public long BPNumber { get; set; }
        public DateTime Transaction_Date { get; set; }

        public string Transaction_Type { get; set; }

        public string Reference { get; set; }

        public string Scheme { get; set; }

        public decimal Amount { get; set; }

        public decimal RunningBalance { get; set; }
    }
}