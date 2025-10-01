using Portal.Contributions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Find
{
    public interface IFindContributionsUploadStatisticsService
    {
        Task<List<AnnualContributionStatistic>> GetAnnualContributionStatistic(string ssrNumber, string Year);
    }
}
