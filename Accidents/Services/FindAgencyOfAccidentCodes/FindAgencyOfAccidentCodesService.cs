using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using AutoMapper.Configuration;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Accidents.Dtos;
using Portal.Accidents.Services.FindClaimTypes;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Accidents.Services.FindAgencyOfAccidentCodes
{
    public class FindAgencyOfAccidentCodesService : IFindAgencyOfAccidentCodesService
    {
        private readonly ILogger<FindClaimTypesService> _logger;
        private readonly ApplicationSettings _applicationSettings;

        public FindAgencyOfAccidentCodesService(
            ILogger<FindClaimTypesService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public IEnumerable<SelectListItem> FindAgencyOfAccidentCodes(string accessToken)
        {
            // string baseUrl = "http://10.10.15.150:8013"; // _urlSettings.Value.ApiUrl;
            string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/look-up-lists/AgencyOfAccident";

            using (HttpClient httpClient = new ())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(requestUri).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return GetDropdownList(JsonConvert.DeserializeObject<List<AgencyOfAccidentCodeDto>>(responseData));
                }
                else
                {
                    throw new Exception("Unable to get content");
                }
            }
        }

        private static IEnumerable<SelectListItem> GetDropdownList(IEnumerable<AgencyOfAccidentCodeDto> agencyOfAccidentDtos)
        {
            return agencyOfAccidentDtos.Select(eventType => new SelectListItem
            {
                Value = eventType.Code,
                Text = eventType.CodeDescription
            }).ToList();
        }
    }
}