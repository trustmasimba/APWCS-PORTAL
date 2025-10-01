using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Services.GetBaseCurrency;
using Portal.Services.GetEmployerClearanceCertificateClosingBalance;
using Portal.Services.GetEmployerClosingBalance.Dtos;

namespace Portal.Services.GetEmployerClosingBalance
{
    public class GetEmployerClearanceCertificateClosingBalanceService : IGetEmployerClearanceCertificateClosingBalanceService
    {
        private readonly AppDbContext _dbContext;
        private readonly IGetBaseCurrencyService _getBaseCurrencyService;

        public GetEmployerClearanceCertificateClosingBalanceService(AppDbContext dbContext, IGetBaseCurrencyService getBaseCurrencyService)
        {
            _dbContext = dbContext;
            _getBaseCurrencyService = getBaseCurrencyService;
        }

        public async Task<EmployerClearanceCertificateClosingBalanceResponseDto> GetEmployerClearanceCertificateClosingBalance(
            EmployerClearanceCertificateClosingBalanceRequestDto employerClearanceCertificateClosingBalanceRequestDto)
        {
            // _logger.LogInformation("Now in GetEmployerClosingBalance() in the GetEmployerClosingBalanceService");
            string baseCurrency = await _getBaseCurrencyService.GetBaseCurrency();
            
            try
            {
                using (DbCommand dbCommand = _dbContext.Database.GetDbConnection().CreateCommand())
                {

                    dbCommand.CommandText = "[P4Portal].[uspSelectEmployerBalancesForClearanceCertificate]";
                    dbCommand.CommandType = CommandType.StoredProcedure;
                    
                    dbCommand.Parameters.Add(new SqlParameter("@startDate", SqlDbType.Int)
                        { Value = employerClearanceCertificateClosingBalanceRequestDto.StartDate.ToString("yyyyMMdd") });
                    dbCommand.Parameters.Add(new SqlParameter("@endDate", SqlDbType.Int)
                        { Value = employerClearanceCertificateClosingBalanceRequestDto.EndDate.ToString("yyyyMMdd") });
                    dbCommand.Parameters.Add(new SqlParameter("@bpNumber", SqlDbType.BigInt)
                        { Value = employerClearanceCertificateClosingBalanceRequestDto.BusinessPartnerNumber });
                    dbCommand.Parameters.Add(new SqlParameter("@schemeType ", SqlDbType.NVarChar, 5)
                        { Value = employerClearanceCertificateClosingBalanceRequestDto.SchemeType });
                    //dbCommand.Parameters.Add(new SqlParameter("@baseCurrency  ", SqlDbType.NVarChar, 6)
                    //    { Value = baseCurrency });
                    dbCommand.Parameters.Add(new SqlParameter("@Currency   ", SqlDbType.NVarChar, 6)
                        { Value = employerClearanceCertificateClosingBalanceRequestDto.Currency });

                    dbCommand.Parameters.Add(new SqlParameter("@CurrentMonthBalance", SqlDbType.Decimal)
                        { Direction = ParameterDirection.Output });
                    dbCommand.Parameters.Add(new SqlParameter("@LastMonthBalance", SqlDbType.Decimal)
                    { Direction = ParameterDirection.Output });
                    dbCommand.Parameters.Add(new SqlParameter("@OverallBalance", SqlDbType.Decimal)
                    { Direction = ParameterDirection.Output });

                    if (dbCommand.Connection is not null && dbCommand.Connection?.State != ConnectionState.Open) 
                        await dbCommand.Connection.OpenAsync();

                    await dbCommand.ExecuteNonQueryAsync();

                    EmployerClearanceCertificateClosingBalanceResponseDto maximumInsurableEarningsResponseDto = new()
                    {
                        OverallBalance = (decimal?) dbCommand.Parameters["@OverallBalance"].Value ?? 0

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