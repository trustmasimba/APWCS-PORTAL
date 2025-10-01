using System;
using System.Collections.Generic;
using System.Net.Http;
using IdentityModel.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.SelectLists.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.Titles.FindAllTitles
{
    public class FindAllTitlesService : IFindAllTitlesService
    {
        private readonly ILogger<FindAllTitlesService> _logger;
        private readonly IOptions<UrlSettings> _urlSettings;

        public FindAllTitlesService(IOptions<UrlSettings> urlSettings, ILogger<FindAllTitlesService> logger)
        {
            _logger = logger;
            _urlSettings = urlSettings;
        }

        public List<Title> FindAllTitles()
        {
            const string titlesUri = "/api/v1/look-up-lists/titles";
            string titlesEndpoint = string.Concat(_urlSettings.Value.ApiUrl, titlesUri);

            using (HttpClient httpClient = new())
            {
                httpClient.SetBearerToken(null);

                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(titlesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return JsonConvert.DeserializeObject<List<Title>>(responseData);
                }

                throw new Exception("Unable to get content");
            }
        }
    }
}