using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.EmployeeSignIn.Dto;
using Portal.EmployeeSignIn.Services;

namespace Portal.EmployeeSignIn.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class EmployeeLoginController : Controller
    {
        private readonly IMemberLoginService _memberLoginService;
        public EmployeeLoginController(IMemberLoginService memberLoginService)
        {
            _memberLoginService = memberLoginService;
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]   
        public async Task<IActionResult> LoginAsync(MemberLoginRequestDto memberLoginRequestDto)
        {
            string username = memberLoginRequestDto.Username;
            string password = memberLoginRequestDto.Password;
            
            MemberLoginResponseDto memberLoginResponseDto = await _memberLoginService.LoginAsync(username, password);
            
            if (memberLoginResponseDto.IsSuccess)
            {
                int expiryTimeInSeconds = Convert.ToInt32(memberLoginResponseDto.SignInSuccess.expires_in);
                string expiryTime = DateTime.Now.AddSeconds(expiryTimeInSeconds).ToString(CultureInfo.InvariantCulture);
                
                HttpContext.Session.SetString("access_token", memberLoginResponseDto.SignInSuccess.access_token);
                HttpContext.Session.SetString("expires_in", expiryTime);
                return Ok(memberLoginResponseDto.SignInSuccess);
            }

            return BadRequest();
        }
    }
}
