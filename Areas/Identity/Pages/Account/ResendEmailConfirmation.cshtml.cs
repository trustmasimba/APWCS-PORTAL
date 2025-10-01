using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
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
using Portal.Services.SendEmails;
using Portal.Services.SendEmails.Dtos;
using Serilog.Context;

namespace Portal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ResendEmailConfirmationModel(
        AppDbContext appDbContext,
        AuthDbContext authDbContext,
        ISendEmailService sendEmailService,
        IWebHostEnvironment webHostEnvironment,
        IHttpContextAccessor httpContextAccessor,
        UserManager<ApplicationUser> userManager) : PageModel
    {
        private readonly IWebHostEnvironment _webHostEnvironment = webHostEnvironment;
        AuthDbContext _authDbContext = authDbContext;
        AppDbContext _appDbContext = appDbContext;


        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            LogContext.PushProperty("HostMachine", httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString());
            LogContext.PushProperty("Username", Input.Email);

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                Serilog.Log.Warning($"Resend Email Confirmation => {Input.Email} does not exist.");
                ModelState.AddModelError(string.Empty, "Verification email sent. Please check your email.");
                return Page();
            }

            var userId = await userManager.GetUserIdAsync(user);
            var code = await userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page(
                "/Account/ConfirmEmail",
                pageHandler: "http://selfservice.nssa.org.zw/",
                values: new { userId, code },
                protocol: Request.Scheme);
            
            string emailAddress = Input.Email;
            string recipientName = user.FirstName + " " + user.LastName;
            
            string emailBody = $"<h4>Hello " + user.FirstName + ", </h4> <br>" +
           $"<h4>This email is a security measure to confirm your NSSA Self-service Portal account registration,</h4>" +
           $"<h4> and that this email address belongs to " + recipientName + ". If it is, please tap/click the Confirm button below.</h4> <br />" +
           $"<a href = '{HtmlEncoder.Default.Encode(callbackUrl)}'> " + 
           $"<button style='background-color: #4CAF50; border: none; color: white; padding: 10px 24px; text - align: center; text - decoration: none; display: inline - block; font - size: 14px; border-radius: 8px; '><strong>Confirm</strong></button></a> <br />" +
           $"<h4>Alternatively you can go to the link provided below.</h4> <br />" +
           $"<h4>{HtmlEncoder.Default.Encode(callbackUrl)}</h4> <br />" +
           $"<h4>Your account will not be created until your email address is confirmed. </h4> <br />" +
           $"<small>You are receiving this email because you're attempting to</small><br />" +
           $"<small> create an account on NSSA Self-service Portal.</small><br />";

            Serilog.Log.Information($"Resend Email Confirmation => Initiated Resent Email Confirmation.");

            await sendEmailService.SendEmail([
                new SendEmailRequestDto
                {
                    EmailBody = emailBody,
                    RecipientName = recipientName,
                    EmailSubject = "EMAIL CONFIRMATION",
                    RecipientEmailAddresses = [emailAddress],
                    CarbonCopyRecipientEmailAddresses = null
                }
            ]);
          
            ModelState.AddModelError(string.Empty, "Verification email sent. Please check your email.");
            return Page();
        }
    }
}
