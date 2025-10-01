using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portal.AppClasses;
using Portal.Areas.Identity.Data;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class MailController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private IHttpContextAccessor _accessor;
        private readonly IWebHostEnvironment _env;
       

        public MailController(AppDbContext context, UserManager<ApplicationUser> userManager, IConverter converter, IHttpContextAccessor accessor, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _accessor = accessor;
            _env = env;
        }

        [HttpGet]
        public IActionResult SendMail()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SendEmail(CardEmail _email)
        {
            List<EmployeeEmail> mailList = new List<EmployeeEmail>();
            string emailBody = string.Empty;
            string sender = _email.sender; /*_userManager.GetUserAsync(HttpContext.User).Result.Email;*/
            string senderName = _userManager.GetUserAsync(HttpContext.User).Result.FirstName + " " + _userManager.GetUserAsync(HttpContext.User).Result.LastName;

            //sender = "gwanzurat@nssa.org.zw";
            //sender = "nssapayments@nssa.org.zw";
            //sender = _email.
            string password = _email.password;

            //password = _email.password;
            //string password = " Chihambakwe2020#$";
            string reciepient = "";
            string recieverEmail = string.Empty;
            if (_email.receiver.ToUpper().Equals("ALL"))
            {
                EmployeeEmail employeeEmail0 = new()
                {
                    firstName = "Tatenda Dzirove",
                    emailAddress = "dzirovet@nssa.org.zw"
                };
                mailList.Add(employeeEmail0);

                EmployeeEmail employeeEmail1 = new()
                {
                    firstName = "Celebrate Mhlanga",
                    emailAddress = "mhlangac@nssa.org.zw"
                };
                mailList.Add(employeeEmail1);

                EmployeeEmail employeeEmail4 = new()
                {
                    firstName = "Trevor Gwanzura",
                    emailAddress = "gwanzurat@nssa.org.zw"
                };
                mailList.Add(employeeEmail4);



                EmployeeEmail employeeEmail2 = new()
                {
                    firstName = "Victor Manyowa",
                    emailAddress = "manyowav@nssa.org.zw"
                };

                mailList.Add(employeeEmail2);

                EmployeeEmail employeeEmail3 = new()
                {
                    firstName = "Getrude Chipamba",
                    emailAddress = "chipambag@nssa.org.zw"
                };
                mailList.Add(employeeEmail3);

                EmployeeEmail employeeEmail = new()
                {
                    firstName = "Perpetua Chimeura",
                    emailAddress = "chimeurap@nssa.org.zw"
                };

                mailList.Add(employeeEmail);
                //mailList = _context.employeeEmail.FromSqlRaw<EmployeeEmail>("[P4Portal].[uspGetActiveDirectoryListing]").ToList();
                foreach (var i in mailList)
                {
                    reciepient = i.firstName;
                    recieverEmail = i.emailAddress;
                    senderName = "Arthur. J. Manase";
                    emailBody = $"<span style='color: #03787E'><font size='+0'>Dear <strong>{reciepient}</strong></font></span>";
                    SendMails newEmails = new SendMails(_context, _env, recieverEmail, emailBody, reciepient, _email.subject, sender, senderName, password, _accessor);
                    newEmails.Sendmail();
                }
            }
            else { 

            senderName = "Trevor Gwanzura";
            //reciepient = "Trevor Gwanzura";
            emailBody = $"<span style='color: #03787E'><font size='+2'>Dear <strong>{reciepient}</strong></font></span>";
            SendMails newEmail = new SendMails(_context, _env, _email.receiver, emailBody, reciepient, _email.subject, sender, senderName, password, _accessor);
            newEmail.Sendmail();
            }
            return View("EmailSuccess");
        }
    }
}
