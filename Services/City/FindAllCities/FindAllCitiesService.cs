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
using Portal.Services.City.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;

namespace Portal.Services.City.FindAllCities
{
    public class FindAllCitiesService : IFindAllCitiesService
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly ILogger<FindPrincipalMemberService> _logger;

        public FindAllCitiesService(
            IOptions<ApplicationSettings> applicationSettingsOptions,
            ILogger<FindPrincipalMemberService> logger)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public IEnumerable<SelectListItem> FindCities(string accessToken)
        {
            string memberApiUrl = _applicationSettings.MemberApiUrl;
            string eventTypesEndpoint = string.Concat(memberApiUrl, "/api/v1/look-up-lists/cities");

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(eventTypesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return GetDropdownList(JsonConvert.DeserializeObject<List<CityDisplayElementDto>>(responseData));
                }

                throw new Exception("Unable to get content");
            }
        }

        private static IEnumerable<SelectListItem> GetDropdownList(IEnumerable<CityDisplayElementDto> eventTypes)
        {
            return eventTypes.Select(eventType => new SelectListItem
            {
                Text = eventType.CityName,
                Value = eventType.CityName  + " (" + eventType.CityCode + ")"
            }).ToList();
        }
    }
}
