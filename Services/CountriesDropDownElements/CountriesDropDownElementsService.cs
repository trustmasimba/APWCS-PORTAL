using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.CountriesDropDownElements.dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.CountriesDropDownElements
{
    public class CountriesDropDownElementsService : ICountriesDropDownElementsService
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly ILogger<CountriesDropDownElementsService> _logger;

        public CountriesDropDownElementsService(
            ILogger<CountriesDropDownElementsService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public IEnumerable<SelectListItem> GetCountriesDropDownElements(string accessToken)
        {
            string apiUrl = _applicationSettings.MemberApiUrl;
            string eventTypesEndpoint = string.Concat(apiUrl, "/api/v1/look-up-lists/countries");

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(eventTypesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return GetDropdownList(JsonConvert.DeserializeObject<List<CountryDto>>(responseData));
                }

                throw new Exception("Unable to get content");
            }
        }

        private static IEnumerable<SelectListItem> GetDropdownList(IEnumerable<CountryDto> eventTypes)
        {
            return eventTypes.Select(eventType => new SelectListItem
            {
                Value = eventType.Code,
                Text = eventType.Description
            }).ToList();
        }
    }
}