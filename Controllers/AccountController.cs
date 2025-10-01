using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Portal.AppClasses;
using Portal.Areas.Identity.Data;
using Portal.Contributions.Dtos;
using Portal.Models;
using Portal.SelectLists.Models;
using Portal.SelectLists.Services.Find;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.GetBaseCurrency;

namespace Portal.Controllers
{
    [Authorize(Roles = "Administrator,User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class AccountController : Controller
    {
        private Employer _employer = new();
        private readonly IConverter _converter;
        private List<Account> _accounts = new();
        private readonly AppDbContext _appDbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFindSelectListService _findSelectListService;
        private readonly IGetBaseCurrencyService _getBaseCurrencyService;

        public AccountController(
            IConverter converter,
            AppDbContext appDbContext,
            IHttpContextAccessor httpContextAccessor,
            UserManager<ApplicationUser> userManager,
            IFindSelectListService findSelectListService,
            IGetBaseCurrencyService getBaseCurrencyService)
        {
            _converter = converter;
            _userManager = userManager;
            _appDbContext = appDbContext;
            _httpContextAccessor = httpContextAccessor;
            _findSelectListService = findSelectListService;
            _getBaseCurrencyService = getBaseCurrencyService;
        }

        [HttpGet]
        public IActionResult Pay()
        {
            return View();
        }

        public async Task<IActionResult> Index()
        {
            List<Currency> activeCurrencies = await _findSelectListService.GetActiveCurrencies();
            ViewBag.currencySelectList =
                new SelectList(activeCurrencies, "CurrencyName", "CurrencyName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GenerateStatementUsdBilling(AccountInputModel accountInputModel)
        {
            string baseCurrency = await _getBaseCurrencyService.GetBaseCurrency();

            if (ModelState.IsValid)
            {
                string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;
                Entities entities = new(_appDbContext, _httpContextAccessor);
                _employer = entities.EmployerDetails(ssrNumber);
                const string scheme = "POBS";

                string endDateString = "Dec 31, " + accountInputModel.Year;
                accountInputModel.EndDate = DateTime.Parse(endDateString);

                string startDateString = "Jan 1, " + accountInputModel.Year;
                accountInputModel.StartDate = DateTime.Parse(startDateString);

                string endDate = accountInputModel.EndDate.ToString("yyyyMMdd");
                string startDate = accountInputModel.StartDate.ToString("yyyyMMdd");

                string sqlQueryString = "EXEC [Bill].[uspSelectEmployerStatementForPrintingOtherCurrency]" +
                                        $" @startDate = {startDate}, " +
                                        $" @endDate = {endDate}, " +
                                        $" @bpNumber = {_employer.BusinessPartnerNumber}, " +
                                        $" @SchemeType = {scheme}, " +
                                        $" @FromCurrency = {baseCurrency}," +
                                        $" @ToCurrency = {accountInputModel.EmployerStatementCurrency}";

                _accounts = _appDbContext.Accounts.FromSqlRaw(sqlQueryString).ToList();

                if (_accounts.Count > 0)
                {
                    GlobalSettings globalSettings = new()
                    {
                        ColorMode = ColorMode.Color,
                        Orientation = Orientation.Portrait,
                        PaperSize = PaperKind.A4,
                        Margins = new MarginSettings { Top = 20, Bottom = 20 },
                        DocumentTitle = "NSSA Account Statement for " + ssrNumber + " PDF"
                    };

                    ObjectSettings objectSettings = new()
                    {
                        PagesCount = true,
                        HtmlContent = GetHtmlString(new CreateHtmlStringDto
                        {
                            Accounts = _accounts,
                            Company = _employer.TradeName,
                            WcifRate = _employer.WCIFRate,
                            SsrNumber = _employer.SSRNumber,
                            AddressOne = _employer.Address1,
                            AddressTwo = _employer.Address2,
                            AddressFour = _employer.Address4,
                            AddressThree = _employer.Address3,
                            EndDate = accountInputModel.EndDate,
                            IndustryCode = _employer.IndustryName,
                            StartDate = accountInputModel.StartDate,
                            BusinessPartnerNumber = _employer.BusinessPartnerNumber
                        }),
                        /*
                         * _accounts, _employer.BusinessPartnerNumber, ssrNumber,
                            _employer.TradeName, _employer.Address1, _employer.Address2, _employer.Address3,
                            _employer.Address4, accountInputModel.StartDate, accountInputModel.EndDate,
                            _employer.IndustryName, _employer.WCIFRate
                         */
                        WebSettings =
                        {
                            DefaultEncoding = "utf-8",
                            UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "ReportCSS",
                                "AccountStatement.css")
                        },
                        HeaderSettings = { FontName = "Courier New", FontSize = 9, Line = false },
                        FooterSettings =
                        {
                            FontName = "Courier New", FontSize = 9, Line = false,
                            Left = "Generated on :" + DateTime.Now, Right = "Page [page] of [toPage]"
                        }
                    };

                    HtmlToPdfDocument htmlToPdfDocument = new()
                    {
                        GlobalSettings = globalSettings,
                        Objects = { objectSettings }
                    };

                    return File(_converter.Convert(htmlToPdfDocument), "application/pdf");
                }

                ModelState.AddModelError("", "No records to show");
                return View("Index");
            }

            return View("Index", accountInputModel);
        }

        [HttpPost]
        public IActionResult GenerateStatement(AccountInputModel accountInputModel)
        {
            if (!ModelState.IsValid)
                return View("Index", accountInputModel);

            int isEndDateLessThanToday = DateTime.Compare(accountInputModel.EndDate, DateTime.Now);
            int isStartDateLessThanToday = DateTime.Compare(accountInputModel.StartDate, DateTime.Now);
            int isEndDateGreaterThanStartDate = DateTime.Compare(accountInputModel.EndDate, accountInputModel.StartDate);

            if (isEndDateGreaterThanStartDate < 0)
            {
                ModelState.AddModelError("", "End date cannot be less than Start date.");
                return View("Index");
            }

            if (isEndDateLessThanToday > 0)
            {
                ModelState.AddModelError("", "End date cannot be greater than today's date.");
                return View("Index");
            }

            if (isStartDateLessThanToday > 0)
            {
                ModelState.AddModelError("", "Start date greater be less than today's date.");
                return View("Index");
            }

            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;
            Entities entities = new(_appDbContext, _httpContextAccessor);

            _employer = entities.EmployerDetails(ssrNumber);
            const string scheme = "POBS";

            string fStartDate = accountInputModel.StartDate.ToString("yyyyMMdd");
            string fEndDate = accountInputModel.EndDate.ToString("yyyyMMdd");

            string sqlQuery =
                $"EXEC [Bill].[SelectEmployerStatementForPrinting] @startDate = {fStartDate}, @endDate = {fEndDate}, " +
                $" @bpNumber = {_employer.BusinessPartnerNumber}, @SchemeType = {scheme}";

            _accounts = _appDbContext.Accounts.FromSqlRaw(sqlQuery).ToList();
            if (_accounts.Count > 0)
            {
                GlobalSettings globalSettings = new()
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 20, Bottom = 20 },
                    DocumentTitle = "NSSA Account Statement for " + ssrNumber + " PDF"
                };
                /*
                 * _accounts, _employer.BusinessPartnerNumber, ssrNumber,
                        _employer.TradeName, _employer.Address1, _employer.Address2, _employer.Address3,
                        _employer.Address4, model.StartDate, model.EndDate, _employer.IndustryName,
                        _employer.WCIFRate
                 */

                ObjectSettings objectSettings = new()
                {
                    PagesCount = true,
                    HtmlContent = GetHtmlString(new CreateHtmlStringDto
                    {
                        Accounts = _accounts,
                        Company = _employer.TradeName,
                        WcifRate = _employer.WCIFRate,
                        SsrNumber = _employer.SSRNumber,
                        AddressOne = _employer.Address1,
                        AddressTwo = _employer.Address2,
                        AddressFour = _employer.Address4,
                        AddressThree = _employer.Address3,
                        EndDate = accountInputModel.EndDate,
                        IndustryCode = _employer.IndustryName,
                        StartDate = accountInputModel.StartDate,
                        BusinessPartnerNumber = _employer.BusinessPartnerNumber
                    }),
                    WebSettings =
                    {
                        DefaultEncoding = "utf-8",
                        UserStyleSheet = 
                            Path.Combine(Directory.GetCurrentDirectory(), "ReportCSS", "AccountStatement.css")
                    },
                    HeaderSettings = { FontName = "Courier New", FontSize = 9, Line = false },
                    FooterSettings =
                    {
                        FontName = "Courier New", FontSize = 9, Line = false,
                        Left = "Generated on :" + DateTime.Now, Right = "Page [page] of [toPage]"
                    }
                };

                HtmlToPdfDocument htmlToPdfDocument = new()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                return File(_converter.Convert(htmlToPdfDocument), "application/pdf");
            }

            ModelState.AddModelError("", "No records to show");
            return View("Index");
        }

        private static string GetHtmlString(CreateHtmlStringDto createHtmlString)
        {
            {
                StringBuilder stringBuilder = new();
                StringBuilder companyAddress = new();
                if (createHtmlString.AddressOne.Length != 0)
                    companyAddress.AppendFormat(@"<br /><span>{0}</span>",
                        createHtmlString.AddressOne.Trim().ToUpper());
                if (createHtmlString.AddressTwo.Length != 0)
                    companyAddress.AppendFormat(@"<br /><span>{0}</span>",
                        createHtmlString.AddressTwo.Trim().ToUpper());
                if (createHtmlString.AddressThree.Length != 0)
                    companyAddress.AppendFormat(@"<br /><span>{0}</span>",
                        createHtmlString.AddressThree.Trim().ToUpper());
                if (createHtmlString.AddressFour.Length != 0)
                    companyAddress.AppendFormat(@"<br /><span>{0}</span>",
                        createHtmlString.AddressFour.Trim().ToUpper());

                stringBuilder.AppendFormat(@"<!DOCTYPE html>
                        <html xmlns='http://www.w3.org/1999/xhtml'>
                        <head>
                            <title> Statement </title>
                        </head>
                        <body>
                            
                           <IMG class='displayed' src='https://selfservice.nssa.org.zw/img/newlogo.PNG' alt='NSSA logo' height = '81' width = '170'>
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
                                </div>", createHtmlString.BusinessPartnerNumber, createHtmlString.Company.ToUpper(),
                    companyAddress, createHtmlString.SsrNumber.ToUpper(), createHtmlString.IndustryCode,
                    string.Concat(createHtmlString.WcifRate, "%"), createHtmlString.StartDate.ToString("dd/MM/yyyy"),
                    createHtmlString.EndDate.ToString("dd/MM/yyyy"));
                decimal runningBalance = 0;
                foreach (Account account in createHtmlString.Accounts)
                {
                    stringBuilder.AppendFormat(@"<div class='row'>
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
                                </div></tr>", account.Transaction_Date.ToString("dd/MM/yyyy"), account.Transaction_Type,
                        account.Reference, account.Scheme,
                        string.Format("{0:#,##0.00;(#,##0.00);0.00}", account.Amount),
                        string.Format("{0:#,##0.00;(#,##0.00);0.00}", account.RunningBalance));
                    runningBalance = account.RunningBalance;
                }

                stringBuilder.AppendFormat(@"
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
                        </html>", createHtmlString.EndDate.ToString("dd/MM/yyyy"),
                    string.Format("{0:#,##0.00;(#,##0.00);0.00}", runningBalance));
                return stringBuilder.ToString();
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
        }
    }
}