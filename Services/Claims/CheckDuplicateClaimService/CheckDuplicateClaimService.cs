using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using IdentityModel.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Services.Claims.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.Claims.CheckDuplicateClaimService
{
    public class CheckDuplicateClaimService(
        ILogger<CheckDuplicateClaimService> logger,
        IOptions<ApplicationSettings> applicationSettingsOptions) : ICheckDuplicateClaimService
    {
        private readonly ApplicationSettings _applicationSettings = applicationSettingsOptions.Value;

        public async Task<CheckDuplicateResponseDto> IsDuplicateClaim(CheckDuplicateRequestDto checkDuplicateRequestDto)
        {
            const string checkDuplicate = "/api/v1/claims/duplicate-check";
            string checkDuplicateEndpoint = string.Concat(_applicationSettings.MemberApiUrl, checkDuplicate);

            using HttpClient httpClient = new();
            
            string serializedBankDetailRequestDto = JsonConvert.SerializeObject(checkDuplicateRequestDto);
            byte[] serializedBankDetailRequestDtoBytes = Encoding.UTF8.GetBytes(serializedBankDetailRequestDto);
            ByteArrayContent byteArrayContent = new(serializedBankDetailRequestDtoBytes);

            byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            HttpResponseMessage httpResponseMessage =
                await httpClient.PostAsync(checkDuplicateEndpoint, byteArrayContent);

            try
            {
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = await httpResponseMessage.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<CheckDuplicateResponseDto>(responseData);
                }

                return new CheckDuplicateResponseDto
                {
                    ResponseMessage = "Failed to check duplicate claim.",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return new CheckDuplicateResponseDto
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "Error occurred whilst checking for claim duplicates."
                };
            }
        }
    }
}