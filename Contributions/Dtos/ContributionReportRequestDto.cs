using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Dtos
{
    public class ContributionReportRequestDto
    {
        //[Required(ErrorMessage = "Filter criteria is required.")]
        public string Criteria { get; set; }

        public string FilterPhrase { get; set; }

        [Required(ErrorMessage = "Starting period is required.")]
        public string From { get; set; }

        [Required(ErrorMessage = "Ending period is required.")]
        public string To { get; set; }
    }
}
