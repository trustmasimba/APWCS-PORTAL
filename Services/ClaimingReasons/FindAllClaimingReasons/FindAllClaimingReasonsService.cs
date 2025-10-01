using System;
using System.Collections.Generic;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.ClaimingReasons.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;

namespace Portal.Services.ClaimingReasons.FindAllClaimingReasons
{
    public class FindAllClaimingReasonsService(
        IConfiguration configuration,
        IOptions<UrlSettings> urlSettings,
        ILogger<FindPrincipalMemberService> logger) : IFindAllClaimingReasonsService
    {
        private readonly IConfiguration _configuration = configuration;

        public List<ClaimingReason> FindAllClaimingReasons()
        {
            logger.LogInformation("In FindAllClaimingReasons service method to get all claiming reasons.");
            string eventTypesEndpoint = urlSettings.Value.ApiUrl + "/api/v1/look-up-lists/reasons-for-claiming";

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(eventTypesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return JsonConvert.DeserializeObject<List<ClaimingReason>>(responseData);
                }

                throw new Exception("Unable to get content");
            }
        }
    }
}