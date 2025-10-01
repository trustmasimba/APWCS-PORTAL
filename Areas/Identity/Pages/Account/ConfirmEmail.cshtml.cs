using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using MimeKit;
using Portal.Areas.Identity.Data;
using Portal.Data;
using Serilog.Context;

namespace Portal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AuthDbContext _context;
        private IHttpContextAccessor _accessor;

        public ConfirmEmailModel(UserManager<ApplicationUser> userManager,
            AuthDbContext context, IHttpContextAccessor accessor)
        {
            _userManager = userManager;
            _context = context;
            _accessor = accessor;
        }

        [TempData]
        public string StatusMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(string userId, string code)
        {
            LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());

            if (userId == null || code == null)
            {
                
                return RedirectToPage("/Index");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                LogContext.PushProperty("Username", userId);
                Serilog.Log.Warning("Confirm Email => Unable to load user with ID: {0}.", userId);
                return NotFound($"Email Confirmation - Unable to load user with ID '{userId}'.");
            }

            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            var result = await _userManager.ConfirmEmailAsync(user, code);
            if (result.Succeeded)
            {
                LogContext.PushProperty("Username", user.Email);
                Serilog.Log.Information("Email Confirmation => Email confirmation successful.", user.Email);
            }

            
            StatusMessage = result.Succeeded ? "Thank you for confirming your email." : "Error confirming your email.";
            return Page();
        }
    }
}
