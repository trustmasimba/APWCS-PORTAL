using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using IdentityModel.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Claims.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.Claims.SaveClaimService
{
    public class SaveClaimService : ISaveClaimService
    {
        private readonly ILogger<SaveClaimService> _logger;
        private readonly ApplicationSettings _applicationSettings;

        public SaveClaimService(IOptions<ApplicationSettings> applicationSettingsOptions,
            ILogger<SaveClaimService> logger)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public SaveClaimResponseDto SaveClaim(string accessToken, List<SaveClaimRequestDto> saveClaimRequestDtos)
        {
            const string saveClaimUri = "/api/v1/claims/save-claim";
            string saveClaimEndpoint = string.Concat(_applicationSettings.MemberApiUrl, saveClaimUri);

            using (HttpClient httpClient = new())
            {
                httpClient.SetBearerToken(accessToken);

                string serializedObject = JsonConvert.SerializeObject(saveClaimRequestDtos.First());

                byte[] serializedClaimRequestDtoBytes = Encoding.UTF8.GetBytes(serializedObject);

                ByteArrayContent byteArrayContent = new (serializedClaimRequestDtoBytes);

                byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                HttpResponseMessage httpResponseMessage = httpClient.PostAsync(saveClaimEndpoint, byteArrayContent).Result;

                try
                {
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                        return JsonConvert.DeserializeObject<SaveClaimResponseDto>(responseData);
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