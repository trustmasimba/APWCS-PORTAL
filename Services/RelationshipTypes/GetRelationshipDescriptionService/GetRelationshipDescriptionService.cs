using System;
using System.Collections.Generic;
using System.Net.Http;
using IdentityModel.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.Relationships.Dtos;
using Portal.Services.Relationships.GetRelationshipDescriptionService;

namespace Portal.Services.RelationshipTypes.GetRelationshipDescriptionService
{
    public class GetRelationshipDescriptionService : IGetRelationshipDescriptionService
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly ILogger<GetRelationshipDescriptionService> _logger;

        public GetRelationshipDescriptionService(
            ILogger<GetRelationshipDescriptionService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public string GetRelationshipDescription(string accessToken, string relationshipCode)
        {
            const string relationshipType = "/api/v1/look-up-lists/relationship-types";
            string relationshipTypeEndpoint = string.Concat(_applicationSettings.MemberApiUrl, relationshipType);

            using (HttpClient httpClient = new())
            {
                httpClient.SetBearerToken(accessToken);

                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(relationshipTypeEndpoint).Result;

                try
                {
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                        List<RelationshipTypeDto> relationshipTypeDtos =
                            JsonConvert.DeserializeObject<List<RelationshipTypeDto>>(responseData);

                        return RelationshipDescription(relationshipCode, relationshipTypeDtos);
                    }

                    throw new Exception("Unable to get content");
                }
                catch (Exception exception)
                {
                    Console.WriteLine(exception);
                    throw;
                }
            }

            static string RelationshipDescription(string relationshipCode,
                List<RelationshipTypeDto> relationshipTypeDtos)
            {
                return relationshipTypeDtos.Find(relationshipType => relationshipType.Code.Equals(relationshipCode))
                    ?.CodeDescription;
            }
        }
    }
}