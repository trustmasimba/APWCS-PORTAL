using Portal.Contributions.Dtos;
using System;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Find
{
    public interface IFindContributionsReportService
    {
        Task<ContributionReportResponseDto> GetContributionsAsync(string ssrNumber,
                                                                               string Criteria,
                                                                               string FilterPhrase,
                                                                               DateTime fromDate,
                                                                               DateTime ToDate);
    }

}
