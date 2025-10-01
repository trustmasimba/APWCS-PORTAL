using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ComplianceCertificate.Models
{
    public class CertificateResponse
    {
        public string TradeName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public string CertificateNumber { get; set; }
        public string SSRNumber { get; set; }
        public string VerificationCode { get; set; }



    }
}
