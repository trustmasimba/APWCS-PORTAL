using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Services.GetBaseCurrency.Dtos;

namespace Portal.Services.GetBaseCurrency
{
    public class GetBaseCurrencyService : IGetBaseCurrencyService
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _employerDbContext;
        private readonly ILogger<GetBaseCurrencyService> _logger;

        public GetBaseCurrencyService(
            IMapper mapper,
            AppDbContext employerDbContext,
            ILogger<GetBaseCurrencyService> logger)
        {
            _mapper = mapper;
            _logger = logger;
            _employerDbContext = employerDbContext;
        }

        public async Task<string> GetBaseCurrency()
        {
            _logger.LogInformation("Now in GetBaseCurrency() method in the GetBaseCurrencyService");
            
            try
            {
                List<BaseCurrencyDto> baseCurrencyDtos = await _employerDbContext.BaseCurrency
                    .FromSqlRaw("EXEC [COL].[uspGetBaseCurrency]")
                    .ToListAsync();

                return baseCurrencyDtos is not null
                    ? baseCurrencyDtos[0].BaseCurrency
                    : throw new NullReferenceException("Failed to access base currency from the DB.");
            }
            catch (Exception exception)
            {
                const string errorMessage = "An error occurred whilst trying to access the employer details";
                _logger.LogError(errorMessage);
                _logger.LogError(exception.Message);

                throw new Exception(exception.Message);
            }
        }
    }
}