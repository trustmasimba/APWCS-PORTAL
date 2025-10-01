using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.EmployerDetails.Models;
using Portal.EmployerDetails.Services.Find;
using Portal.Staff.EmployerStatement.Dtos;
using Portal.Staff.EmployerStatement.Services.Find;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Staff.EmployerStatement.Controllers
{
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class EmployerStatementController : Controller
    {
        private readonly IFindStatementValuesService _findStatementValuesService;
        private readonly IConverter _converter;
        private readonly IHttpContextAccessor _accessor;
        private readonly IFindEmployerServices _findEmployerServices;
        public EmployerStatementController(IFindStatementValuesService findStatementValuesService, 
            IConverter converter, IHttpContextAccessor accessor, IFindEmployerServices findEmployerServices)
        {
            _findStatementValuesService = findStatementValuesService;
            _findEmployerServices = findEmployerServices;
            _converter = converter;
            _accessor = accessor;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetStatementAsync(GenerateStatementViewModel generateStatementViewModel)
        {
            GetEmployerStatementRequestDto getEmployerStatementRequest = new()
            {
                BusinessPartnerNumber = 0,
                SsrNumber = generateStatementViewModel.SSRNumber,
                EndDate = generateStatementViewModel.EndDate.ToString("yyyyMMdd"),
                StartDate = generateStatementViewModel.StartDate.ToString("yyyyMMdd")
            };

            CurrentEmployer employer = await _findEmployerServices.GetCurrentEmployerDetails(getEmployerStatementRequest.SsrNumber);

            int result = DateTime.Compare(generateStatementViewModel.EndDate, generateStatementViewModel.StartDate);
            int resultdt = DateTime.Compare(generateStatementViewModel.EndDate, DateTime.Now);
            int resultdt2 = DateTime.Compare(generateStatementViewModel.StartDate, DateTime.Now);

            if (result < 0) ModelState.AddModelError("", "End date cannot be less than Start date.");
            if (resultdt > 0) ModelState.AddModelError("", "End date cannot be greater than today's date.");
            if (resultdt2 > 0) ModelState.AddModelError("", "Start date greater be less than today's date.");
            if (employer is null) ModelState.AddModelError("", "Employer details not found.");

            if (ModelState.IsValid)
            {
                try
                {
                    List<StatementDto> statementDtos = await _findStatementValuesService.GetStatementAsync(getEmployerStatementRequest);
                   

                    if (statementDtos.Count > 0)
                    {
                        var globalSettings = new GlobalSettings
                        {
                            ColorMode = ColorMode.Color,
                            Orientation = Orientation.Portrait,
                            PaperSize = PaperKind.A4,
                            Margins = new MarginSettings { Top = 20, Bottom = 20 },
                            DocumentTitle = "NSSA Account Statement for " + employer.SSRNumber + " PDF"
                        };

                        var objectSettings = new ObjectSettings
                        {
                            PagesCount = true,
                            HtmlContent = GetHTMLString(statementDtos, employer.BusinessPartnerNumber, employer.SSRNumber, employer.TradeName, employer.Address1, employer.Address2, employer.Address3, employer.Address4, generateStatementViewModel.StartDate, generateStatementViewModel.EndDate, employer.IndustryName, employer.WCIFRate),
                            WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "ReportCSS", "AccountStatement.css") },
                            HeaderSettings = { FontName = "Courier New", FontSize = 9, Line = false },
                            FooterSettings = { FontName = "Courier New", FontSize = 9, Line = false, Left = "Generated on :" + DateTime.Now, Right = "Page [page] of [toPage]" }
                        };

                        var pdf = new HtmlToPdfDocument()
                        {
                            GlobalSettings = globalSettings,
                            Objects = { objectSettings }
                        };

                        //Serilog.Log.Information($"Account Statement => Generated Account Statement for SRR : {SsrNumber} for range starting {model.StartDate} ending {model.EndDate}.");
                        var file = _converter.Convert(pdf);
                        return File(file, "application/pdf");
                    }
                    else
                    {
                        ModelState.AddModelError("", "No records to show");
                        return View("Index");
                    }
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "No records to show");
                    return View("Index");
                }
            }

            return View("Index");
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
        }

        public static string GetHTMLString(List<StatementDto> Transactions, long BPN, string SSR, string Company, string add1, string addr2, string addr3, string addr4, DateTime strDate, DateTime endDate, string IndustryCode, string Wcifrate)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder companyAdd = new StringBuilder();
            if (add1.Length != 0)
            {
                companyAdd.AppendFormat(@"<br /><span>{0}</span>", add1.Trim().ToUpper());
            }
            if (addr2.Length != 0)
            {
                companyAdd.AppendFormat(@"<br /><span>{0}</span>", addr2.Trim().ToUpper());
            }
            if (addr3.Length != 0)
            {
                companyAdd.AppendFormat(@"<br /><span>{0}</span>", addr3.Trim().ToUpper());
            }
            if (addr4.Length != 0)
            {
                companyAdd.AppendFormat(@"<br /><span>{0}</span>", addr4.Trim().ToUpper());
            }

            sb.AppendFormat(@"<!DOCTYPE html>
                        <html xmlns='http://www.w3.org/1999/xhtml'>
                        <head>
                            <title> Statement </title>
                        </head>
                        <body>
                            
                           <IMG class='displayed' src='https://selfservice.nssa.org.zw//img/newlogo.PNG' alt='NSSA logo' height = '81' width = '170'>
                            <br />

                             <header class='hcenter'>
                                <span class='hcenter'><strong>STATEMENT FOR PERIOD</strong></span><br />
                                <span class='hcenter'><strong>{6} TO  {7}</strong></span><br />
                             </header>

                            <div class='fromto from'>
                                <div class='panel'>BP Number : <strong>{0}</strong></div>
                                <div class='fromtocontent'>
                                    <span><strong>{1}</strong></span>
                                     {2}
                                </div>
                            </div>
                            <div class='fromto to'>
                                <div class='fromtocontent'>
                                    <span>SSR Number : <strong>{3}</strong></span><br />
                                    <span>Industry Code: {4}</span><br />
                                    <span>APWCS Rate: {5}</span>
                                </div>
                            </div>

                            <section class='items'>
                                <!-- your favorite templating/data-binding library would come in handy here to generate these rows dynamically !-->
                                <div class='row'>
                                    <div class='col-2-10 panel'>
                                        <b><small>Transaction Date</small></b>
                                    </div>
                                    <div class='col-2-30 panel'>
                                        <b><small>Transaction Type</small></b>
                                    </div>
                                    <div class='col-2-10 panel'>
                                        <b><small>Reference Number</small></b>
                                    </div>
                                    <div class='col-2-10 panel'>
                                        <b><small>Scheme</small></b>
                                    </div>
                                    <div class='col-2-20 panel'>
                                        <b><small>Amount</small></b>
                                    </div>
                                    <div class='col-2-20 panel'>
                                        <b><small>Running Total</small></b>
                                    </div>
                                </div>", BPN, Company.ToUpper(), companyAdd, SSR.ToUpper(), IndustryCode, string.Concat(Wcifrate, "%"), strDate.ToString("dd/MM/yyyy"), endDate.ToString("dd/MM/yyyy"));
            decimal runningbalance = 0;
            foreach (var trans in Transactions)
            {
                sb.AppendFormat(@"<div class='row'>
                                    <div class='col-1-10'>
                                        <small>{0}</small>
                                    </div>
                                    <div class='col-1-30'>
                                        <small>{1}</small>
                                    </div>
                                    <div class='col-1-10'>
                                        <small>{2}</small>
                                    </div>
                                    <div class='col-1-10'>
                                        <small>{3}</small>
                                    </div>
                                    <div class='col-1-20'>
                                        <small>{4}</small>
                                    </div>
                                    <div class='col-1-20'>
                                        <small>{5}</small>
                                    </div>
                                </div></tr>", trans.TransactionDate.ToString("dd/MM/yyyy"), trans.TransactionType, trans.Reference, trans.Scheme, string.Format("{0:#,##0.00;(#,##0.00);0.00}", trans.Amount), string.Format("{0:#,##0.00;(#,##0.00);0.00}", trans.RunningBalance));
                runningbalance = trans.RunningBalance;
            }
            sb.AppendFormat(@"
                             <div class='row panel'>
                                    <div class='col-1-10'>
                                        <small>{0}</small>
                                    </div>
                                   <div class='col-1-30'>
                                        <small>Balance c/d</small>
                                   </div>
                                   <div class='col-1-10'>

                                   </div>
                                   <div class='col-1-10'>
                                    
                                   </div>
                                   <div class='col-1-20'>
                                        
                                    </div>
                                    <div class='col-1-20'>
                                       <b><small>{1}</small></b>
                                    </div>
                              </div>
                            </ section>
                        </body>
                        </html>", endDate.ToString("dd/MM/yyyy"), string.Format("{0:#,##0.00;(#,##0.00);0.00}", runningbalance));
            return sb.ToString();
        }

    }
}
