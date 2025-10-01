using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Models
{
    public class AnnualContributionStatistic
    {
        public string MonthName { get; set; }

        public string Period { get; set; }

        public string SsrNumber { get; set; }

        public string Year { get; set; }

        public int DeclaredContributions { get; set; }

        public int UploadedContributions { get; set; }

        public int Variance { get; set; }
        public int VarianceUSD { get; set; }
        public int VarianceZIG { get; set; }

        // public string MonthName { get; set; }
        public int DeclaredContributionsUSD { get; set; }
        public int UploadedContributionsUSD { get; set; }
        public int DeclaredContributionsZIG { get; set; }
        public int UploadedContributionsZIG { get; set; }

    }
}
