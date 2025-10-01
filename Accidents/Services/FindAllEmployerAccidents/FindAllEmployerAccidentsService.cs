using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Accidents.Dtos;
using Portal.Accidents.Services.FindAccidentStatusCodes;
using Portal.EmployerDetails.Models;
using Portal.EmployerDetails.Services.Find;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Accidents.Services.FindAllEmployerAccidents
{
    public class FindAllEmployerAccidentsService : IFindAllEmployerAccidentsService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IOptions<UrlSettings> _urlSettings;
        private readonly ILogger<FindAllEmployerAccidentsService> _logger;
        private readonly IFindAccidentStatusCodesService _findAccidentStatusCodesService;

        public FindAllEmployerAccidentsService(
            AppDbContext appDbContext,
            IOptions<UrlSettings> urlSettings,
            ILogger<FindAllEmployerAccidentsService> logger,
            IFindAccidentStatusCodesService findAccidentStatusCodesService)
        {
            _urlSettings = urlSettings;
            _appDbContext = appDbContext;
            _findAccidentStatusCodesService = findAccidentStatusCodesService;
            _logger = logger;
        }

        public async Task<AccidentResponseDto> FindAllAccidents(string employerSsrNumber)
        {
            _logger.LogInformation("Now in FindAllAccidents() in the FindAllEmployerAccidentsService");
            string baseUrl = string.Concat(_urlSettings.Value.ApiUrl, "/api/v1/accidents/get-accidentsbyemployer/");
            
            long employerBusinessPartnerNumber = await GetCurrentEmployerBusinessPartnerNumber(employerSsrNumber);
            
            string employerAccidentsEndpointUrl = string.Concat(baseUrl, employerBusinessPartnerNumber);

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(employerAccidentsEndpointUrl).Result;

                try
                {
                    if (!httpResponseMessage.IsSuccessStatusCode)
                        throw new Exception("Unable to get content");
                    
                    _logger.LogInformation($"Successfully retrieved employer {employerSsrNumber} accidents.");
                    
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    AccidentResponseDto accidentResponseDto =
                        JsonConvert.DeserializeObject<AccidentResponseDto>(responseData);

                    return accidentResponseDto;
                }
                catch (Exception exception)
                {
                    Console.WriteLine(exception);
                    throw;
                }
            }
            
            async Task<long> GetCurrentEmployerBusinessPartnerNumber(string ssrNumber)
            {
                try
                {
                    List<CurrentEmployer> currentEmployer = await _appDbContext.CurrentEmployers.FromSqlRaw(
                        "EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}",
                        ssrNumber).ToListAsync();
                    return currentEmployer is not null && currentEmployer.Any()
                        ? currentEmployer.FirstOrDefault().BusinessPartnerNumber
                        : 0;
                }
                catch (Exception)
                {
                    return 0;
                }
            }
        }
    }
}