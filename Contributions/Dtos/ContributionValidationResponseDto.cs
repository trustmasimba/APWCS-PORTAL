using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Dtos
{
    public class ContributionValidationResponseDto
    {
        public string Errors { get; set; }
        public string SystemSsn { get; set; }
        public string  PersonBp { get; set; }
        public string IsOk { get; set; }
    }
}
