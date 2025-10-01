using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Portal.Areas.Identity.Data;
using Portal.Data;
using Serilog.Context;

namespace Portal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ResetPasswordModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AuthDbContext _context;
        private IHttpContextAccessor _accessor;

        public ResetPasswordModel(UserManager<ApplicationUser> userManager, 
            AuthDbContext context, IHttpContextAccessor accessor)
        {
            _userManager = userManager;
            _context = context;
            _accessor = accessor;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }

            public string Code { get; set; }
        }

        public IActionResult OnGet(string code = null)
        {
            if (code == null)
            {
                return BadRequest("A code must be supplied for password reset.");
            }
            else
            {
                Input = new InputModel
                {
                    Code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code))
                };
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            LogContext.PushProperty("Username", Input.Email);

            try
            { 
                var user = await _userManager.FindByEmailAsync(Input.Email);

                if (user == null)
                {
                    Serilog.Log.Warning($"Reset Password => {Input.Email} does not exist.");
                    // Don't reveal that the user does not exist
                    return RedirectToPage("./ResetPasswordConfirmation");
                }

                var result = await _userManager.ResetPasswordAsync(user, Input.Code, Input.Password);
                if (result.Succeeded)
                {
                    LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
                    LogContext.PushProperty("Username", Input.Email);
                    Serilog.Log.Information($"Reset Password => User changed password via reset password.");


                    if (await _userManager.IsLockedOutAsync(user))
                    {
                        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow);
                    }
                    return RedirectToPage("./ResetPasswordConfirmation");
                }
           
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                Serilog.Log.Information($"Reset Password => Errors encountered ; {result.Errors}.");
                return Page();
            }
            catch (Exception ex)
            {
                Serilog.Log.Error($"Reset Password => Failed to reset password with error message: {ex.Message}.");
                return Page();
            }
        }
    }
}
