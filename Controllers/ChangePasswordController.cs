using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ChangePasswordController : Controller
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ChangePasswordController(
            IHttpContextAccessor httpContextAccessor,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _httpContextAccessor = httpContextAccessor;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        private ApiResponseDto<ResetPasswordResponseDto> _apiResponseDto = new ();
        
        public IActionResult Index()
        {
            return View();
        }
        
        public async Task<IActionResult> ChangePasswordConfirmationAsync(ResetPasswordRequestDto resetPasswordRequestDto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string accessToken = HttpContext.Session.GetString("access_token");
                    
                    if (accessToken is not null)
                    {
                        JwtSecurityTokenHandler jwtSecurityTokenHandler = new ();

                        if (jwtSecurityTokenHandler.ReadToken(accessToken) is not JwtSecurityToken jwtSecurityToken)
                        {
                            throw new Exception("Invalid token");
                        }
                        
                        string userId = jwtSecurityToken.Claims.First(claim => claim.Type == "id").Value;
                        string username = jwtSecurityToken.Claims.First(claim => claim.Type == "username").Value;
                        string ssnNumber = jwtSecurityToken.Claims.First(claim => claim.Type == "ssnNumber").Value;
                        
                        resetPasswordRequestDto.MachineName =
                            _httpContextAccessor.HttpContext!.Connection.RemoteIpAddress!.ToString();
                        
                        using (HttpClient httpClient = new ())
                        {
                            httpClient.DefaultRequestHeaders.Authorization =
                                new AuthenticationHeaderValue("Bearer", accessToken);
                            string resetPasswordRequestDtoString = JsonConvert.SerializeObject(resetPasswordRequestDto);
                            byte[] resetPasswordRequestDtoBytes =
                                System.Text.Encoding.UTF8.GetBytes(resetPasswordRequestDtoString);
                            ByteArrayContent resetPasswordRequestDtoByteArray = new (resetPasswordRequestDtoBytes);
                            resetPasswordRequestDtoByteArray.Headers.ContentType =
                                new MediaTypeWithQualityHeaderValue("application/json");

                            string requestUri =
                                _applicationSettings.AuthorizationServerUrl + "/api/v1/rest-accounts/reset-password";

                            HttpResponseMessage httpResponseMessage =
                                await httpClient.PostAsync(requestUri, resetPasswordRequestDtoByteArray);
                            string responseData = await httpResponseMessage.Content.ReadAsStringAsync();
                            _apiResponseDto = 
                                JsonConvert.DeserializeObject<ApiResponseDto<ResetPasswordResponseDto>>(responseData);
                        }
                        if (_apiResponseDto.StatusCode == 200 || _apiResponseDto.StatusCode == 201)
                        {
                            await ChangeTokeAsync(username, resetPasswordRequestDto.Password);
                            return View("ChangePasswordConfirmation");
                        }

                        if(_apiResponseDto.StatusCode == 200)
                            ModelState.AddModelError(string.Empty, _apiResponseDto.ResponseMessage);
                        return View("Index", resetPasswordRequestDto);

                    }

                    ModelState.AddModelError(string.Empty, "Invalid access token.");
                    return View("Index", resetPasswordRequestDto);
                }

                return View("Index", resetPasswordRequestDto);
            }
            catch (Exception exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                return View("ChangePassword", resetPasswordRequestDto);
            }

        }

        LoginSuccess loginResponse = new LoginSuccess();
        private async Task<bool> ChangeTokeAsync(string username, string password)
        {
            try
            {
                Dictionary<string, string> dictionary = new Dictionary<string, string>
                {
                    { "client_id", "nssaEmployeePortal" },
                    { "client_secret", "N$$@3mp90rt@LSecret" },
                    { "username", string.Concat(username, " ", _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress.ToString()) },
                    { "password", password },
                    { "grant_type", "password" }
                };

                string requestUri = _applicationSettings.AuthorizationServerUrl + "/connect/token";

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage response = client.PostAsync(requestUri, new FormUrlEncodedContent(dictionary)).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        string responseStr = await response.Content.ReadAsStringAsync();
                        loginResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<LoginSuccess>(responseStr);
                        HttpContext.Session.SetString("access_token", loginResponse.access_token);
                        HttpContext.Session.SetString("expires_in", DateTime.Now.AddSeconds((Convert.ToInt32(loginResponse.expires_in))).ToString());
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }

            }
            catch (Exception ex)
            {
                //ex.Message.Trim();
                return false;
            }
                 
        }
    }
}
