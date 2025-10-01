using System;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class CertificateNumbers
    {
        public long BPNumber { get; set; }
        public long SequenceNumber { get; set; }
        public string VerificationCode { get; set; }
        public int NumberOfEmployees { get; set; }
        public Guid CertificateGuid { get; set; }
        public string CertificateNumber { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
    }
}