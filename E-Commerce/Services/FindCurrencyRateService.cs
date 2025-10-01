using System;
using System.Data;
using System.Data.Common;
using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Portal.E_Commerce.Services
{
    public class FindCurrencyRateService : IFindCurrencyRateService
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _appDbContext;
        private readonly ILogger<FindCurrencyRateService> _logger;

        public FindCurrencyRateService(
            IMapper mapper,
            AppDbContext appDbContext,
            ILogger<FindCurrencyRateService> logger)
        {
            _mapper = mapper;
            _logger = logger;
            _appDbContext = appDbContext;
        }
        
        public decimal FindCurrencyRate(DateTime valueDate, string currency)
        {
            try
            {
                using (DbCommand dbCommand = _appDbContext.Database.GetDbConnection().CreateCommand())
                {
                    dbCommand.CommandText = "[COL].[uspGetCalculationRate]";
                    dbCommand.CommandType = CommandType.StoredProcedure;
                    
                    dbCommand.Parameters.Add(new SqlParameter("@CurrencyTypeFrom", SqlDbType.VarChar, 5) 
                        { Value = currency });
                    dbCommand.Parameters.Add(new SqlParameter("@CurrencyTypeTo ", SqlDbType.VarChar, 5) 
                        { Value = currency });
                    dbCommand.Parameters.Add(new SqlParameter("@ValueDate ", SqlDbType.DateTime) 
                        { Value = valueDate });

                    dbCommand.Parameters.Add(new SqlParameter("@BuyingRate", SqlDbType.Money) 
                        { Direction = ParameterDirection.Output });
                    dbCommand.Parameters.Add(new SqlParameter("@MiddleRate", SqlDbType.Money) 
                        { Direction = ParameterDirection.Output });
                    dbCommand.Parameters.Add(new SqlParameter("@SellingRate", SqlDbType.Money) 
                        { Direction = ParameterDirection.Output });

                    if (dbCommand.Connection.State != ConnectionState.Open) 
                        dbCommand.Connection.OpenAsync();

                    dbCommand.ExecuteReader();

                    return (decimal) dbCommand.Parameters["@MiddleRate"].Value;
                }   
            }
            catch (Exception exception)
            {
                const string errorMessage = "An error occurred whilst trying to access the employer details";
                _logger.LogError(exception.Message);
                _logger.LogError(errorMessage);
                
                throw new Exception(exception.Message);
            }
        }
    }
}