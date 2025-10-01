using System;
using System.Collections.Generic;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Currency.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;

namespace Portal.Services.Currency.FindAllCurrencies
{
    public class FindAllCurrenciesService : IFindAllCurrenciesService
    {        
        private readonly ApplicationSettings _applicationSettings;
        private readonly ILogger<FindPrincipalMemberService> _logger;

        public FindAllCurrenciesService(
            ILogger<FindPrincipalMemberService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public List<CurrencyDto> FindAllCurrencies()
        {
            string currenciesEndpoint =
                string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/look-up-lists/Currency");

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(currenciesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return JsonConvert.DeserializeObject<List<CurrencyDto>>(responseData);
                }

                throw new Exception("Unable to get content");
            }
        }
    }
}