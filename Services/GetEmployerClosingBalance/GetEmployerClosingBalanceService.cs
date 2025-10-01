using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Services.GetBaseCurrency;
using Portal.Services.GetEmployerClosingBalance.Dtos;

namespace Portal.Services.GetEmployerClosingBalance
{
    public class GetEmployerClosingBalanceService : IGetEmployerClosingBalanceService
    {
        private readonly AppDbContext _dbContext;
        private readonly IGetBaseCurrencyService _getBaseCurrencyService;

        public GetEmployerClosingBalanceService(AppDbContext dbContext, IGetBaseCurrencyService getBaseCurrencyService)
        {
            _dbContext = dbContext;
            _getBaseCurrencyService = getBaseCurrencyService;
        }

        public async Task<EmployerClosingBalanceResponseDto> GetEmployerClosingBalance(
            EmployerClosingBalanceRequestDto employerClosingBalanceRequestDto)
        {
            // _logger.LogInformation("Now in GetEmployerClosingBalance() in the GetEmployerClosingBalanceService");
            string baseCurrency = await _getBaseCurrencyService.GetBaseCurrency();
            
            try
            {
                using (DbCommand dbCommand = _dbContext.Database.GetDbConnection().CreateCommand())
                {
                    dbCommand.CommandText = "[P4Portal].[uspSelectClosingBalanceForEmployerOtherCurrency]";
                    dbCommand.CommandType = CommandType.StoredProcedure;
                    
                    dbCommand.Parameters.Add(new SqlParameter("@startDate", SqlDbType.Int)
                        { Value = employerClosingBalanceRequestDto.StartDate.ToString("yyyyMMdd") });
                    dbCommand.Parameters.Add(new SqlParameter("@endDate", SqlDbType.Int)
                        { Value = employerClosingBalanceRequestDto.EndDate.ToString("yyyyMMdd") });
                    dbCommand.Parameters.Add(new SqlParameter("@bpNumber", SqlDbType.BigInt)
                        { Value = employerClosingBalanceRequestDto.BusinessPartnerNumber });
                    dbCommand.Parameters.Add(new SqlParameter("@schemeType ", SqlDbType.NVarChar, 5)
                        { Value = employerClosingBalanceRequestDto.SchemeType });
                    dbCommand.Parameters.Add(new SqlParameter("@baseCurrency  ", SqlDbType.NVarChar, 6)
                        { Value = baseCurrency });
                    dbCommand.Parameters.Add(new SqlParameter("@toCurrency   ", SqlDbType.NVarChar, 6)
                        { Value = employerClosingBalanceRequestDto.ToCurrency });

                    dbCommand.Parameters.Add(new SqlParameter("@amount", SqlDbType.Decimal)
                        { Direction = ParameterDirection.Output });

                    if (dbCommand.Connection is not null && dbCommand.Connection?.State != ConnectionState.Open) 
                        await dbCommand.Connection.OpenAsync();

                    await dbCommand.ExecuteNonQueryAsync();

                    EmployerClosingBalanceResponseDto maximumInsurableEarningsResponseDto = new()
                    {
                        Amount = (decimal?) dbCommand.Parameters["@amount"].Value ?? 0
                    };
                    
                    return maximumInsurableEarningsResponseDto;
                }
            }
            catch (Exception exception)
            {
                // _logger.LogError(exception.Message);
                // _logger.LogError("Error occurred whilst saving inspection approval");
                return null;
            }
        }
    }
}   