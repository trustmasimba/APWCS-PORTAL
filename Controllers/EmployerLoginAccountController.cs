using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Portal.Areas.Identity.Data;
using Serilog.Context;
using System.Threading.Tasks;
using System.Linq;

namespace Portal.Controllers
{
    [Authorize]
    public class EmployerLoginAccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<EmployerLoginAccountController> _logger;
        private readonly IHttpContextAccessor _accessor;

        public EmployerLoginAccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<EmployerLoginAccountController> logger,
            IHttpContextAccessor accessor)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _accessor = accessor;
        }

        [HttpPost]
        [Route("Account/ChangePassword")] // This keeps the original URL
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            try
            {
                string currentUser = _userManager.GetUserAsync(HttpContext.User).Result?.Email;
                LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
                LogContext.PushProperty("Username", currentUser);

                // Validate input
                if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
                {
                    return Json(new { success = false, message = "All fields are required." });
                }

                if (newPassword != confirmPassword)
                {
                    return Json(new { success = false, message = "New passwords do not match." });
                }

                if (newPassword.Length < 6)
                {
                    return Json(new { success = false, message = "Password must be at least 6 characters long." });
                }

                // Get current user
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    Serilog.Log.Error($"Change password => Unable to load user with ID '{_userManager.GetUserId(User)}'.");
                    return Json(new { success = false, message = "User not found." });
                }

                // Change password using the same logic as your existing ChangePasswordModel
                var changePasswordResult = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

                if (changePasswordResult.Succeeded)
                {
                    // Refresh sign-in like your existing implementation
                    await _signInManager.RefreshSignInAsync(user);

                    Serilog.Log.Information($"Change password => User changed their password successfully via modal.");
                    return Json(new { success = true, message = "Your password has been changed successfully." });
                }
                else
                {
                    var errors = string.Join(", ", changePasswordResult.Errors.Select(e => e.Description));
                    foreach (var error in changePasswordResult.Errors)
                    {
                        Serilog.Log.Error($"Change password => {error.Description}.");
                    }
                    return Json(new { success = false, message = errors });
                }
            }
            catch (System.Exception ex)
            {
                Serilog.Log.Error($"Change password => Error: {ex.Message}.");
                return Json(new { success = false, message = "An error occurred while changing password." });
            }
        }

        [HttpPost]
        [Route("Account/SkipPasswordChange")] // This keeps the original URL
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SkipPasswordChange()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    user.RequiresPasswordChange = false;
                    await _userManager.UpdateAsync(user);

                    string currentUser = user.Email;
                    LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
                    LogContext.PushProperty("Username", currentUser);

                    Serilog.Log.Information($"User {user.Email} skipped password change after OTP verification.");
                }

                return Json(new { success = true });
            }
            catch (System.Exception ex)
            {
                Serilog.Log.Error($"Error skipping password change: {ex.Message}");
                return Json(new { success = false });
            }
        }

        /// <summary>
        /// Alternative method to redirect to your existing ChangePassword page instead of using modal
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> RedirectToChangePassword()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                // Clear the flag since user is going to change password page
                user.RequiresPasswordChange = false;
                await _userManager.UpdateAsync(user);

                // Set a temp data to show success message on the change password page
                TempData["FromOtpVerification"] = true;
                TempData["StatusMessage"] = "Account verified successfully! You can now update your password.";
            }

            return RedirectToPage("/Account/Manage/ChangePassword", new { area = "Identity" });
        }
    }
}