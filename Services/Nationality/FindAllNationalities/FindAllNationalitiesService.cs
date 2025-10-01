using System;
using System.Collections.Generic;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.Nationality.FindAllNationalities
{
    public class FindAllNationalitiesService : IFindAllNationalitiesService
    {      
        private readonly ApplicationSettings _applicationSettings;
        private readonly ILogger<FindAllNationalitiesService> _logger;

        public FindAllNationalitiesService(
            ILogger<FindAllNationalitiesService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public List<Documents.PrepareViewDocumentsService.Models.Nationality> FindAllNationalities()
        {
            string nationalitiesEndpoint = string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/look-up-lists/nationalities");

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(nationalitiesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return JsonConvert.DeserializeObject<List<Documents.PrepareViewDocumentsService.Models.Nationality>>(responseData);
                }

                throw new Exception("Unable to get content");
            }
        }
    }
}