using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Accidents.Dtos;
using Portal.Accidents.Services.FindClaimTypes;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Accidents.Services.FindUnsafeFactorCodes
{
    public class FindUnsafeFactorCodesService : IFindUnsafeFactorCodesService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<FindClaimTypesService> _logger;
        private readonly ApplicationSettings _applicationSettings;
        
        public FindUnsafeFactorCodesService(
            IConfiguration configuration,
            ILogger<FindClaimTypesService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _configuration = configuration;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public IEnumerable<SelectListItem> FindUnsafeFactorCodes(string accessToken)
        {
            //string baseUrl = "http://10.10.15.150:8013"; // _urlSettings.Value.ApiUrl;
            string requestUri = string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/look-up-lists/UnsafeFactor");

            using (HttpClient httpClient = new ())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(requestUri).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return GetDropdownList(JsonConvert.DeserializeObject<List<UnsafeFactorCodeDto>>(responseData));
                }
                else
                {
                    throw new Exception("Unable to get content");
                }
            }
        }

        private static IEnumerable<SelectListItem> GetDropdownList(IEnumerable<UnsafeFactorCodeDto> unsafeFactorCodeDtos)
        {
            return unsafeFactorCodeDtos.Select(eventType => new SelectListItem
            {
                Value = eventType.Code,
                Text = eventType.CodeDescription
            }).ToList();
        }
    }
}