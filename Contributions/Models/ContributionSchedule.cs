using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Models
{
    public class ContributionSchedule
    {
       [Key]
       public int Id { get; set; }
       public string  PeriodFrom { get; set; }
       public string PeriodTo { get; set; }
       public decimal Rate { get; set;  }
       public string InsurableEarnings { get; set; }
       public string Ceiling { get; set; }
       public string Currency { get; set; }
    }
}
