using System;
using System.Collections.Generic;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.Relationships.Dtos;

namespace Portal.Services.PayeeRelationshipTypes.FindAllPayeeRelationshipTypes
{
    class FindAllPayeeRelationshipTypesService : IFindAllPayeeRelationshipTypesService
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly ILogger<FindAllPayeeRelationshipTypesService> _logger;

        public FindAllPayeeRelationshipTypesService(
            IConfiguration configuration,
            IOptions<ApplicationSettings> applicationSettingsOptions,
            ILogger<FindAllPayeeRelationshipTypesService> logger)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public List<RelationshipTypeDto> FindAllRelationshipTypes()
        {
            const string relationshipType = "/api/v1/look-up-lists/payee-relationship-types";
            string relationshipTypeEndpoint = string.Concat(_applicationSettings.MemberApiUrl, relationshipType);
            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(relationshipTypeEndpoint).Result;

                try
                {
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                        return JsonConvert.DeserializeObject<List<RelationshipTypeDto>>(responseData);
                    }
                    throw new Exception("Unable to get content");
                }
                catch (Exception exception)
                {
                    Console.WriteLine(exception);
                    throw;
                }
            }
        }
    }
}