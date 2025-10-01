using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.RegisterEmployer.Models;

namespace Portal.RegisterEmployer.Services.ValidateMinimumWage
{
    public class ValidateMinimumWageService : IValidateMinimumWageService
    {
        private readonly AppDbContext _appDbContext;
        private readonly ILogger<ValidateMinimumWageService> _logger;

        public ValidateMinimumWageService(AppDbContext appDbContext, ILogger<ValidateMinimumWageService> logger)
        {
            _logger = logger;
            _appDbContext = appDbContext;
        }

        public async Task<ValidateMinimumWageResponseDto> ValidateMinimumWage(
            ValidateMinimumWageRequestDto validateMinimumWageRequestDto)
        {
            try
            {
                await using DbCommand dbCommand = _appDbContext.Database.GetDbConnection().CreateCommand();
                dbCommand.CommandText = "[REG].[uspValidateMinimumWageByFromDate]";
                dbCommand.CommandType = CommandType.StoredProcedure;

                dbCommand.Parameters.Add(new SqlParameter("@PeriodDate", SqlDbType.DateTime)
                    { Value = validateMinimumWageRequestDto.PeriodDate });
                dbCommand.Parameters.Add(new SqlParameter("@TotalWageBill", SqlDbType.Decimal)
                    { Value = validateMinimumWageRequestDto.TotalWageBill });
                dbCommand.Parameters.Add(new SqlParameter("@NumberOfEmployees", SqlDbType.Int)
                    { Value = validateMinimumWageRequestDto.NumberOfEmployees });
                dbCommand.Parameters.Add(new SqlParameter("@Currency", SqlDbType.VarChar, 10)
                    { Value = validateMinimumWageRequestDto.Currency });
                dbCommand.Parameters.Add(new SqlParameter("@IndustryCategory", SqlDbType.VarChar, 50)
                    { Value = validateMinimumWageRequestDto.IndustryCategory });

                dbCommand.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.Int)
                    { Direction = ParameterDirection.Output });
                dbCommand.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int)
                    { Direction = ParameterDirection.Output });
                dbCommand.Parameters.Add(new SqlParameter("@MinimumWage", SqlDbType.Decimal)
                    { Direction = ParameterDirection.Output });
                dbCommand.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 200)
                    { Direction = ParameterDirection.Output });

                if (dbCommand.Connection.State != ConnectionState.Open) await dbCommand.Connection.OpenAsync();

                await dbCommand.ExecuteNonQueryAsync();

                int errorNumber = Convert.ToInt32(dbCommand.Parameters["@ErrorNumber"].Value);
                int rowsAffected = Convert.ToInt32(dbCommand.Parameters["@RowsAffected"].Value);
                decimal minimumWage = Convert.ToDecimal(dbCommand.Parameters["@MinimumWage"].Value);
                string errorMessage = Convert.ToString(dbCommand.Parameters["@ErrorMessage"].Value);

                return new ValidateMinimumWageResponseDto()
                {
                    MinimumWage = minimumWage,
                    ErrorNumber = errorNumber,
                    RowsAffected = rowsAffected,
                    ErrorMessage = errorMessage
                };
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                throw new Exception("An error has occurred whilst trying to validate the minimum wage bill");
            }
        }
    }
}