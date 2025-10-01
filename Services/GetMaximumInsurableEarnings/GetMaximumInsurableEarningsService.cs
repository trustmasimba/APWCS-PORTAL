using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Notifications.Dtos;
using Portal.Services.GetMaximumInsurableEarnings.Dtos;

namespace Portal.Services.GetMaximumInsurableEarnings
{
    public class GetMaximumInsurableEarningsService : IGetMaximumInsurableEarningsService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<GetMaximumInsurableEarningsService> _logger;
        
        public GetMaximumInsurableEarningsService(AppDbContext context, ILogger<GetMaximumInsurableEarningsService> logger)
        {
            _logger = logger;
            _context = context;
        }
        
        public async Task<MaximumInsurableEarningsResponseDto> GetMaximumInsurableEarnings(DateTime valueDate, string currency)
        {
            _logger.LogInformation("Now in SaveNotification() in the SaveNotificationService");

            try
            {
                using (DbCommand dbCommand = _context.Database.GetDbConnection().CreateCommand())
                {
                    dbCommand.CommandText = "[REG].[uspGetContributionRate]";
                    dbCommand.CommandType = CommandType.StoredProcedure;
                    dbCommand.Parameters.Add(new SqlParameter("@valueDate", SqlDbType.DateTime)
                        { Value = valueDate });
                    dbCommand.Parameters.Add(new SqlParameter("@currency", SqlDbType.VarChar, 6)
                        { Value = currency });

                    dbCommand.Parameters.Add(new SqlParameter("@ContributionPercentage", SqlDbType.Decimal)
                        { Direction = ParameterDirection.Output });
                    dbCommand.Parameters.Add(new SqlParameter("@MaximumInsurableEarnings", SqlDbType.Decimal)
                        { Direction = ParameterDirection.Output });

                    if (dbCommand.Connection?.State != ConnectionState.Open) await dbCommand.Connection?.OpenAsync();

                    await dbCommand.ExecuteNonQueryAsync();

                    MaximumInsurableEarningsResponseDto maximumInsurableEarningsResponseDto = new()
                    {
                        ContributionPercentage = (decimal?) dbCommand.Parameters["@ContributionPercentage"].Value ?? 0,
                        MaximumInsurableEarnings = (decimal?) dbCommand.Parameters["@MaximumInsurableEarnings"].Value ?? 0
                    };
                    
                    return maximumInsurableEarningsResponseDto;
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                _logger.LogError("Error occurred whilst saving inspection approval");
                return null;
            }
        }
    }
}