using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ComplianceCertificate.Models
{
    public class ComplianceCertificateDetails
    {
        public Int64 BPNumber { get; set; }
        public Int64 SequenceNumber { get; set; }
        public string VerificationCode { get; set; }
        public Int32 NumberOfEmployees { get; set; }
        public Guid CertificateGuid { get; set; }
        public string CertificateNumber { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }

    }
}
