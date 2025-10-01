using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Portal.Areas.Identity.Data;
using Portal.Data;
using Serilog.Context;

namespace Portal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<LogoutModel> _logger;
        private readonly AuthDbContext _context;
        private IHttpContextAccessor _accessor;

        public LogoutModel(SignInManager<ApplicationUser> signInManager, 
            ILogger<LogoutModel> logger, AuthDbContext context, IHttpContextAccessor accessor)
        {
            _signInManager = signInManager;
            _logger = logger;
            _context = context;
            _accessor = accessor;
        }

        public async Task<IActionResult> OnGet(string returnUrl = null)
        {
            
            string _username = HttpContext.User.Identity.Name;
            LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            LogContext.PushProperty("Username", _username);

            await _signInManager.SignOutAsync();

            Serilog.Log.Information("User logged out.", _username);
            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return RedirectToPage("Identity/Account/Login");
            }
        }

        public async Task<IActionResult> OnPost(string returnUrl = null)
        {
            string _username = HttpContext.User.Identity.Name;
            LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            LogContext.PushProperty("Username", _username);

            await _signInManager.SignOutAsync();
       
            Serilog.Log.Information("User logged out.", _username);
            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return RedirectToPage("Identity/Account/Login");
            }
        }
    }
}
