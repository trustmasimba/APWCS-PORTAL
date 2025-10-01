using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Accidents.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Accidents.Services.SubmitAccidentDetails
{
    public class SubmitAPWCSAccidentDetailsService : ISubmitAPWCSAccidentDetailsService
    {
        private readonly ILogger<SubmitAPWCSAccidentDetailsService> _logger;
        private readonly ApplicationSettings _applicationSettings;

        public SubmitAPWCSAccidentDetailsService(
            ILogger<SubmitAPWCSAccidentDetailsService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public SubmitAccidentResponseDto SubmitAPWCSAccidentDetails(AccidentRequestDto accidentRequestDto)
        {
            _logger.LogInformation("Now in SubmitAPWCSAccidentDetails() in the SubmitAPWCSAccidentDetailsService");

            string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/accidents/save-accident";

            using HttpClient httpClient = new HttpClient();

            // Since this is public, we don't set bearer token
            // httpClient.SetBearerToken(accessToken);

            try
            {
                string jsonPayload = JsonConvert.SerializeObject(accidentRequestDto);
                StringContent content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                HttpResponseMessage httpResponseMessage = httpClient.PostAsync(requestUri, content).Result;

                if (!httpResponseMessage.IsSuccessStatusCode)
                {
                    _logger.LogError("API returned error status code: {StatusCode}", httpResponseMessage.StatusCode);
                    return new SubmitAccidentResponseDto
                    {
                        InsertAccidentHeaderResponse = null,
                        StatusCode = (int)httpResponseMessage.StatusCode,
                        ResponseMessage = "Error occurred whilst connecting to the API to save the accident details."
                    };
                }

                string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;
                var response = JsonConvert.DeserializeObject<SubmitAccidentResponseDto>(responseData);

                _logger.LogInformation("Accident details submitted successfully");
                return response;

            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Exception occurred while submitting accident details: {Message}", exception.Message);
                return new SubmitAccidentResponseDto
                {
                    InsertAccidentHeaderResponse = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "Error occurred while submitting accident details."
                };
            }
        }
    }
}