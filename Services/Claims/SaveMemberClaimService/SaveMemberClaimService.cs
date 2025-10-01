using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Services.Claims.CheckDuplicateClaimService;
using Portal.Services.Claims.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.Claims.SaveMemberClaimService
{
    public class SaveMemberClaimService : ISaveMemberClaimService
    {
        private readonly ILogger<SaveMemberClaimService> _logger;
        private readonly ApplicationSettings _applicationSettings;
        private readonly ICheckDuplicateClaimService _checkDuplicateClaimService;

        public SaveMemberClaimService(
            ILogger<SaveMemberClaimService> logger,
            ICheckDuplicateClaimService checkDuplicateClaimService, 
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
            _checkDuplicateClaimService = checkDuplicateClaimService;
        }

        public async Task<SaveClaimResponseDto> SaveMemberClaim(SaveClaimRequestDto saveClaimRequestDto)
        {
            const string saveBankDetails = "/api/v1/claims/save-member-claim";
            string saveBankDetailsEndpoint = string.Concat(_applicationSettings.MemberApiUrl, saveBankDetails);

            CheckDuplicateResponseDto checkDuplicateResponseDto = await _checkDuplicateClaimService.IsDuplicateClaim(
                new CheckDuplicateRequestDto
                {
                    BeneficiaryBpNumber = saveClaimRequestDto.ClaimantBpNumber,
                    ClaimType = saveClaimRequestDto.ClaimType,
                    ContributorBp = saveClaimRequestDto.ContributorBpNumber
                });

            if (checkDuplicateResponseDto.StatusCode.Equals(StatusCodes.Status200OK))
            {
                using HttpClient httpClient = new();
                string serializedObject = JsonConvert.SerializeObject(saveClaimRequestDto);

                byte[] serializedBankDetailRequestDtoBytes =
                    Encoding.UTF8.GetBytes(serializedObject);

                ByteArrayContent byteArrayContent = new(serializedBankDetailRequestDtoBytes);

                byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                HttpResponseMessage httpResponseMessage =
                    httpClient.PostAsync(saveBankDetailsEndpoint, byteArrayContent).Result;

                try
                {
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;
                        return JsonConvert.DeserializeObject<SaveClaimResponseDto>(responseData);
                    }

                    return new SaveClaimResponseDto
                    {
                        InsertClaimHeaderResponse = null,
                        InsertNonMemberClaimHeaderResponseDto = null,
                        StatusCode = StatusCodes.Status500InternalServerError,
                        ResponseMessage = "Backend service returned an error whilst trying to save a claim."
                    };
                }
                catch (Exception exception)
                {
                    _logger.LogError(exception.Message);
                    return new SaveClaimResponseDto
                    {
                        InsertClaimHeaderResponse = null,
                        InsertNonMemberClaimHeaderResponseDto = null,
                        StatusCode = StatusCodes.Status500InternalServerError,
                        ResponseMessage = "An error occurred whilst trying to save a claim."
                    };
                }
            }

            return new SaveClaimResponseDto
            {
                InsertClaimHeaderResponse = null,
                StatusCode = StatusCodes.Status409Conflict,
                InsertNonMemberClaimHeaderResponseDto = null,
                ResponseMessage = checkDuplicateResponseDto.ResponseMessage
            };
        }
    }
}