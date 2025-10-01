using Portal.Contributions.Dtos;
using Portal.Contributions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Find
{
    public interface IFindScheduleOfInsurableEarningsService
    {
        Task<List<ContributionSchedule>> GetScheduleOfInsurableEarnings();

        Task<ContributionCeilingResponseDto> GetContributionCeiling(DateTime periodDate);
    }
}
