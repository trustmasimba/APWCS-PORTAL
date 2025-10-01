using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Portal.Staff.StaffAuthentication.Dtos;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.StaffAuthentication.Controllers
{
    public class StaffAuthenticationController : Controller
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public StaffAuthenticationController(
            IHttpContextAccessor httpContextAccessor,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _httpContextAccessor = httpContextAccessor;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public IActionResult Login()
        {
            return View();
        }


        public IActionResult SignOut()
        {
            HttpContext.Session.Remove("staff_access_token");
            return View("Login");
        }
        [HttpPost]
        [ActionName("Login")]
        public async Task<IActionResult> LoginAsync(string Username, string Password)
        {
            // string ApiUrl =_configuration["AuthUrl"];

            StaffLoginRequestDto req = new()
            {
                Username = Username,
                Password = Password,
            };

            using HttpClient client = new();
            string myContent = Newtonsoft.Json.JsonConvert.SerializeObject(req);
            var byteContent = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(myContent));
            byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            HttpResponseMessage response = await client.PostAsync(_applicationSettings.AuthorizationServerUrlStaff + "/api/auth/login", byteContent);
            string responseStr = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var baseResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<LoginResponse>(responseStr);

                if (baseResponse.Success && baseResponse.StatusCode == 200)
                {
                    if (baseResponse.Message == "EmailSent")
                    {
                        return Json(new
                        {
                            success = true,
                            redirectUrl = Url.Action("AwaitingPhoneNumber", "StaffAuthentication"),
                            infoMessage = baseResponse.ResponseBody
                        });
                    }

                    HttpContext.Session.SetString("temp_username", Username);

                    return Json(new
                    {
                        success = true,
                        redirectUrl = Url.Action("VerifyOtp", "StaffAuthentication")
                    });
                }
                else
                {
                    // This will catch "success=false" or wrong status code
                    return Json(new { success = false, errorMessage = baseResponse.ResponseBody ?? "Invalid credentials or response" });
                }

            }
            else
            {
                var errorResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiErrorResponseDto>(responseStr);
                string errorMessage = errorResponse?.Message ?? "Login failed due to an API error.";

                return Json(new { success = false, errorMessage });
            }
        }
        public IActionResult AwaitingPhoneNumber(string message = null)
        {
            ViewBag.Message = message ?? "An activation link has been sent to your email. Please check your inbox and follow the instructions.";
            return View();
        }

        [HttpPost]
        [ActionName("VerifyOtp")]
        public async Task<IActionResult> VerifyOtp(string otp)
        {
            string username = HttpContext.Session.GetString("temp_username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login");

            var staffVerificationDto = new StaffVerificationRequestDto
            {
                Username = username,
                Otp = otp
            };

            using var client = new HttpClient();
            var content = new StringContent(
                JsonConvert.SerializeObject(staffVerificationDto),
                System.Text.Encoding.UTF8,
                "application/json");

            string apiUrl = _applicationSettings.AuthorizationServerUrlStaff + "/api/auth/verification";
            var response = await client.PostAsync(apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                string responseBody = await response.Content.ReadAsStringAsync();


                var jsonResponse = JsonConvert.DeserializeObject<dynamic>(responseBody);


                string token = jsonResponse.responseBody;

                if (string.IsNullOrEmpty(token))
                    return StatusCode(400, "Token was not provided by the API.");

                JwtSecurityToken jwtToken;
                try
                {
                    jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);
                }
                catch (Exception ex)
                {
                    return StatusCode(400, $"Invalid JWT format: {ex.Message}");
                }


                var expClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp);
                if (expClaim == null)
                    return StatusCode(400, "Token expiration claim ('exp') not found.");


                long expSeconds = long.Parse(expClaim.Value);
                DateTime expirationDate = DateTimeOffset.FromUnixTimeSeconds(expSeconds).LocalDateTime;


                HttpContext.Session.SetString("staff_access_token", token);
                HttpContext.Session.SetString("staff_expires_in", expirationDate.ToString());


                var privilegesClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "privileges")?.Value;
                var privilegeList = privilegesClaim?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList() ?? new List<string>();

                string serializedPrivileges = Newtonsoft.Json.JsonConvert.SerializeObject(privilegeList);
                HttpContext.Session.SetString("user_privileges", serializedPrivileges);


                HttpContext.Session.Remove("temp_username");
                HttpContext.Session.SetString("is_2fa_verified", "true");

                return Ok();
            }


            return StatusCode(400, "Invalid or expired OTP. Please try again.");
        }

        [HttpGet]
        public IActionResult VerifyOtp()
        {
            var username = HttpContext.Session.GetString("temp_username");
            if (string.IsNullOrEmpty(username))
            {
                // Session may have expired; redirect back to login.
                return RedirectToAction("Login");
            }
            return View();

        }

        private string EnryptString(string strEncrypted)
        {
            byte[] b = System.Text.ASCIIEncoding.ASCII.GetBytes(strEncrypted);
            string encrypted = Convert.ToBase64String(b);
            return encrypted;
        }






    }
}
