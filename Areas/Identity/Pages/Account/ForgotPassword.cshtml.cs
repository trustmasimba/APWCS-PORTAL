using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Portal.Areas.Identity.Data;
using Microsoft.AspNetCore.Http;
using Portal.Data;
using Microsoft.AspNetCore.Hosting;
using Portal.Services.SendEmails.Dtos;
using Portal.Services.SendEmails;
using Serilog.Context;

namespace Portal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ForgotPasswordModel : PageModel
    {
        private readonly AuthDbContext _context;
        private readonly AppDbContext _appDbContext;
        private readonly IWebHostEnvironment _env;
        private readonly ISendEmailService _sendEmailService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;


        public ForgotPasswordModel(UserManager<ApplicationUser> userManager, 
                                   AppDbContext appDbContext,
                                   AuthDbContext context,
                                   IHttpContextAccessor httpContextAccessor,
                                   IWebHostEnvironment env,
                                   ISendEmailService sendEmailService)
        {
            _userManager = userManager;
            _context = context;
            _appDbContext = appDbContext;
            _httpContextAccessor = httpContextAccessor;
            _env = env;
            _sendEmailService = sendEmailService;
        }

        public string ErrorMessage { get; set; }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            LogContext.PushProperty("HostMachine", _httpContextAccessor.HttpContext.Connection?.RemoteIpAddress.ToString());
            LogContext.PushProperty("Username", Input.Email);

            if (ModelState.IsValid)
            {
                try
                {
                    ApplicationUser applicationUser = await _userManager.FindByEmailAsync(Input.Email);

                    if (applicationUser is null)
                    {
                        ErrorMessage = "Email does not exist.";
                        return Page();
                    }
                    
                    bool confirmed = await _userManager.IsEmailConfirmedAsync(applicationUser);
                    if (!confirmed)
                    {
                        ErrorMessage = "Your email address is not active. Please contact the administrator.";
                        return Page();
                    }
                    
                    string code = await _userManager.GeneratePasswordResetTokenAsync(applicationUser);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    string callbackUrl = Url.Page(
                        "/Account/ResetPassword",
                        pageHandler: "http://selfservice.nssa.org.zw/",
                        values: new { area = "Identity", code },
                        protocol: Request.Scheme);


                    string emailAddress = Input.Email;
                    string fullName = Input.Email;
                    string recipientName = applicationUser.FirstName + " " + applicationUser.LastName;
                    string subject = "FORGOT PASSWORD";
                    string emailBody = $"<p>Hi " + recipientName + ", </p> <br>" +
                        $"<h4>Forgot your password? No worries, we've got you covered.   </h4>" +
                        $"<h4>Click the button below to reset your password.  </h4> <br />" +
                        $"<a href = '{HtmlEncoder.Default.Encode(callbackUrl)}'> " +
                        $"<button style='background-color: #4CAF50; border: none; color: white; padding: 10px 24px; text - align: center; text - decoration: none; display: inline - block; font - size: 14px; border-radius: 8px; '><strong>Set New Password</strong></button></a> <br />" +
                        $"<br /><small>*If you didn't make this request, or made it by mistake, please ignore this email.</small><br />" +
                        $"<small> Your password will remain as it was.</small><br />";


                    await _sendEmailService.SendEmail([
                        new SendEmailRequestDto
                        {
                            EmailBody = emailBody,
                            EmailSubject = subject,
                            RecipientName = recipientName,
                            RecipientEmailAddresses = [emailAddress],
                            CarbonCopyRecipientEmailAddresses = null
                        }
                    ]);
                    return RedirectToPage("./ForgotPasswordConfirmation");

                }
                catch(Exception ex)
                {
                    Serilog.Log.Error($"Forgot Password => Failed to send forgot password token with error message: {ex.Message}.");
                    return RedirectToPage("./ForgotPasswordConfirmation");
                }
            }

            return Page();
        }
    }
}
