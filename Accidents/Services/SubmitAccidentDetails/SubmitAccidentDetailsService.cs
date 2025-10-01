using System;
using System.Net.Http;
using System.Net.Http.Headers;
using IdentityModel.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Accidents.Dtos;
using Portal.Services.Benefits.FindBenefitsService;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Accidents.Services.SubmitAccidentDetails;

public class SubmitAccidentDetailsService(
    ILogger<FindBenefitTypesService> logger,
    IOptions<ApplicationSettings> applicationSettingsOptions) : ISubmitAccidentDetailsService
{
    private readonly ApplicationSettings _applicationSettings = applicationSettingsOptions.Value;

    public SubmitAccidentResponseDto SubmitAccidentDetails(string accessToken, AccidentRequestDto accidentRequestDto)
    {
        logger.LogInformation("Now in SubmitAccidentDetails() in the SubmitAccidentDetailsService");
        string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/accidents/save-accident";

        using HttpClient httpClient = new ();
            
        httpClient.SetBearerToken(accessToken);
                
        byte[] serializedBankDetailRequestDtoBytes =
            System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(accidentRequestDto));
        ByteArrayContent byteArrayContent = new(serializedBankDetailRequestDtoBytes);

        byteArrayContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");

        HttpResponseMessage httpResponseMessage = httpClient.PostAsync(requestUri, byteArrayContent).Result;

        try
        {
            if (!httpResponseMessage.IsSuccessStatusCode)
                return new SubmitAccidentResponseDto
                {
                    InsertAccidentHeaderResponse = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "Error occured whilst connecting to the API to save the accident details."
                };
                
            string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<SubmitAccidentResponseDto>(responseData);

        }
        catch (Exception exception)
        {
            
            logger.LogError("Exception error message: {Message}.", exception.Message);
            return new SubmitAccidentResponseDto
            {
                InsertAccidentHeaderResponse = null,
                StatusCode = StatusCodes.Status500InternalServerError,
                ResponseMessage = "Error occured while submitting accident details."
            };
        }
    }
}