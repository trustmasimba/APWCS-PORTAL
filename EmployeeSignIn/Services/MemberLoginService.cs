using Microsoft.AspNetCore.Http;
using Portal.EmployeeSignIn.Dto;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Services.Documents.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.EmployeeSignIn.Services
{
    public class MemberLoginService(
        ILogger<MemberLoginService> logger,
        IHttpContextAccessor httpContextAccessor,
        IOptions<ApplicationSettings> applicationSettingsOptions,
        IOptions<AuthorizationServerSettings> authorizationServerSettingsOptions) : IMemberLoginService
    {
        private readonly ApplicationSettings _applicationSettings = applicationSettingsOptions.Value;
        private readonly AuthorizationServerSettings _authorizationServerSettingsOptions = authorizationServerSettingsOptions.Value;

        public async Task<MemberLoginResponseDto> LoginAsync(string username, string password)
        {
            ApiResponseDto<LoginSuccess> apiResponseDto = new ();
            
            try
            {
                LoginDto loginDto = new ()
                {
                    Username = username,
                    Password = password,
                    GrantType = "password",
                    ClientId = _authorizationServerSettingsOptions.ClientId,
                    ClientSecret = _authorizationServerSettingsOptions.ClientSecret,
                    MachineName = httpContextAccessor.HttpContext!.Connection.RemoteIpAddress!.ToString()
                };
                
                string requestUri = _applicationSettings.AuthorizationServerUrl + "/api/v1/rest-accounts/token";
    
                string loginDtoString = JsonConvert.SerializeObject(loginDto);
                byte[] loginDtoBytes = System.Text.Encoding.UTF8.GetBytes(loginDtoString);
                ByteArrayContent loginDtoArrayContent = new (loginDtoBytes);
                
                loginDtoArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                
                using HttpClient httpClient = new();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage httpResponseMessage = httpClient.PostAsync(requestUri, loginDtoArrayContent).Result;
                
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = await httpResponseMessage.Content.ReadAsStringAsync();
                    apiResponseDto = JsonConvert.DeserializeObject<ApiResponseDto<LoginSuccess>>(responseData);
                    return GetSuccessObject(apiResponseDto);
                }

                return GetNotFoundObject(apiResponseDto);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, exception.Message);
                return GetNotFoundObject(apiResponseDto);
            }
        }
        
        private static MemberLoginResponseDto GetSuccessObject(ApiResponseDto<LoginSuccess> apiResponseDto)
        {
            return new()
            {
                IsSuccess = true,
                SignInSuccess = apiResponseDto.Data
            };
        }

        private static MemberLoginResponseDto GetNotFoundObject(ApiResponseDto<LoginSuccess> apiResponseDto)
        {
            return new()
            {
                IsSuccess = false,
                SignInSuccess = apiResponseDto.Data
            };
        }

    }
}
