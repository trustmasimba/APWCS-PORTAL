using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Portal.Models;
using System.Net.Http.Headers;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class SecurityController : Controller
    {
        private IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationSettings _applicationSettings;

        public SecurityController(
            IHttpContextAccessor httpContextAccessor, 
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _httpContextAccessor = httpContextAccessor;
            _applicationSettings = applicationSettingsOptions.Value;
        }
        
        public async Task<IActionResult> IndexAsync()
        {
            string token = HttpContext.Session.GetString("access_token");
            if (token == null) 
                return RedirectToAction("Index", "Dashboard");
            JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
            JwtSecurityToken jwtSecurityToken = jwtSecurityTokenHandler.ReadToken(token) as JwtSecurityToken;
            string ssnNumber = jwtSecurityToken?.Claims.First(claim => claim.Type == "ssnNumber").Value;
                
            SearchEmployeeRequestDto searchEmployeeRequestDto = new SearchEmployeeRequestDto
            {
                SsnNumber = ssnNumber,
                BpNumber = string.Empty,
                IdNumber = string.Empty,
                ForeignIdNumber = string.Empty
            };
                
            SearchEmployeeResponseDto searchEmployeeResponseDto;

            using (HttpClient http = new HttpClient())
            {
                string myContent = JsonConvert.SerializeObject(searchEmployeeRequestDto);
                byte[] buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                ByteArrayContent byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");

                string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/employees";

                HttpResponseMessage response = await http.PostAsync(requestUri, byteContent);
                string responseStr = await response.Content.ReadAsStringAsync();
                searchEmployeeResponseDto = JsonConvert.DeserializeObject<SearchEmployeeResponseDto>(responseStr);
            }

            if (searchEmployeeResponseDto is null)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View("Index", searchEmployeeResponseDto);

        }
    }
}
