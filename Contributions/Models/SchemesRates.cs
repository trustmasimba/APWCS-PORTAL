using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Models
{
    public class SchemesRates
    {
        public string SSRNumber { get; set; }
        public string IndustryCode { get; set; }
        public string WCIFRate { get; set; }
        public decimal PobsEERate { get; set; }
        public decimal PobsERRate { get; set; }
        public decimal PobsRate { get; set; }
        public decimal MaximumInsurableEarnings { get; set; }


    }
}
