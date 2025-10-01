using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ComplianceCertificate.Models
{
    public class CertificateEmployerAndValidityDetails
    {
        public string SSRnumber { get; set; }
        public string TradeName { get; set; }
        public string ValidityStartDate { get; set; }
        public string ValidityEndDate { get; set; }
        public string CommencementDate { get; set; }
        public string ClosingDate { get; set; }
    }
}
