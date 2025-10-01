using System;
using System.Collections.Generic;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.Citizenship.FindAllCitizenship
{
    public class FindAllCitizenshipService : IFindAllCitizenshipService
    {   
        private readonly IOptions<UrlSettings> _urlSettings;
        private readonly ILogger<FindAllCitizenshipService> _logger;
        private readonly ApplicationSettings _applicationSettingsOptions;

        public FindAllCitizenshipService(
            IOptions<UrlSettings> urlSettings,
            ILogger<FindAllCitizenshipService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _urlSettings = urlSettings;
            _applicationSettingsOptions = applicationSettingsOptions.Value;
        }

        public List<SelectLists.Models.Citizenship> FindAllCitizenship()
        {
            string citizenshipEndpoint =
                string.Concat(_applicationSettingsOptions.MemberApiUrl, "/api/v1/look-up-lists/citizenship");

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(citizenshipEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return JsonConvert.DeserializeObject<List<SelectLists.Models.Citizenship>>(responseData);
                }

                throw new Exception("Unable to get content");
            }
        }
    }
}