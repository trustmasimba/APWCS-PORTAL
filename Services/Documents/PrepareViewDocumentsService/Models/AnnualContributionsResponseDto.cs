using System.Collections.Generic;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class AnnualContributionsResponseDto
    {
        /// <summary>
        ///     Status code
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        ///     Response message
        /// </summary>
        public string ResponseMessage { get; set; }

        /// <summary>
        ///     Sum of this period's contributions
        /// </summary>
        public decimal TotalContributions { get; set; }

        /// <summary>
        ///     Employee details
        /// </summary>
        public EmployeeDetailsDto EmployeeDetailsDto { get; set; }

        /// <summary>
        ///     List of annual contributions
        /// </summary>
        public IEnumerable<AnnualContributionDto> AnnualContributionsDtos { get; set; }
    }
}