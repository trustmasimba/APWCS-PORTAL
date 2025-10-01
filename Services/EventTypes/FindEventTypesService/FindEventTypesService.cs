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
using Portal.Services.EventTypes.Dtos;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;

namespace Portal.Services.EventTypes.FindEventTypesService
{
    public class FindEventTypesService : IFindEventTypesService
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly ILogger<FindPrincipalMemberService> _logger;

        public FindEventTypesService(
            IConfiguration configuration,
            IOptions<ApplicationSettings> applicationSettingsOptions,
            ILogger<FindPrincipalMemberService> logger)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public IEnumerable<SelectListItem> FindEventTypes(string accessToken)
        {
            string memberApiUrl = _applicationSettings.MemberApiUrl;
            string eventTypesEndpoint = string.Concat(memberApiUrl, "/api/v1/look-up-lists/event-types");

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(eventTypesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return GetDropdownList(JsonConvert.DeserializeObject<List<EventTypeDto>>(responseData));
                }

                throw new Exception("Unable to get content");
            }
        }

        private static IEnumerable<SelectListItem> GetDropdownList(IEnumerable<EventTypeDto> eventTypes)
        {
            return eventTypes.Select(eventType => new SelectListItem
            {
                Text = eventType.TypeOfEventDescription,
                Value = eventType.TypeOfEventCode + " " + eventType.TypeOfEventDescription
            }).ToList();
        }
    }
}