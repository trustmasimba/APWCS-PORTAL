using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Portal.Contributions.Services.Find
{
    public class FindContributionRatesService : IFindContributionRatesService
    {
        private readonly AppDbContext _appDbContext;
        private readonly ILogger<FindContributionRatesService> _logger;

        public FindContributionRatesService(AppDbContext appDbContext, ILogger<FindContributionRatesService> logger)
        {
            _logger = logger;
            _appDbContext = appDbContext;
        }

        public async Task<decimal> GetRate(string currencyCode, DateTime valueDate)
        {
            DateTime dateOfPeriod = valueDate;
            _logger.LogInformation($"Getting conversion rate for currency {currencyCode} on {valueDate}");

            if (DateTime.Now.ToString("yyyyMM") == valueDate.ToString("yyyyMM"))
            {
                dateOfPeriod = DateTime.Today;
            }
            else
            {
                int periodYear = dateOfPeriod.Year;
                int periodMonth = dateOfPeriod.Month;
                int lastDayOfMonth = DateTime.DaysInMonth(periodYear, periodMonth);

                dateOfPeriod = DateTime.Parse(lastDayOfMonth + "/" + periodMonth + "/" + periodYear);
            }

            try
            {
                _logger.LogInformation("Now executing the Reg.uspGetContributionsConversionRate stored procedure");
                await using DbCommand dbCommand = _appDbContext.Database.GetDbConnection().CreateCommand();

                dbCommand.CommandText = "Reg.uspGetContributionsConversionRate";
                dbCommand.CommandType = CommandType.StoredProcedure;
                dbCommand.Parameters.Add(new SqlParameter("@Currency", SqlDbType.NVarChar, 10)
                    { Value = currencyCode });
                dbCommand.Parameters.Add(new SqlParameter("@ContributionsConversionRate", SqlDbType.Float)
                    { Direction = ParameterDirection.Output });
                dbCommand.Parameters.Add(new SqlParameter("@ValueDate", SqlDbType.DateTime)
                    { Value = dateOfPeriod });

                if (dbCommand.Connection is not null && dbCommand.Connection.State != ConnectionState.Open)
                    await dbCommand.Connection.OpenAsync();
                await dbCommand.ExecuteNonQueryAsync();

                return Convert.ToDecimal(dbCommand.Parameters["@ContributionsConversionRate"].Value);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                _logger.LogInformation("An error occurred whilst executing the " +
                                       "Reg.uspGetContributionsConversionRate stored procedure");
                return 0;
            }
        }
    }
}