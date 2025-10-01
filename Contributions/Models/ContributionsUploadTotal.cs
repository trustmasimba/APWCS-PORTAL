using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Models
{
    public class ContributionsUploadTotal
    {
        public string Period { get; set; }
        public string SSRNumber { get; set; }
        public Int32 EmployeeCount { get; set; }
        public decimal InsurableEarningsTotalPOBS { get; set; }
        public decimal ContributionsTotalPOBS { get; set; }
        public decimal BasicWCIFTotal { get; set; }
        public decimal ActualInsurableEarningsTotal { get; set; }
    }
}
