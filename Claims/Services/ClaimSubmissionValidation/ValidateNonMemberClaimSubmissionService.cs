using System;
using System.Net.Http;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Claims.Dtos;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Services.ClaimSubmissionValidation
{
    public class ValidateNonMemberClaimSubmissionService(
        ILogger<ValidateNonMemberClaimSubmissionService> logger,
        IOptions<ApplicationSettings> applicationSettingsOptions) : IValidateNonMemberClaimSubmissionService
    {
        private readonly ApplicationSettings _applicationSettingsOptions = applicationSettingsOptions.Value;

        public async Task<ApiResponseDto<bool>> ValidateNonMemberClaimSubmission(
            ValidateNonMemberClaimRequestDto validateNonMemberClaimRequestDto)
        {
            const string checkDuplicates = "/api/v1/claims/non-member-claim-duplicate-check";
            string checkNonMemberClaimDuplicates = 
                string.Concat(_applicationSettingsOptions.MemberApiUrl, checkDuplicates);

            using HttpClient httpClient = new();
            
            string serializedObject = JsonConvert.SerializeObject(validateNonMemberClaimRequestDto);

            byte[] serializedClaimRequestDtoBytes = Encoding.UTF8.GetBytes(serializedObject);

            ByteArrayContent byteArrayContent = new (serializedClaimRequestDtoBytes);

            byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(checkNonMemberClaimDuplicates, byteArrayContent);

            try
            {
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    ValidateNonMemberClaimResponseDto validateNonMemberClaimResponseDto = 
                        JsonConvert.DeserializeObject<ValidateNonMemberClaimResponseDto>(responseData);

                    bool hasNoDuplicate = StatusCodes.Status200OK.Equals(validateNonMemberClaimResponseDto.StatusCode);

                    return new ApiResponseDto<bool>
                    {
                        Data = hasNoDuplicate,
                        Success = hasNoDuplicate,
                        StatusCode = hasNoDuplicate 
                            ? StatusCodes.Status200OK 
                            : StatusCodes.Status500InternalServerError,
                        ResponseMessage = validateNonMemberClaimResponseDto.Message
                    };
                }

                return new ApiResponseDto<bool>
                {
                    Success = false,
                    Data = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "Error occurred whilst trying validate a claim submission."
                };
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                return new ApiResponseDto<bool>
                {
                    Success = false,
                    Data = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "Error occurred whilst trying validate a claim submission."
                };
            }
        }
    }
}