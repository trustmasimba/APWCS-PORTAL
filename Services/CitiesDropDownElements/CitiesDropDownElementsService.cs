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
using Portal.Services.CitiesDropDownElements.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.CitiesDropDownElements
{
    public class CitiesDropDownElementsService : ICitiesDropDownElementsService
    {
        private readonly ILogger<CitiesDropDownElementsService> _logger;
        private readonly ApplicationSettings _applicationSettingsOptions;

        public CitiesDropDownElementsService(
            ILogger<CitiesDropDownElementsService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _applicationSettingsOptions = applicationSettingsOptions.Value;
        }

        public IEnumerable<SelectListItem> GetCitiesDropDownElements(string accessToken)
        {
            string apiUrl = _applicationSettingsOptions.MemberApiUrl;
            string eventTypesEndpoint = string.Concat(apiUrl, "/api/v1/look-up-lists/cities");

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(eventTypesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return GetDropdownList(JsonConvert.DeserializeObject<List<CityDto>>(responseData));
                }

                throw new Exception("Unable to get content");
            }
        }

        private static IEnumerable<SelectListItem> GetDropdownList(IEnumerable<CityDto> eventTypes)
        {
            return eventTypes.Select(eventType => new SelectListItem
            {
                Value = eventType.CityCode,
                Text = eventType.CityName
            }).ToList();
        }
    }
}