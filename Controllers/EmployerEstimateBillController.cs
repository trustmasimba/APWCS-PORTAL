using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Portal.Models;
using System.Diagnostics;
using Portal.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Web;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using System.Reflection;

using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Text.RegularExpressions;
using DinkToPdf;
using System.IO;
using DinkToPdf.Contracts;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using System.Runtime.Loader;
using System.Globalization;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

//using Serilog.Context;

namespace Portal.Controllers
{
    [Authorize(Roles = "Administrator,User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class EmployerEstimateBillController : Controller
    {
        private readonly AppDbContext _context;

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private IConverter _converter;
        private IHttpContextAccessor _accessor;


        public EmployerEstimateBillController(AppDbContext context,
           UserManager<ApplicationUser> userManager, IConverter convert,
           IHttpContextAccessor accessor)
        {
            _context = context;
            _userManager = userManager;
            _converter = convert;
            _accessor = accessor;
        }

        public IActionResult Index()
        {
            //Serilog.Log.Information($"EmployerEstimate Bill => Opened  Employer Estimate Bill Page.");
            return View();
        }

        [HttpPost]
        public IActionResult GetEmployerEstimateBills(string startPeriod)
        {
            ViewData["error"] = "";
            if (startPeriod == null)
            {
                ViewData["error"] = "Please select the period.";
                return View("Index");
            }
            else
            { 
                List<EmployerEstimateBillResponse> empestimatebills = new List<EmployerEstimateBillResponse>();
                Employer employer = new Employer();
                string SSR = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;

                //LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
                //LogContext.PushProperty("Username", _userManager.GetUserAsync(HttpContext.User).Result.Email);

                decimal prevapwcs = 0;
                decimal prevpobs = 0;
                decimal prevpaymentstotals = 0;

                decimal curpayapwcs = 0;
                decimal curpaypobs = 0;
                decimal currentpaymentstotal = 0;

                decimal ovbillapwcs = 0;
                decimal ovbillpobs = 0;
                decimal overalbillpaymentstotal = 0;

                employer = _context.Employers.FromSqlRaw<Employer>("EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}", SSR)
                  .ToList().FirstOrDefault();

                EmployerEstimateBillResponse estimateBillResponse = _context.EmployerEstimateBillResponses.
                    FromSqlRaw<EmployerEstimateBillResponse>(
                    "EXEC Bill.uspGetCurrentPayment @Period = {0}, @SSRNUMBER = {1}",
                   startPeriod, SSR)
                    .ToList().FirstOrDefault();

                EmployerEstimateBillResponse employerEstimateBillResponse = _context.EmployerEstimateBillResponses.
                    FromSqlRaw<EmployerEstimateBillResponse>(
                    "EXEC Bill.uspGetOpeningBalance @Period = {0}, @SSRNUMBER = {1}",
                    startPeriod, SSR)
                    .ToList().FirstOrDefault(); //"EXEC Bill.uspGetPreviousPayments @Period = {0}, @SSRNUMBER = {1}",

                EmployerEstimateBillResponse overalbills = _context.EmployerEstimateBillResponses.
                    FromSqlRaw<EmployerEstimateBillResponse>(
                    "EXEC Bill.uspGetCurrentBill @Period = {0}, @SSRNUMBER = {1}",
                    startPeriod, SSR)
                     .ToList().FirstOrDefault(); //"EXEC Bill.uspGetOverallBill @Period = {0}, @SSRNUMBER = {1}",

                if (employerEstimateBillResponse != null)
                {
                    prevapwcs = employerEstimateBillResponse.APWCS;
                    prevpobs = employerEstimateBillResponse.POBS;
                    prevpaymentstotals = prevpobs + prevapwcs;
                }

                if (estimateBillResponse != null)
                {
                    curpayapwcs = estimateBillResponse.APWCS;
                    curpaypobs = estimateBillResponse.POBS;
                    currentpaymentstotal = curpaypobs + curpayapwcs;
                }

                if (overalbills != null)
                {
                    ovbillapwcs = overalbills.APWCS;
                    ovbillpobs = overalbills.POBS;
                    overalbillpaymentstotal = ovbillpobs + ovbillapwcs;
                }
                decimal pobsBal = (prevpobs + ovbillpobs) - curpaypobs;
                decimal apwcsBal = (prevapwcs + ovbillapwcs) - curpayapwcs;
                decimal totalBal = pobsBal + apwcsBal;

                var globalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 20, Bottom = 20 },
                    DocumentTitle = "Estimated Employer Bill"
                };

                var objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = GetHTMLString(employer.TradeName, employer.IndustryCode, employer.WCIFRate, prevapwcs, prevpobs, ovbillapwcs, ovbillpobs, employer.BusinessPartnerNumber, curpayapwcs, curpaypobs, startPeriod, SSR, overalbillpaymentstotal, currentpaymentstotal, prevpaymentstotals, pobsBal, apwcsBal, totalBal),
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "ReportCSS", "EmployerBillEstimate.css") },
                    //,HeaderSettings = { FontName = "Courier New", FontSize = 9, Right = "Page [page] of [toPage]", Line = false },
                    FooterSettings = { FontName = "BroadWay", FontSize = 12, Line = false, Left = "A Life Long Promise." }
                };

                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                //Serilog.Log.Information($"Employer Estimate Bill => Generated Employer Estimate Bill for period {startPeriod}.");
                var file = _converter.Convert(pdf);
                return File(file, "application/pdf");
            }
        }

        private string GetHTMLString(string tradeName, string industryCode, string wcifrate, decimal prevapwcs, decimal prevpobs, decimal ovbillapwcs, decimal ovbillpobs, long BPNumber, decimal curpayapwcs, decimal curpaypobs,string startPeriod,string SSR,decimal overalbillpaymentstotal, decimal currentpaymentstotal,decimal prevpaymentstotals, decimal pobsBal, decimal apwcsBal, decimal totalBal )
        {
            var sb = new StringBuilder();

            sb.AppendFormat(@"<!DOCTYPE html>
                        <html xmlns='http://www.w3.org/1999/xhtml'>
                        <head>
                            <title> Statement </title>
                        </head>
                        <body>
                        <br />
                            <div class='fromto from'>
                                <div class='fromtocontent'>
                                    <span>NSSA House</span><br />
                                    <span>Sam Nujoma Street</span><br />
                                    <span>Selous Avenue, Harare</span><br />
                                    <span>Fax: (0242) 796320/799042</span><br />
                                </div>
                            </div>
                            <div class='fromto to'>
                                <div class='fromtocontent'>
                                    <IMG src='https://selfservice.nssa.org.zw//img/newlogo.PNG' alt='NSSA logo' height = '81' width = '170'>
                                </div>
                            </div>
                            
                            <header class='hcenter'>
                                <br />
                                <span class='hcenter'><strong>Employer Estimate</strong></span><br />
                                <span class='hcenter'><strong>Bill</strong></span><br />
                            </header>");

            sb.AppendFormat(@"
                            <span class='span-normaltext'><strong>Employer Name </strong>:{0}</span>
                            </table><br><br>
                            <table align='center' border='0'  width='1100' style='border - collapse: collapse;'>
                              <tr >
                                <td><span class='span-normaltext'><strong>Employer Details</strong></span>
                                <td></td>
                                <td></td>
                                <td></td>
                              </tr>
                              <tr>
                                <td></td>
                                <td></td>
                                <td></td>
                                <td></td>
                              </tr>
                            </table>
<table align='center' border='0'  width='1100' style='border - collapse: collapse;'>
  <tr bgcolor='#03787C' >
    <td></td>
    
  </tr>
  
</table>
<table align='center' border='0'  width='1100' style='border - collapse: collapse;'>
  <tr >
    <td><span class='span-normaltext'><strong>SSR Number :</strong></span></td>
    <td><span class='span-normaltext'>{1} </span></td>
    <td><span class='span-normaltext'><strong>BP Number :</strong></span></td>
    <td align='right'><span class='span-normaltext'>{2}</span></td>
  </tr><br><br>
  <tr>
    <td><span class='span-normaltext'><strong>Industry Code :</strong></span></td>
    <td><span class='span-normaltext'>{3}</font></td>
    <td><span class='span-normaltext'><strong>WCIF Rate :</strong></span></td>
    <td align='right'><span class='span-normaltext'>{4}</span></td>
  </tr>
</table>
</p>
<br />
<table align='center' border='0'  width='1100' style='border - collapse: collapse;'>
  <tr >
    <td><span class='span-normaltext'><strong>Contribution and Premium Estimate Bill Summary</strong></span></td>
    <td></td>
    <td></td>
 <td align='right'><span class='span-normaltext'><strong>Period:{5}</strong></span></td>
  </tr>
  <tr>
    <td></td>
    <td></td>
    <td></td>
 <td></td>
  </tr>
 
</table>
<table align='center' border='0'  width='1100' style='border - collapse: collapse;'>
  <tr bgcolor='#03787C'>
    <td></td>
  </tr>
  
</table>", tradeName,SSR, BPNumber,industryCode, string.Concat(wcifrate, "%"), CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(Convert.ToInt32(startPeriod.Substring(startPeriod.Length - 2))) + "-" + startPeriod.Remove(4));

  sb.Append(@"<table align='center' border='0' cellpadding='5px' cellspacing='0' width='1100' style='border-collapse: collapse;'>
  <tr bgcolor='#d0f6f7'>
    <td><span class='span-normaltext'><strong>Details</strong></span></td>
    <td align='right'><span class='span-normaltext'><strong>POBS</strong></span></td>
    <td align='right'><span class='span-normaltext'><strong>APWCS</strong></span></td>
<td align='right'><span class='span-normaltext'><strong>Total</strong></span></td>
  </tr>");
            {
                sb.AppendFormat(@"<tr>
                                      <td><span class='span-normaltext'>Opening Balance</span></td>
                                      <td align='right'><span class='span-normaltext'>{0}</span></td>
                                      <td align='right'><span class='span-normaltext'>{1}</span></td>
                                      <td align='right'><span class='span-normaltext'>{6}</span></td>
                    </tr><br>

                                      <tr>
                                      <td><span class='span-normaltext'>Current Bill</span></td>
                                      <td align='right'><span class='span-normaltext'>{2}</span></td>
                                      <td align='right'><span class='span-normaltext'>{3}</span></td>
                                      <td align='right'><span class='span-normaltext'>{7}</span></td>
                                       </tr>
                                        <br>
                                      <tr>
                                      <td><span class='span-normaltext'>Less Payments</span></td>
                                      <td align='right'><span class='span-normaltext'>{4}</span></td>
                                      <td align='right'><span class='span-normaltext'>{5}</span></td>
                                      <td align='right'><span class='span-normaltext'>{8}</span></td>
                                       </tr>
                                        <br>
                                      <tr>
                                      <td><span class='span-normaltext'><strong>Amount Due</strong></span></td>
                                      <td align='right'><span class='span-normaltext'><strong>{9}</strong></span></td>
                                      <td align='right'><span class='span-normaltext'><strong>{10}</strong></span></td>
                                      <td align='right'><span class='span-normaltext'><strong>{11}</strong></span></td>
                                       </tr>


", string.Format("{0:#,##0.00;(#,##0.00);0.00}", prevpobs), string.Format("{0:#,##0.00;(#,##0.00);0.00}", prevapwcs),
string.Format("{0:#,##0.00;(#,##0.00);0.00}", ovbillpobs),
string.Format("{0:#,##0.00;(#,##0.00);0.00}", ovbillapwcs), string.Format("{0:#,##0.00;(#,##0.00);0.00}", curpaypobs),
string.Format("{0:#,##0.00;(#,##0.00);0.00}", curpayapwcs), string.Format("{0:#,##0.00;(#,##0.00);0.00}", prevpaymentstotals),
 string.Format("{0:#,##0.00;(#,##0.00);0.00}", overalbillpaymentstotal), string.Format("{0:#,##0.00;(#,##0.00);0.00}", currentpaymentstotal),
 string.Format("{0:#,##0.00;(#,##0.00);0.00}", pobsBal),
 string.Format("{0:#,##0.00;(#,##0.00);0.00}", apwcsBal), string.Format("{0:#,##0.00;(#,##0.00);0.00}", totalBal));
                
            }
            
      sb.AppendFormat(@"</table> <br /><p class='span-normaltext'><strong>NB:</strong>
   <i>This is an estimated bill based on the last actual assessment and is subject to adjustment upon actual
inspection.</i></p>
    <ul>
    <li class='span-normaltext'><i>An employer is obliged to deduct NSSA contributions and premiums from all employees each
month and remit to NSSA on or before the 10th of each month.</i></li>
<li class='span-normaltext'><i>Failure to remit contributions and premiums by due date will attract surcharges and penalties.</i></li>
    <li class='span-normaltext'><i>P4 returns must be submitted every month immediately after payroll run or at least not later than
the 16th of each month.</i></li>
</ul>
<p class='span-normaltext'><i>For any queries or clarifications contact your nearest NSSA Regional Office.</i></p>

                        </body>
                        </html>");
            return sb.ToString();
        }

        

        public IActionResult EmployerBillStatement()
        {
            return View();
        }


    }


internal class CustomAssemblyLoadContext : AssemblyLoadContext
        {
            public IntPtr LoadUnmanagedLibrary(string absolutePath)
            {
                return LoadUnmanagedDll(absolutePath);
            }
            protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
            {
                return LoadUnmanagedDllFromPath(unmanagedDllName);
            }

            protected override Assembly Load(AssemblyName assemblyName)
            {
                throw new NotImplementedException();
            }


        //private static string GetHTMLString(string TradeName, long IndustryCode, decimal prevapws, decimal prevpobs, decimal ovbillapwcs, decimal ovbillpobs, long BPNumber, decimal curpayapwcs, decimal curpaypobs)
        //{
            
        //}



    }
}
