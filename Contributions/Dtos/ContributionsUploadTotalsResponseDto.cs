using Portal.Contributions.Models;
using System.Collections.Generic;

namespace Portal.Contributions.Dtos
{
    public class ContributionsUploadTotalsResponseDto
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public ContributionsUploadTotal  contributionsUploadTotal { get; set; }
    }
}
