using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using IdentityModel.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Benefits.Dtos;
using Portal.Services.Documents.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.PreparedClaim.Dtos;

namespace Portal.Services.Documents.FindClaimDocumentNamesService
{
    public class FindClaimDocumentNamesService : IFindClaimDocumentNamesService
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly ILogger<FindClaimDocumentNamesService> _logger;

        public FindClaimDocumentNamesService(
            ILogger<FindClaimDocumentNamesService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public List<DocumentNameDto> FindClaimDocumentsNames(string accessToken, string preparedClaim)
        {
            List<DocumentNameDto> claimDocumentNameDtos = new();

            List<BenefitDto> benefitDtos = JsonConvert.DeserializeObject<PreparedClaimDto>(preparedClaim).BenefitDtos;

            foreach (string benefitCode in benefitDtos.Select(benefitDto => benefitDto.BenefitCode))
            {
                const string essentialDocument = "/api/v1/document-names/";
                string principalMemberEndpoint =
                    string.Concat(_applicationSettings.MemberApiUrl, essentialDocument, benefitCode);

                using (HttpClient httpClient = new())
                {
                    httpClient.SetBearerToken(accessToken);

                    HttpResponseMessage httpResponseMessage = httpClient.GetAsync(principalMemberEndpoint).Result;

                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                        DocumentNameResponseDto documentNameResponseDto =
                            JsonConvert.DeserializeObject<DocumentNameResponseDto>(responseData);

                        claimDocumentNameDtos.AddRange(documentNameResponseDto.DocumentNames);
                    }
                    else
                    {
                        throw new Exception("Unable to get content");
                    }
                }
            }

            return claimDocumentNameDtos;
        }
    }
}