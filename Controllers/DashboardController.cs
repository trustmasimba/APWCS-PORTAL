using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Portal.Helpers;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Portal.AppClasses;
using Portal.EmployeeSignIn.Services.Find;

namespace Portal.Controllers
{
    [SessionCheck]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class DashboardController : Controller
    {
        private readonly IGetLoggedOnMemberUserService _getLoggedOnMemberUserService;
        public DashboardController(IGetLoggedOnMemberUserService getLoggedOnMemberUserService)
        {
            _getLoggedOnMemberUserService = getLoggedOnMemberUserService;
                
        }
        public IActionResult Index()
        {
            var token = HttpContext.Session.GetString("access_token");
            string ssnNumber = _getLoggedOnMemberUserService.Setting(token, "ssnNumber");
            var isPasswordReset = _getLoggedOnMemberUserService.Setting(token, "isPasswordReset");

            //if (token != null)
            //{
            //    var stream = token;
            //    var handler = new JwtSecurityTokenHandler();
            //    var jsonToken = handler.ReadToken(stream);
            //    var tokenS = handler.ReadToken(stream) as JwtSecurityToken;
            //    var ssnNumber = tokenS.Claims.First(claim => claim.Type == "ssnNumber").Value;
            //    isPasswordReset = tokenS.Claims.First(claim => claim.Type == "isPasswordReset").Value;
            //}

            if(isPasswordReset == "False")
            {
                return RedirectToAction("Index", "ChangePassword");
            }else
                return View();
        }
                
    }
}
