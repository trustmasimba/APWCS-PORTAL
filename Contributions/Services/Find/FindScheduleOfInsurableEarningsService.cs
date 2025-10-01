using Microsoft.EntityFrameworkCore;
using Portal.Contributions.Dtos;
using Portal.Contributions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Find
{
    public class FindScheduleOfInsurableEarningsService : IFindScheduleOfInsurableEarningsService
    {
        public readonly AppDbContext _context;

        public FindScheduleOfInsurableEarningsService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<ContributionSchedule>> GetScheduleOfInsurableEarnings()
        {
            try
            {
                List<ContributionSchedule> schedule = await _context.ContributionsSchedule.FromSqlRaw<ContributionSchedule>(
                                                       $"EXEC REG.uspGetScheduleOfInsurableEarnings").ToListAsync();

                return schedule;
            }catch(Exception ex)
            {
                return null;
            }
        }



        public async Task<ContributionCeilingResponseDto> GetContributionCeiling(DateTime periodDate)
        {
            try
            {
                List<MaximumInsurablEarning> maximumInsurablEarnings = await _context.MaximumInsurablEarnings.FromSqlRaw<MaximumInsurablEarning>(
                                                       $"Set dateformat dmy; EXEC [SelfServicePortal].[uspGetMaximumInsurableearning] @PeriodDate= '{periodDate.ToString("dd/MM/yyyy")}'").ToListAsync();
                return maximumInsurablEarnings is not null && maximumInsurablEarnings.Any()
                           ? GetSuccessObject(maximumInsurablEarnings.FirstOrDefault())
                           : GetNotFoundObject("Could find declarations for the selected period.");
            }
            catch (Exception ex)
            {
                return GetNotFoundObject("Could find declarations for the selected period.");
            }
        }


        private static ContributionCeilingResponseDto GetNotFoundObject(string message)
        {
            return new()
            {
                maximumInsurablEarning = null,
                IsSuccessful = false,
                Message = message
            };
        }


        private ContributionCeilingResponseDto GetSuccessObject(MaximumInsurablEarning maximumInsurablEarning)
        {
            return new()
            {
                maximumInsurablEarning = maximumInsurablEarning,
                IsSuccessful = true,
                Message = "",
            };
        }

    }
}
