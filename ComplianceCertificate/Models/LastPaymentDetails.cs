using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ComplianceCertificate.Models
{
    public class LastPaymentDetails
    {
        public Int32 ValidMonths { get; set; }
        public DateTime DateLastPaid { get; set; }
        public Decimal TotalPaid { get; set; }
        public string EmployerClass { get; set; }
        public Int32 NumberOfActiveEmployees { get; set; }

        public Int32 NumberOfUploadedP4Employees { get; set; }

        public DateTime LastDateOfP4Uploads { get; set; }
    }
}
