using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ComplianceCertificate.Models
{
    public class ClosingBalanceForEmployerClearanceCertificate
    {
      public decimal CurrentMonthBalance { get; set; }
        public decimal LastMonthBalance { get; set; }
        public decimal OverallBalance { get; set; }
    }
}
