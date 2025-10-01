using System;
using System.Net.Http;
using System.Threading.Tasks;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Portal.EmployeeSignIn.Services.Find;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class MemberClaimsController : Controller
    {

        private IConverter _converter;
        private IHttpContextAccessor _accessor;
        private readonly IConfiguration _configuration;
        private readonly ApplicationSettings _applicationSettings;
        private readonly IGetLoggedOnMemberUserService _getLoggedOnMemberUserService;

        private FindClaimsResponseDto _findClaimsResponseDto = new FindClaimsResponseDto();
     
        public MemberClaimsController(
            IConverter converter, 
            IConfiguration configuration, 
            IHttpContextAccessor accessor, 
            IGetLoggedOnMemberUserService getLoggedOnMemberUserService,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _accessor = accessor;
            _converter = converter;
            _configuration = configuration;
            _applicationSettings = applicationSettingsOptions.Value;
            _getLoggedOnMemberUserService = getLoggedOnMemberUserService;
        }
        
        public async Task<IActionResult> IndexAsync()
        {
            try
            {
                // string ApiUrl = _configuration["ApiUrl"];
                ViewData["error"] = "";
                string token = HttpContext.Session.GetString("access_token");
                if (token == null) return RedirectToRoute(new { action = "Login", controller = "Account", area = "Identity" });
                string ssnNumber = _getLoggedOnMemberUserService.Setting(token, "ssnNumber");
                string businessPartnerNumber = _getLoggedOnMemberUserService.Setting(token, "businessPartnerNumber");
                
                string requestUrl = _applicationSettings.MemberApiUrl + "/api/v1/claims/" + businessPartnerNumber;
                
                using (HttpClient http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    _findClaimsResponseDto = Newtonsoft.Json.JsonConvert.DeserializeObject<FindClaimsResponseDto>(responseStr);
                }
                if (_findClaimsResponseDto.StatusCode == 200)
                {
                    return View("Index", _findClaimsResponseDto);
                }
                else
                {
                    return View("Index", _findClaimsResponseDto);
                }
            }
            catch (Exception)
            {
                return View("Index", _findClaimsResponseDto);
            }

        }
    }
}