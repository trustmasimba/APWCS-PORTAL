using System;
using System.Collections.Generic;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.MaritalStatus.FindAllMaritalStatuses
{
    public class FindAllMaritalStatusesService : IFindAllMaritalStatusesService
    {      
        private readonly ApplicationSettings _applicationSettings;
        private readonly ILogger<FindAllMaritalStatusesService> _logger;

        public FindAllMaritalStatusesService(
            ILogger<FindAllMaritalStatusesService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public List<Documents.PrepareViewDocumentsService.Models.MaritalStatus> FindAllMaritalStatuses()
        {
            string maritalStatusesEndpoint =
                string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/look-up-lists/marital-statuses");

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(maritalStatusesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return JsonConvert.DeserializeObject<List<Documents.PrepareViewDocumentsService.Models.MaritalStatus>>(responseData);
                }

                throw new Exception("Unable to get content");
            }
        }
    }
}