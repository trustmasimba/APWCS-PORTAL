using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Accidents.Dtos;
using Portal.Accidents.Services.FindClaimTypes;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Accidents.Services.FindCurrencyCodes
{
    public class FindCurrencyCodesService : IFindCurrencyCodesService
    {
        private readonly IOptions<UrlSettings> _urlSettings;
        private readonly ILogger<FindClaimTypesService> _logger;

        public FindCurrencyCodesService(IOptions<UrlSettings> urlSettings, ILogger<FindClaimTypesService> logger)
        {
            _logger = logger;
            _urlSettings = urlSettings;
        }

        public IEnumerable<SelectListItem> FindCurrencyCodes(string accessToken)
        {
            string baseUrl = _urlSettings.Value.ApiUrl;
            string claimTypesEndpoint = string.Concat(baseUrl, "/api/v1/look-up-lists/Currency");

            using (HttpClient httpClient = new ())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(claimTypesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return GetDropdownList(JsonConvert.DeserializeObject<List<CurrencyCodeDto>>(responseData));
                }
                else
                {
                    throw new Exception("Unable to get content");
                }
            }
        }

        private static IEnumerable<SelectListItem> GetDropdownList(IEnumerable<CurrencyCodeDto> currencyCodeDtos)
        {
            return currencyCodeDtos.Select(eventType => new SelectListItem
            {
                Value = eventType.Code,
                Text = eventType.CodeDescription
            }).ToList();
        }
    }
}