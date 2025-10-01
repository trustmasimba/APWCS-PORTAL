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

namespace Portal.Services.RelationshipTypes.FindAllRelationshipTypes
{
    public class FindAllRelationshipTypesService(
        ILogger<FindAllRelationshipTypesService> logger,
        IOptions<ApplicationSettings> applicationSettingsOptions) : IFindAllRelationshipTypesService
    {
        private readonly ApplicationSettings _applicationSettings = applicationSettingsOptions.Value;

        public List<RelationshipTypeDto> FindAllRelationshipTypes()
        {
            logger.LogInformation("Now in FindAllRelationshipTypesService...");
            const string relationshipType = "/api/v1/look-up-lists/relationship-types";

            try
            {
                string relationshipTypeEndpoint = string.Concat(_applicationSettings.MemberApiUrl, relationshipType);

                using HttpClient httpClient = new();
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(relationshipTypeEndpoint).Result;
                
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    logger.LogInformation("Successfully retrieved relationship types from API.");
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    List<RelationshipTypeDto> relationshipTypeDtos = 
                        JsonConvert.DeserializeObject<List<RelationshipTypeDto>>(responseData);
                    logger.LogInformation("Successfully DeserializeObject API response.");
                    return relationshipTypeDtos;
                }
                throw new Exception("Unable to get content");
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                logger.LogError("Error occurred whilst retrieving relationship types from API.");
                throw;
            }
        }
    }
}