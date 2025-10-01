using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.Contributions.Models;
using Portal.Convertors;
using Portal.EmployerDetails.Models;
using Portal.EmployerDetails.Services.Find;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Find
{
    public class FindSchemeRatesService : IFindSchemeRatesService
    {
        private readonly AppDbContext _context;
        private readonly IFindEmployerServices _findEmployerServices;
        private readonly IPeriodToDateConvertor _periodToDateConvertor;
        public FindSchemeRatesService(AppDbContext context,
            IFindEmployerServices findEmployerServices,
            IPeriodToDateConvertor periodToDateConvertor)
        {
            _context = context;
            _findEmployerServices = findEmployerServices;
            _periodToDateConvertor = periodToDateConvertor;
        }

        public async Task<SchemesRatesResponseDto> GetSchemeRatesAsync(string SSRNumber, string period)
        {
            try
            {
                DateTime fg = _periodToDateConvertor.ConvertToDate(period, "start");
                CurrentEmployer currentEmployer = await _findEmployerServices.GetCurrentEmployerDetails(SSRNumber);
                POBSContribution pobsContribution = await GetPOBSRatesAsync(fg);

                SchemesRates p = new()
                {
                    SSRNumber = SSRNumber,
                    IndustryCode = currentEmployer.IndustryCode,
                    WCIFRate = currentEmployer.WCIFRate,
                    PobsEERate = pobsContribution.ContributionPercentage / 2,
                    PobsERRate = pobsContribution.ContributionPercentage / 2,
                    PobsRate = pobsContribution.ContributionPercentage,
                    MaximumInsurableEarnings = pobsContribution.MaximumInsurableEarnings
                };
                SchemesRatesResponseDto reponse = new()
                {
                    IsSuccessful = true,
                    Message = "",
                    schemesRates = p
                };
                //Serilog.Log.Information($"Contributions Calculator => Successfully retrieved schemes rates.");
                return reponse;
            }
            catch (Exception exception)
            {
                //Serilog.Log.Error($"Contributions Calculator => {exception.Message}");
                SchemesRatesResponseDto reponse = new()
                {
                    IsSuccessful = false,
                    Message = "",
                    schemesRates = null
                };
                return reponse;
            }
            
        }

        public async Task<POBSContribution> GetPOBSRatesAsync(DateTime period)
        {
            // Create output parameters
            var contributionPercentageParam = new SqlParameter
            {
                ParameterName = "@ContributionPercentage",
                SqlDbType = SqlDbType.Decimal,
                Precision = 18,
                Scale = 5,
                Direction = ParameterDirection.Output
            };

            var maximumInsurableEarningsParam = new SqlParameter
            {
                ParameterName = "@MaximumInsurableEarnings",
                SqlDbType = SqlDbType.Decimal,
                Precision = 18,
                Scale = 2,
                Direction = ParameterDirection.Output
            };

            // Create input parameters
            var valueDateParam = new SqlParameter("@ValueDate", period.ToString("MM/dd/yyyy"));
            var currencyParam = new SqlParameter("@Currency", "usd");

            // Execute the stored procedure
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC [REG].[uspGetContributionRate] @ValueDate, @Currency, @ContributionPercentage OUTPUT, @MaximumInsurableEarnings OUTPUT",
                valueDateParam,
                currencyParam,
                contributionPercentageParam,
                maximumInsurableEarningsParam);

            // Check if we got valid output values
            if (contributionPercentageParam.Value == DBNull.Value ||
                maximumInsurableEarningsParam.Value == DBNull.Value)
            {
                return null; // or handle the case where no data is found
            }

            // Create and return the POBSContribution object
            return new POBSContribution
            {
                ContributionPercentage = Convert.ToDecimal(contributionPercentageParam.Value),
                MaximumInsurableEarnings = Convert.ToDecimal(maximumInsurableEarningsParam.Value),
                FromDate = period, // You might need to adjust this based on your business logic
                ToDate = period,   // You might need to adjust this based on your business logic
                Id = 0 // You might need to set this appropriately
            };
        }
    }
}
