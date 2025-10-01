using Portal.Contributions.Dtos;
using Portal.Contributions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Find
{
    public interface IFindContributionsService
    {
        Task<ContributionsUploadTotalsResponseDto> GetContributionsUploadTotalsAsync(DateTime period, string ssrNumber, string currency, decimal rate);

        Task<SubmittedPreviousContributionDto> HasSubmittedPreviousContributionsAsync(string Period, string SSRNumber, DateTime CommencementDate);

        Task<List<ContibutionUploadHistory>> GetContributionsHistoryAsync(string ssrNumber);
    }
}
