using System;
using System.Net.Http;
using IdentityModel.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Claims.Enums;
using Portal.Models;
using Portal.Services.Documents.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.Documents
{
    public class GetClaimDocumentNamesByClaimReasonCodeService(
        IHttpContextAccessor httpContextAccessor,
        IOptions<ApplicationSettings> applicationSettingsOptions,
        ILogger<GetClaimDocumentNamesByClaimReasonCodeService> logger) : IGetClaimDocumentNamesByClaimReasonCodeService
    {
        private readonly ApplicationSettings _applicationSettingsOptions = applicationSettingsOptions.Value;

        public DocumentNameResponseDto GetClaimDocumentNamesByClaimReasonCode()
        {
            
            string claimReasonCode = 
                httpContextAccessor.HttpContext!.Session.GetString(ClaimSessionVariables.ClaimReasonCode);
            logger.LogInformation("In GetClaimDocumentNamesByClaimReasonCode service method");
            
            try
            {
                const string documentNamesUrl = "/api/v1/document-names/";
                string documentNamesEndpoint =
                    string.Concat(_applicationSettingsOptions.MemberApiUrl, documentNamesUrl, claimReasonCode);

                using HttpClient httpClient = new();
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(documentNamesEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    DocumentNameResponseDto documentNameResponseDto =
                        JsonConvert.DeserializeObject<DocumentNameResponseDto>(responseData);

                    return documentNameResponseDto;
                }

                return new DocumentNameResponseDto
                {
                    DocumentNames = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "Failed to get claim document names."
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return new DocumentNameResponseDto
                {
                    DocumentNames = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "Failed to get claim document names."
                };
            }
        }
    }
}