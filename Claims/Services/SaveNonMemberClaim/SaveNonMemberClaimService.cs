using System;
using System.Net.Http;
using System.Text;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Claims.Dtos;
using Portal.Claims.Enums;
using Portal.Claims.Services.SaveClaimantDeclaredEmployments;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.SendSms;

namespace Portal.Claims.Services.SaveNonMemberClaim
{
    public class SaveNonMemberClaimService(
        ISendSmsService sendSmsService,
        IHttpContextAccessor httpContextAccessor,
        ILogger<SaveNonMemberClaimService> logger,
        IOptions<ApplicationSettings> applicationSettingsOptions,
        ISaveClaimantDeclaredEmploymentsService saveClaimantDeclaredEmploymentsService) : ISaveNonMemberClaimService
    {
        private readonly ApplicationSettings _applicationSettings = applicationSettingsOptions.Value;

        public async Task<InsertNonMemberClaimHeaderResponseDto> SaveNonMemberClaim(
            NonMemberClaimHeaderRequestDto nonMemberClaimHeaderRequestDto)
        {
            const string saveClaimUri = "/api/v1/claims/save-non-member-claim";
            string saveClaimEndpoint = string.Concat(_applicationSettings.MemberApiUrl, saveClaimUri);

            using HttpClient httpClient = new();

            string serializedObject = JsonConvert.SerializeObject(nonMemberClaimHeaderRequestDto);
            byte[] serializedClaimRequestDtoBytes = Encoding.UTF8.GetBytes(serializedObject);
            ByteArrayContent claimArrayContent = new(serializedClaimRequestDtoBytes);

            claimArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                
            HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(saveClaimEndpoint, claimArrayContent);
                
            try
            {
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    InsertNonMemberClaimHeaderResponseDto insertNonMemberClaimHeaderResponseDto =
                        JsonConvert.DeserializeObject<InsertNonMemberClaimHeaderResponseDto>(responseData);

                    if (insertNonMemberClaimHeaderResponseDto.StatusCode == StatusCodes.Status200OK)
                    {
                        await saveClaimantDeclaredEmploymentsService
                            .SaveClaimantDeclaredEmployments(nonMemberClaimHeaderRequestDto);
                    }

                    return insertNonMemberClaimHeaderResponseDto;
                }

                return new InsertNonMemberClaimHeaderResponseDto
                {
                    InsertNonMemberClaimHeaderResponse = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "Error occurred whilst saving the Claim."
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return new InsertNonMemberClaimHeaderResponseDto
                {
                    InsertNonMemberClaimHeaderResponse = null,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "Error occurred whilst saving the Claim."
                };
            }
        }
    }
}