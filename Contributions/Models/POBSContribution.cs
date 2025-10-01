using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.Contributions.Models
{
    public class POBSContribution
    {
        [Key]
        public int Id { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public decimal ContributionPercentage { get; set; }

        public decimal MaximumInsurableEarnings { get; set; }
    }
}
