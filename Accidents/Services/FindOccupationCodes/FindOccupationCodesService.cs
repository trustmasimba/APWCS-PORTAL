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

namespace Portal.Accidents.Services.FindOccupationCodes
{
    public class FindOccupationCodesService : IFindOccupationCodesService
    {
        private readonly IOptions<UrlSettings> _urlSettings;
        private readonly ILogger<FindClaimTypesService> _logger;

        public FindOccupationCodesService(IOptions<UrlSettings> urlSettings, ILogger<FindClaimTypesService> logger)
        {
            _logger = logger;
            _urlSettings = urlSettings;
        }

        public IEnumerable<SelectListItem> FindOccupationCodes(string accessToken)
        {
            string baseUrl = "http://10.10.15.150:8013"; // _urlSettings.Value.ApiUrl;
            string claimTypesEndpoint = string.Concat(baseUrl, "/api/v1/look-up-lists/Occupation");

            using (HttpClient httpClient = new ())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(claimTypesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return GetDropdownList(JsonConvert.DeserializeObject<List<OccupationCodeDto>>(responseData));
                }
                else
                {
                    throw new Exception("Unable to get content");
                }
            }
        }

        private static IEnumerable<SelectListItem> GetDropdownList(IEnumerable<OccupationCodeDto> occupationCodeDtos)
        {
            return occupationCodeDtos.Select(eventType => new SelectListItem
            {
                Value = eventType.Code,
                Text = eventType.CodeDescription
            }).ToList();
        }
    }
}