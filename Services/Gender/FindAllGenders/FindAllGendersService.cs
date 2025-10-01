using System;
using System.Collections.Generic;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.Gender.FindAllGenders
{
    public class FindAllGendersService : IFindAllGendersService
    {    
        private readonly ILogger<FindAllGendersService> _logger;
        private readonly ApplicationSettings _applicationSettings;

        public FindAllGendersService(
            ILogger<FindAllGendersService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public List<SelectLists.Models.Gender> FindAllGenders()
        {
            string genderEndpoint = string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/look-up-lists/gender");

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(genderEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return JsonConvert.DeserializeObject<List<SelectLists.Models.Gender>>(responseData);
                }

                throw new Exception("Unable to get content");
            }
        }
    }
}