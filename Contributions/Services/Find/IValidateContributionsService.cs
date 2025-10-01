using Portal.Contributions.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Find
{
    public interface IValidateContributionsService
    {
        Task<ContributionValidationResponseDto> ValidateContributionAsync(string ssnNumber, string validationType, string ssrNumber, DateTime startDate,
                                                                       string idNumber, string insurableEarnings, string period);
    }
}
