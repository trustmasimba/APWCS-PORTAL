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
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;
using Portal.Services.Regions.Dtos;

namespace Portal.Services.Regions.FindRegionsService
{
    public class FindRegionsService : IFindRegionsService
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly ILogger<FindPrincipalMemberService> _logger;

        public FindRegionsService(
            IConfiguration configuration,
            IOptions<ApplicationSettings> applicationSettingsOptions,
            ILogger<FindPrincipalMemberService> logger)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public IEnumerable<SelectListItem> FindRegion(string accessToken)
        {
            string memberApiUrl = _applicationSettings.MemberApiUrl;
            string eventTypesEndpoint = string.Concat(memberApiUrl, "/api/v1/look-up-lists/regions");

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(eventTypesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return GetDropdownList(JsonConvert.DeserializeObject<List<RegionDto>>(responseData));
                }

                throw new Exception("Unable to get content");
            }
        }

        private static IEnumerable<SelectListItem> GetDropdownList(IEnumerable<RegionDto> eventTypes)
        {
            return eventTypes.Select(eventType => new SelectListItem
            {
                Value = eventType.Code,
                Text = eventType.CodeDescription
            }).ToList();
        }
    }
}