using System;
using System.ComponentModel.DataAnnotations;

namespace Portal.Contributions.Dtos
{
    public class MaximumInsurablEarning
    {
        [Key]
        public int Id { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public Decimal ContributionPercentage { get; set; }
        public Decimal MaximumInsurableEarnings { get; set; }
        
    }
}
