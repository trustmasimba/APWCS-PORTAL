using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.Areas.Identity.Data;
using Portal.Areas.Identity.Pages.Account.Dtos;
using Portal.CustomValidation;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.SendEmails;
using Serilog.Context;
using IdNumber = Portal.AppClasses.IdNumber;
using SendEmailRequestDto = Portal.Services.SendEmails.Dtos.SendEmailRequestDto;

namespace Portal.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;
        private IHttpContextAccessor _accessor;
        private readonly ISendEmailService _sendEmailService;


        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ISendEmailService sendEmailService,
            AppDbContext context,
            IHttpContextAccessor accessor)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _accessor = accessor;
            _sendEmailService = sendEmailService;
        }

        [BindProperty]
        public InputModel Input { get; set; }
        public SelectList NationalitySelectList { get; private set; }
        public string ReturnUrl { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public class InputModel
        {
            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
            [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
            [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
            [Display(Name = "First Name")]
            public string FirstName { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
            [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
            [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
            [Display(Name = "Last Name")]
            public string LastName { get; set; }

            [Required]
            [StringLength(14, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 5)]
            [RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
            [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
            [Display(Name = "ID Number")]
            public string IDNumber { get; set; }

            [Required(ErrorMessage = "Nationality is required")]
            [Display(Name = "Nationality :")]
            public Int32? NationalityCode { get; set; }

            [Required]
            [StringLength(200, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
            // [RegularExpression(@"[a-zA-Z0-9_ '/-]*", ErrorMessage = " Valid characters:(A-Z)(a-z)(0-9)('.-)")]
            //[RegularExpression(@"^[a-zA-Z0-9 '.-]{1,50}$", ErrorMessage = "Should not contain special characters. Valid characters:(A-Z)(a-z)(0-9)('.-)")]
            [HasSpecialCharacters(ErrorMessage = "Only one single qoute is allowed.")]
            [Display(Name = "Company")]
            public string Organisation { get; set; }

            [Required]
            [RegularExpression(@"^([0-9]{7})([A-Z-a-z]{1})$", ErrorMessage = "Invalid SSR format.")]
            [StringLength(8, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 8)]
            [Display(Name = "SSR Number")]
            public string SSRNumber { get; set; }

            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; }

            [Required]
            [StringLength(25, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }

            public SelectList NationalitySelectList { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            var nationList = _context.Nationalities.FromSqlRaw<Nationality>("Select * from [REG].[tblNationality]").OrderByDescending(b => b.NationalityDescription).ToList();
            NationalitySelectList = new SelectList(nationList, "NationalityCode", "NationalityDescription");
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        
        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            string isDirector = "";
            string ipAddr = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            LogContext.PushProperty("Username", Input.Email);

            if (ModelState.IsValid)
            {
                try
                {
                    IdNumber id = new IdNumber();

                    if ((Input.NationalityCode == 1 && id.IsValidIdNumber(Input.IDNumber)==true) || Input.NationalityCode ==2)
                    {
                    string idno;
                    if (Input.NationalityCode == 1)
                    {
                        idno = id.FormatedIdNumber(Input.IDNumber);
                    }
                    else {
                        idno = Input.IDNumber;
                    }

                    using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
                    {
                        cmd.CommandText = "[REG].[uspGetEmployerRepresentativesWithDirector]";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.NVarChar, 9) { Value = Input.SSRNumber + string.Empty });
                        cmd.Parameters.Add(new SqlParameter("@IDNumber", SqlDbType.VarChar, 18) { Value = idno + string.Empty });
                        cmd.Parameters.Add(new SqlParameter("@EmailAddress", SqlDbType.NVarChar, 100) { Value = Input.Email + string.Empty });
                        cmd.Parameters.Add(new SqlParameter("@IsDirector", SqlDbType.NVarChar, 1) { Direction = ParameterDirection.Output });
                        cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                        cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.Int) { Direction = ParameterDirection.Output });
                        cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output });
                        if (cmd.Connection.State != ConnectionState.Open)
                        {
                            cmd.Connection.Open();
                        }
                        await cmd.ExecuteNonQueryAsync();
                        ActionResponse actionResponse = new();
                        actionResponse.RowsAffected = (int)cmd.Parameters["@RowsAffected"].Value;
                        actionResponse.ErrorMessage = Convert.ToString(cmd.Parameters["@ErrorMessage"].Value);
                        isDirector = Convert.ToString(cmd.Parameters["@IsDirector"].Value);

                        if (actionResponse.RowsAffected <= 0){
                            Serilog.Log.Information($"Failed Registration - {actionResponse.ErrorMessage}");
                            ModelState.AddModelError("", actionResponse.ErrorMessage);
                        }
                        else{
                            var user = new ApplicationUser
                            {
                                UserName = Input.Email,
                                Email = Input.Email,
                                FirstName = Input.FirstName,
                                LastName = Input.LastName,
                                IDNumber = idno,
                                Organisation = Input.Organisation,
                                SSRNumber = Input.SSRNumber,
                                DateEntered = DateTime.Now,
                                EnteredBy = Input.Email,
                                DateLastUpdated = DateTime.Now,
                                LastUpdatedBy = Input.Email,
                                Active = true
                            };

                            var result = await _userManager.CreateAsync(user, Input.Password);
                            if (result.Succeeded)
                            {
                                // assign default role.
                                await _userManager.AddToRoleAsync(user, "User");

                                    // assign default role.
                                if (isDirector.ToUpper().Equals("Y")) 
                                 await _userManager.AddToRoleAsync(user, "Director");

                                    Serilog.Log.Information("User created a new account with password.");

                                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                                var callbackUrl = Url.Page(
                                    "/Account/ConfirmEmail",
                                    pageHandler: "http://selfservice.nssa.org.zw/",
                                    values: new { area = "Identity", userId = user.Id, code },
                                    protocol: Request.Scheme);

                                string emailAddress = Input.Email;
                                string recipientName = Input.FirstName + " " + Input.LastName;
                                string emailSubject = "EMAIL CONFIRMATION";

                                //string msg = $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.";
                                string emailBody = $"<h4>Hello " + Input.FirstName + ", </h4> <br>" +
                                $"<h4>This email is a security measure to confirm your NSSA Self-service Portal account registration,</h4>" +
                                $"<h4> and that this email address belongs to " + recipientName + ". If it is, please tap/click the Confirm button below.</h4> <br />" +
                                $"<a href = '{HtmlEncoder.Default.Encode(callbackUrl)}'> " +
                                $"<button style='background-color: #4CAF50; border: none; color: white; padding: 10px 24px; text - align: center; text - decoration: none; display: inline - block; font - size: 14px; border-radius: 8px; '><strong>Confirm</strong></button></a> <br />" +
                                $"<h4>Alternatively you can go to the link provided below.</h4> <br />" +
                                $"<h4>{HtmlEncoder.Default.Encode(callbackUrl)}</h4> <br />" +
                                $"<h4>Your account will not be created until your email address is confirmed. </h4> <br />" +
                                $"<small>You are receiving this email because you're attempting to</small><br />" +
                                $"<small> create an account on NSSA Self-service Portal.</small><br />";

                                await _sendEmailService.SendEmail([
                                    new SendEmailRequestDto
                                    {
                                        EmailBody = emailBody,
                                        EmailSubject = emailSubject,
                                        RecipientName = recipientName,
                                        RecipientEmailAddresses = [emailSubject],
                                        CarbonCopyRecipientEmailAddresses = null
                                    }
                                ]);

                                if (_userManager.Options.SignIn.RequireConfirmedAccount)
                                {
                                    return RedirectToPage("RegisterConfirmation", new { email = Input.Email });
                                }
                                else
                                {
                                    await _signInManager.SignInAsync(user, isPersistent: false);
                                    return LocalRedirect(returnUrl);
                                }
                            }

                            foreach (var error in result.Errors)
                            {
                                ModelState.AddModelError(string.Empty, error.Description);
                            }
                        }
                    }
                  }
                  else
                  {
                        ModelState.AddModelError(string.Empty, "Invalid ID Number format. ");
                        Serilog.Log.Information("Invalid ID Number format.");
                  }
                }
                catch (Exception exx)
                {
                    Serilog.Log.Information($"Failed Registration - {exx.Message}");
                    ModelState.AddModelError(string.Empty, "An error occurred trying to create your account please contact NSSA IT team for the issue to be resolved");
                }
            }

            string messages = string.Join(", ", ModelState.Values
                                        .SelectMany(x => x.Errors)
                                        .Select(x => x.ErrorMessage));
            Serilog.Log.Information($"Invalid Input: {messages}.");
            var nationList = _context.Nationalities.FromSqlRaw<Nationality>("Select * from [REG].[tblNationality]").OrderByDescending(b => b.NationalityDescription).ToList();
            NationalitySelectList = new SelectList(nationList, "NationalityCode", "NationalityDescription");
            // If we got this far, something failed, redisplay form
            return Page();
        }
    }
}
