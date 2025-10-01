using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using IdentityModel.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Accidents.Dtos;
using Portal.Areas.Identity.Data;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Accidents.Services.GetLateSubmissionAmount
{
    public class GetLateSubmissionAmountService : IGetLateSubmissionAmountService
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationSettings _applicationSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<IGetLateSubmissionAmountService> _logger;

        public GetLateSubmissionAmountService(
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor,
            ILogger<IGetLateSubmissionAmountService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public AccidentRequestDto GetLateSubmissionAmount(string accessToken, AccidentRequestDto accidentRequestDto)
        {
            accidentRequestDto.ClassOfCase = "2";
            accidentRequestDto.ThirdPartStatus = "300";
            accidentRequestDto.InsuranceStatus = "300";
            accidentRequestDto.AccidentStatusCodes = "REG";
            accidentRequestDto.DeclarationDate = DateTime.Now;
            accidentRequestDto.ReportingDateOfAccident = DateTime.Now;

            if (accessToken != null)
            {
                JwtSecurityTokenHandler jwtSecurityTokenHandler = new();
                JwtSecurityToken jwtSecurityToken = jwtSecurityTokenHandler.ReadJwtToken(accessToken);

                string username = jwtSecurityToken.Claims
                    .First(claim => claim.Type == "username").Value;

                accidentRequestDto.UserName = username;
            }
            else
            {
                string? identityName = _httpContextAccessor.HttpContext?.User.Identity?.Name;
                accidentRequestDto.UserName = identityName;
            }
            
            string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/accidents/get-late-submission-penalty";

            if (accidentRequestDto.NumberOfDaysOfLateSubmission < 16)
            {
                accidentRequestDto.LateSubmissionAmount = decimal.Zero;
                return accidentRequestDto;
            }

            using (HttpClient httpClient = new())
            {
                httpClient.SetBearerToken(accessToken);

                string serializedBankDetailRequestDto = JsonConvert.SerializeObject(new LateSubmissionRequestDto
                {
                    ReportingDate = DateTime.Now,
                    DateOfAccident = accidentRequestDto.DateOfAccident
                });

                byte[] serializedLateSubmissionRequestDtoBytes = Encoding.UTF8.GetBytes(serializedBankDetailRequestDto);

                ByteArrayContent byteArrayContent = new(serializedLateSubmissionRequestDtoBytes);

                byteArrayContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");

                HttpResponseMessage httpResponseMessage =
                    httpClient.PostAsync(requestUri, byteArrayContent).Result;

                try
                {
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                        LateSubmissionAmountResponseDto lateSubmissionAmountResponseDto =
                            JsonConvert.DeserializeObject<LateSubmissionAmountResponseDto>(responseData);

                        accidentRequestDto.LateSubmissionAmount =
                            lateSubmissionAmountResponseDto.LateSubmissionPenaltyAmount;

                        return accidentRequestDto;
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