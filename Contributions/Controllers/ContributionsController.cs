using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ExcelDataReader;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
//using Microsoft.VisualStudio.Web.CodeGeneration.Contracts.Messaging;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Portal.AppClasses;
using Portal.Areas.Identity.Data;
using Portal.Contributions.Dtos;
using Portal.Contributions.Models;
using Portal.Contributions.Services.Find;
using Portal.Contributions.Services.Save;
using Portal.Convertors;
using Portal.Services.SendEmails;
using Portal.EmployerDetails.Models;
using Portal.EmployerDetails.Services.Find;
using Portal.EmployerInspection.Dtos;
using Portal.EventLog.Services;
using Portal.Notifications.Dtos;
using Portal.Notifications.Services.Save;
using Portal.SelectLists.Models;
using Portal.SelectLists.Services.Find;
using Portal.Services.SendSms;
using Portal.Services.SendSms.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.GetMaximumInsurableEarnings;
using Portal.Services.GetMaximumInsurableEarnings.Dtos;
using static Portal.Contributions.Dtos.ContributionStatics;

namespace Portal.Contributions.Controllers
{
    [Authorize(Roles = "Administrator,User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ContributionsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogService _logService;
        private readonly IFindSelectListService _findSelectListService;
        private readonly IFindContributionsUploadStatisticsService _findContributionsUploadStatisticsService;
        private readonly IFindSchemeRatesService _findSchemeRatesService;
        private readonly IPeriodToDateConvertor _periodToDateConvertor;
        private readonly IFindContributionsReportService _findContributionsReportService;
        private readonly IFindPeriodDeclarationService _findPeriodDeclarationService;
        private readonly IFindEmployerServices _findEmployeeService;
        private readonly ISavePeriodDeclarationsService _savePeriodDeclarationsService;
        private readonly IFindContributionsService _findContributionsService;
        private readonly IValidateContributionsService _validateContributionsService;
        private readonly ISaveContributionsService _saveContributionsService;
        private readonly IFindContributionRatesService _findContributionRatesService;
        private IFindScheduleOfInsurableEarningsService _findScheduleOfInsurable;
        private readonly ISendSmsService _sendSmsService;
        private readonly ISendEmailService _sendEmailService;
        private readonly ISaveNotificationService _saveNotificationService;
        private readonly IGetMaximumInsurableEarningsService _getMaximumInsurableEarnings;

        public ContributionsController(AppDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env,
            IHttpContextAccessor httpContextAccessor,
            ILogService logService,
            IFindSelectListService findSelectListService,
            IPeriodToDateConvertor periodToDateConvertor,
            IFindContributionsUploadStatisticsService findContributionsUploadStatisticsService,
            IFindSchemeRatesService findSchemeRatesService,
            IFindContributionsReportService findContributionsReportService,
            IFindPeriodDeclarationService findPeriodDeclarationService,
            IFindEmployerServices findEmployeeService,
            ISavePeriodDeclarationsService savePeriodDeclarationsService,
            IFindContributionsService findContributionsService,
            IValidateContributionsService validateContributionsService,
            ISaveContributionsService saveContributionsService,
            IFindContributionRatesService findContributionRatesService,
            IFindScheduleOfInsurableEarningsService findScheduleOfInsurable,
            ISendSmsService sendSmsService,
            ISendEmailService sendEmailService,
            ISaveNotificationService saveNotificationService, IGetMaximumInsurableEarningsService getMaximumInsurableEarnings)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
            _logService = logService;
            _findSelectListService = findSelectListService;
            _periodToDateConvertor = periodToDateConvertor;
            _findContributionsUploadStatisticsService = findContributionsUploadStatisticsService;
            _findSchemeRatesService = findSchemeRatesService;
            _findContributionsReportService = findContributionsReportService;
            _findPeriodDeclarationService = findPeriodDeclarationService;
            _findEmployeeService = findEmployeeService;
            _savePeriodDeclarationsService = savePeriodDeclarationsService;
            _findContributionsService = findContributionsService;
            _validateContributionsService = validateContributionsService;
            _saveContributionsService = saveContributionsService;
            _findContributionRatesService = findContributionRatesService;
            _findScheduleOfInsurable = findScheduleOfInsurable;
            _httpContextAccessor = httpContextAccessor;
            _sendSmsService = sendSmsService;
            _sendEmailService = sendEmailService;
            _saveNotificationService = saveNotificationService;
            _getMaximumInsurableEarnings = getMaximumInsurableEarnings;
        }
        public IActionResult Index()
        {
            return View();
        }

        List<Contribution> contrib = new List<Contribution>();
        [HttpPost]

        public IActionResult GetContributions(string hasHdr, string searchPhrase, int startPeriod, int endPeriod)
        {
            string SSR = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;

            string sql = "Select SsrNumber, SSNNumber, NationalID, Surname, Firstname, Period " +
                         " ,StartDate, EndDate, NPSInsEarning, NPSContrib" +
                         " , ActualInsEarning, InsEarningVariance, ActualContri , NPSContribVariance, BPNumber " +
                         " ,BirthDate, CapturedBy, DateCaptured FROM NPD.REG.vwContributions where SsrNumber = '" + SSR + "' ";


            if (searchPhrase != null)
            {
                if (hasHdr.Equals("SSN") && searchPhrase.Length > 3)
                {
                    sql += " And SSNNumber = '" + searchPhrase + "'  ";
                }

                if (hasHdr.Equals("BPN") && searchPhrase.Length > 3)
                {
                    sql += " And BPNumber = '" + searchPhrase + "'  ";
                }
            }
            if (startPeriod.ToString().Length == 4 && endPeriod.ToString().Length == 4)
            {
                sql += " and Period between '" + startPeriod + "' and '" + endPeriod + "' ";
            }

            if (startPeriod.ToString().Length == 4 && endPeriod.ToString().Length != 4)
            {
                sql += " and Period between '" + startPeriod + "' and '" + startPeriod + "' ";
            }

            if (startPeriod.ToString().Length != 4 && endPeriod.ToString().Length == 4)
            {
                sql += " and Period between '" + endPeriod + "' and '" + endPeriod + "' ";
            }

            sql += " order by period desc";


            contrib = _context.Contributions.FromSqlRaw<Contribution>(sql)
                .ToList();

            return View("Contributions", contrib);
        }
        public IActionResult Contribution()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetContributionUploadStatistic()
        {
            try
            {
                string SSR = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
                List<AnnualContributionStatistic> statistic = await _findContributionsUploadStatisticsService.GetAnnualContributionStatistic(SSR, DateTime.Today.Year.ToString());

                string[] MonthNames = statistic.Select(m => m.MonthName).ToArray();
                int[] declaredContributions = statistic.Select(m => m.DeclaredContributions).ToArray();
                int[] uploadedContrbutions = statistic.Select(m => m.UploadedContributions).ToArray();

                List<Dataset> datasets = new();

                Dataset declaredContributionsDataset = new()
                {
                    label = "Declared Contributions",
                    backgroundColor = "rgba(60,141,188,0.9)",
                    borderColor = "rgba(60,141,188,0.8)",
                    pointRadius = false,
                    pointColor = "#3b8bba",
                    pointStrokeColor = "rgba(60,141,188,1)",
                    pointHighlightFill = "#fff",
                    pointHighlightStroke = "rgba(60,141,188,1)",
                    data = declaredContributions,
                };
                datasets.Add(declaredContributionsDataset);

                Dataset uploadedContributionsDataset = new()
                {
                    label = "Uploaded Contributions",
                    backgroundColor = "rgba(210, 214, 222, 1)",
                    borderColor = "rgba(210, 214, 222, 1)",
                    pointRadius = false,
                    pointColor = "rgba(210, 214, 222, 1)",
                    pointStrokeColor = "#c1c7d1",
                    pointHighlightFill = "#fff",
                    pointHighlightStroke = "rgba(220,220,220,1)",
                    data = uploadedContrbutions
                };
                datasets.Add(uploadedContributionsDataset);

                Rootobject rootobject = new();
                rootobject.labels = MonthNames;
                rootobject.datasets = datasets.ToArray();

                return Json(rootobject);
            }
            catch (Exception)
            {
                return null;
            }
        }

        [HttpGet]
        public async Task<IActionResult> Calculator()
        {
            List<Currency> currencies = await _findSelectListService.GetActiveCurrencies();
            ViewBag.currency = new SelectList(currencies, "CurrencyName", "CurrencyName");
            
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Calculators()
        {
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> Calculator(string period, string currency)
        {
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.UserName;

            DateTime periodDate = _periodToDateConvertor.ConvertToDate(period, "start");
            
            PeriodDeclarationResponseDto periodDeclarationResponseDto = 
                await _findPeriodDeclarationService.GetPeriodDeclarationsAsync(ssrNumber, currency, periodDate);

            SchemesRatesResponseDto response = await _findSchemeRatesService.GetSchemeRatesAsync(ssrNumber, period);
            
            ViewData["TotalInsurableEarningsPobs"] = periodDeclarationResponseDto.contributionsHeader.TotalInsurableEarningsPobs;
            ViewData["TotalInsurableEarningAPWCS"] = periodDeclarationResponseDto.contributionsHeader.TotalInsurableEarningsApwcs;

            if (response.IsSuccessful)
            {
                return PartialView("_Calculators", response.schemesRates);
            }
            else
            {
                return RedirectToAction("Calculator");
            }
        }
        // public async Task<IActionResult> Calculator(string period)
        // {
        //     string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber;
        //     string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.UserName;
        //
        //     DateTime periodDate = _periodToDateConvertor.ConvertToDate(period, "start");
        //     PeriodDeclarationResponseDto response1 = await _findPeriodDeclarationService.GetPeriodDeclarationsAsync(ssrNumber, periodDate);
        //
        //     SchemesRatesResponseDto response = await _findSchemeRatesService.GetSchemeRatesAsync(ssrNumber, period);
        //
        //
        //     ViewData["TotalInsurableEarningsPobs"] = response1.contributionsHeader.TotalInsurableEarningsPobs;
        //     ViewData["TotalInsurableEarningAPWCS"] = response1.contributionsHeader.TotalInsurableEarningsAPWCS;
        //
        //     if (response.IsSuccessful)
        //     {
        //         return PartialView("_Calculators", response.schemesRates);
        //     }
        //     else
        //     {
        //         return RedirectToAction("Calculator");
        //     }
        // }

        [HttpGet]
        [AllowAnonymous]
        [EnableCors("MyPolicy")]
        public async Task<JsonResult> ScheduleOfInsurableEarningsAsync()
        {
            List<ContributionSchedule> contributionSchedule = await _findScheduleOfInsurable.GetScheduleOfInsurableEarnings();
            return Json(contributionSchedule);

        }

        /// <summary>
        /// Returns list of branches for selected bank
        /// </summary>
        /// <param name="period"></param>
        /// <param name="ssrNumber"></param>
        /// <returns>Returns BankBranch</returns>

        [HttpGet]
        [AllowAnonymous]
        [EnableCors("MyPolicy")]
        public async Task<JsonResult> CalculatorJson(string period, string ssrNumber)
        {
            string formattedPeriod = string.Concat(period.Substring(0, 3), " ", period.Substring(3, 4));
            DateTime periodDate = _periodToDateConvertor.ConvertToDate(formattedPeriod, "start");
            SchemesRatesResponseDto response = await _findSchemeRatesService.GetSchemeRatesAsync(ssrNumber, formattedPeriod);
            return Json(response);
        }


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Calculators(string period, string ssrNumber)
        {
            try
            {

                //string formattedPeriod = string.Concat(period.Substring(0, 3), " ", period.Substring(3, 5));
                SchemesRatesResponseDto response = await _findSchemeRatesService.GetSchemeRatesAsync(ssrNumber, period);



                ViewData["TotalInsurableEarningsPobs"] = 0;
                ViewData["TotalInsurableEarningAPWCS"] = 0;

                if (response.IsSuccessful)
                {
                    return PartialView("_Calculators", response.schemesRates);
                }
                else
                {
                    return PartialView("_Calculators", null);
                }
            }
            catch (Exception)
            {
                return PartialView("_Calculators", null);
            }
        }


        [HttpGet]
        [AllowAnonymous]
        [EnableCors("MyPolicy")]
        public async Task<IActionResult> CalculatorHml(string period, string ssrNumber)
        {
            try
            {
                string formattedPeriod = string.Concat(period.Substring(0, 3), " ", period.Substring(3, 4));
                DateTime periodDate = _periodToDateConvertor.ConvertToDate(formattedPeriod, "start");
                //PeriodDeclarationResponseDto response1 = await _findPeriodDeclarationService.GetPeriodDeclarationsAsync(ssrNumber, periodDate);

                SchemesRatesResponseDto response = await _findSchemeRatesService.GetSchemeRatesAsync(ssrNumber, formattedPeriod);


                ViewData["TotalInsurableEarningsPobs"] = 0;
                ViewData["TotalInsurableEarningAPWCS"] = 0;

                if (response.IsSuccessful)
                {
                    return PartialView("_Calculators", response.schemesRates);
                }
                else
                {
                    return PartialView("_Calculators", null);
                }
            }
            catch (Exception)
            {
                return PartialView("_Calculators", null);
            }
        }

        [HttpGet]
        public IActionResult ReportRequest()
        {
            return View();
        }
        //jun2022

        [HttpGet]
        [AllowAnonymous]
        public async Task<decimal> GetRate(string currencyCode, string period)
        {
            DateTime startDateOfPeriod = _periodToDateConvertor.ConvertToDate(period, "start");
            string currentPeriod = DateTime.Today.ToString("MMM") + " " + DateTime.Today.Year.ToString();
            if (period.Equals(currentPeriod))
            {
                startDateOfPeriod = DateTime.Today;
            }
            else
            {
                startDateOfPeriod = _periodToDateConvertor.ConvertToDate(period, "start"); ;
            }
            decimal rate = Math.Round(await _findContributionRatesService.GetRate(currencyCode, startDateOfPeriod), 6);
            return rate;
        }

        [HttpPost]
        public async Task<IActionResult> GetReportAsync(ContributionReportRequestDto requestDto)
        {
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;
            
            string filterPhrase = NullToString(requestDto.FilterPhrase);
            
            _logService.LoadUser(currentUser, ssrNumber);
            
            InspectionRequest inspectionRequest = new()
            {
                StartDate = _periodToDateConvertor.ConvertToDate(requestDto.From, "start"),
                EndDate = _periodToDateConvertor.ConvertToDate(requestDto.To, "end")
            };
            if (inspectionRequest.StartDate == new DateTime(1900, 12, 31))
                ModelState.AddModelError("From", "Invalid Starting period.");
            if (inspectionRequest.EndDate == new DateTime(1900, 12, 31))
                ModelState.AddModelError("To", "Invalid Ending period.");
            if (inspectionRequest.StartDate > inspectionRequest.EndDate)
                ModelState.AddModelError("To", "Starting period cannot be greater than Ending period.");
            
            if (requestDto.Criteria.ToUpper().Equals("ALL") == false && filterPhrase.Length < 1)
            {
                ModelState.AddModelError("FilterPhrase", $"{requestDto.Criteria.ToUpper()} is required.");
            }
            
            Regex validBpNumber = new Regex(@"^\d{9}$");
            Regex validSsNumber = new Regex(@"^([0-9]{7})([A-Z-a-z]{1})$");
            
            switch (requestDto.Criteria.ToUpper())
            {
                case "SSN" when validSsNumber.IsMatch(filterPhrase) == false:
                    ModelState.AddModelError("FilterPhrase", "Invalid Social Security Number format.");
                    break;
                case "BPN" when validBpNumber.IsMatch(filterPhrase) == false:
                    ModelState.AddModelError("FilterPhrase", "Invalid Business Partner Number format.");
                    break;
            }


            if (ModelState.IsValid)
            {
                ContributionReportResponseDto responseDto = await _findContributionsReportService.
                    GetContributionsAsync(ssrNumber, requestDto.Criteria, requestDto.FilterPhrase, inspectionRequest.StartDate,
                        inspectionRequest.EndDate);
                if (responseDto.IsSuccessful)
                {
                    if (responseDto.Contributions is not null && responseDto.Contributions.Any())
                        return View("Contributions", responseDto.Contributions);
                    else
                    {
                        //ViewBag.ErrorMessage = responseDto.Message;
                        //return View("NoRecords");
                        return View("Contributions", responseDto.Contributions);
                    }
                }
                if (!responseDto.IsSuccessful)
                {
                    ViewBag.ErrorMessage = responseDto.Message;
                    return View("Errors");
                }
            }
            return View("ReportRequest", requestDto);
        }

        [HttpPost]
        public async Task<JsonResult> Excel([FromBody] TemplateRequestDto templateRequestDto)
        {
            try 
            {
                string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;
                const string endDate = "31/12/9999";

                string z = DateTime.Now.ToString("MMM yyyy");
                DateTime periodDate = _periodToDateConvertor.ConvertToDate(DateTime.Now.ToString("MMM yyyy"), "end");
                if (templateRequestDto.SelectPeriod.Length > 0)
                {
                    periodDate = _periodToDateConvertor.ConvertToDate(templateRequestDto.SelectPeriod, "end");
                }
                string cy = periodDate.Year.ToString();
                string currentYear = cy.Substring(cy.Length - 2);
                string currentMonth = periodDate.ToString("MM");
                string period = currentYear + currentMonth;
                string NPSInsurableEarnings = "0.00";
                string NPSContributions = "0.00";
                string BasicWCIF = "0.00";
                string ActualInsurableEarnings = "0.00";

                string sWebRootFolder = $"{_env.WebRootPath}\\UploadFiles\\";
                string sFileName = @"Template " + ssrNumber + "-" + DateTime.Now.ToString("ddMMyyyyHHmmss") + ".xlsx";
                //string sFileName = @"Template.xlsx";
                string URL = string.Format("{0}://{1}/{2}", Request.Scheme, Request.Host, sFileName);
                FileInfo file = new FileInfo($"{_env.WebRootPath}\\UploadFiles\\{sFileName}");
                var memory = new MemoryStream();
                using (var fs = new FileStream($"{_env.WebRootPath}\\UploadFiles\\{sFileName}", FileMode.Create, FileAccess.Write))
                {
                    IWorkbook workbook;
                    workbook = new XSSFWorkbook();
                    ISheet excelSheet = workbook.CreateSheet("employee");
                    IRow row = excelSheet.CreateRow(0);

                    row.CreateCell(0).SetCellValue("SsrNumber");
                    row.CreateCell(1).SetCellValue("WorksNumber");
                    row.CreateCell(2).SetCellValue("SSNNumber");
                    row.CreateCell(3).SetCellValue("NationalIDNumber");
                    row.CreateCell(4).SetCellValue("Period");
                    row.CreateCell(5).SetCellValue("BirthDate");
                    row.CreateCell(6).SetCellValue("Surname");
                    row.CreateCell(7).SetCellValue("Firstname");
                    row.CreateCell(8).SetCellValue("StartDate");
                    row.CreateCell(9).SetCellValue("EndDate");
                    row.CreateCell(10).SetCellValue("POBSInsurableEarnings");
                    row.CreateCell(11).SetCellValue("POBSContributions");
                    row.CreateCell(12).SetCellValue("BasicAPWCS");
                    row.CreateCell(13).SetCellValue("ActualInsurableEarnings");

                    List<ContributionTamplateDto> employees = await _context.contributionTamplateDtos.FromSqlRaw<ContributionTamplateDto>("set dateformat dmy; EXEC [P4Portal].[uspGetActiveEmployeesBySSRAndDate] @SsrNumber = {0}, @Date = {1}", ssrNumber, periodDate.ToString("dd/MM/yyyy"))
                        .ToListAsync();

                    int currentRow = 0;

                    foreach (var employee in employees)
                    {
                        currentRow += 1;
                        row = excelSheet.CreateRow(currentRow);
                        row.CreateCell(0).SetCellValue(ssrNumber);
                        row.CreateCell(1).SetCellValue(employee.WorksNumber);
                        row.CreateCell(2).SetCellValue(employee.SSNNumber);
                        row.CreateCell(3).SetCellValue(employee.IdNumber);
                        row.CreateCell(4).SetCellValue(period);
                        row.CreateCell(5).SetCellValue(employee.BirthDate);
                        row.CreateCell(6).SetCellValue(employee.Surname);
                        row.CreateCell(7).SetCellValue(employee.Firstname);
                        row.CreateCell(8).SetCellValue(employee.Fromdate);
                        row.CreateCell(9).SetCellValue(endDate);
                        row.CreateCell(10).SetCellValue(NPSInsurableEarnings);
                        row.CreateCell(11).SetCellValue(NPSContributions);
                        row.CreateCell(12).SetCellValue(BasicWCIF);
                        row.CreateCell(13).SetCellValue(ActualInsurableEarnings);
                    }

                    workbook.Write(fs);
                }
                using (var stream = new FileStream($"{_env.WebRootPath}\\UploadFiles\\{sFileName}", FileMode.Open))
                {
                    await stream.CopyToAsync(memory);
                }

                memory.Position = 0;
                return Json(new { fileName = sFileName, errorMessage = "" });
            }catch(Exception exception)
            {
                return Json(new { fileName = "", errorMessage = exception.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult> Download(string file)
        {
            string filePath = $"{_env.WebRootPath}\\UploadFiles\\{file}";
            string fileName = file;
            byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            System.IO.File.Delete(filePath);
            return File(fileBytes, "application/vnd.ms-excel", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> Declaration()
        {
            TempData["File"] = null;
            ViewData["ErrorReg"] = "";

            List<Currency> currencies = await _findSelectListService.GetActiveAndInactiveCurrencies();
            ViewBag.currency = new SelectList(currencies, "CurrencyName", "CurrencyName");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeclarationCheckAsync(string period, string currency)  
        {
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;
            DateTime commencementDate = DateTime.Now;
            
            _httpContextAccessor.HttpContext?.Session.SetString("declarationCurrency", currency);
            
            CurrentEmployer currentEmployer = await _findEmployeeService.GetCurrentEmployerDetails(ssrNumber.ToUpper());
            
            if (currentEmployer is not null) 
                commencementDate = currentEmployer.CommencementDate;
            _logService.LoadUser(currentUser, ssrNumber);
            DateTime periodDate = _periodToDateConvertor.ConvertToDate(period, "start");
            
            bool isRegistrationDateAfterNleDate = await _findEmployeeService.IsRegistrationDateAfterNLEDate(currentEmployer.BusinessPartnerNumber, periodDate);

            if (isRegistrationDateAfterNleDate ==  false)
            {
                ViewData["ErrorReg"] = "Period falls on dates when Employer was not active";
                return PartialView("_DeclarationPartial");
            }

            SubmittedPreviousContributionDto submittedPreviousContributionDto = 
                await _findContributionsService
                    .HasSubmittedPreviousContributionsAsync(periodDate.ToString("yyMM"), ssrNumber, commencementDate);

            List<Currency> currencies = await _findSelectListService.GetActiveCurrencies();
            
            if (!submittedPreviousContributionDto.IsValidated.ToUpper().Equals("Y"))
            {
                ViewBag.currency = new SelectList(currencies, "CurrencyName", "CurrencyName");
                ViewData["ErrorReg"] = submittedPreviousContributionDto.ErrorMessage;
                return PartialView("_DeclarationPartial");
            }
            
            PeriodDeclarationResponseDto periodDeclarationResponseDto = 
                await _findPeriodDeclarationService.GetPeriodDeclarationsAsync(ssrNumber, currency, periodDate);
            
            if (!periodDeclarationResponseDto.IsSuccessful)
            {
                ViewBag.currency = new SelectList(currencies, "CurrencyName", "CurrencyName");
                ViewData["ErrorReg"] = periodDeclarationResponseDto.Message;
                return PartialView("_DeclarationPartial");
            }
            else
            {
                periodDeclarationResponseDto.contributionsHeader.Period = period;
                decimal contributionsHeaderContributionsConversionRate = 
                    periodDeclarationResponseDto.contributionsHeader.ContributionsConversionRate;
                string contributionsHeaderCurrency = periodDeclarationResponseDto.contributionsHeader.Currency;

                if (contributionsHeaderCurrency is not null && contributionsHeaderContributionsConversionRate <= 0)
                {
                    periodDeclarationResponseDto.contributionsHeader.ContributionsConversionRate = 
                        await _findContributionRatesService
                            .GetRate(contributionsHeaderCurrency, periodDate);
                }

                periodDeclarationResponseDto.contributionsHeader.ContributionsConversionRate =
                    Math.Round(contributionsHeaderContributionsConversionRate, 6);
                
                ViewBag.currency = new SelectList(currencies, "CurrencyName", "CurrencyName", contributionsHeaderCurrency);
                ViewData["ErrorReg"] = periodDeclarationResponseDto.Message;
                return PartialView("_DeclarationPartial", periodDeclarationResponseDto.contributionsHeader);
            }
        }

        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public async Task<IActionResult> DeclarationCheckAsync(string period)
        // {
        //     string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber;
        //     string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber;
        //     DateTime commencementDate = DateTime.Now;
        //     CurrentEmployer currentEmployer = await _findEmployeeService.GetCurrentEmployerDetails(_userManager.GetUserAsync(HttpContext.User).Result.SsrNumber.ToUpper());
        //     if (currentEmployer is not null) commencementDate = currentEmployer.CommencementDate;
        //     _logService.LoadUser(currentUser, ssrNumber);
        //     DateTime periodDate = _periodToDateConvertor.ConvertToDate(period, "start");
        //     bool isRegistrationDateAfterNLEDate = await _findEmployeeService.IsRegistrationDateAfterNLEDate(currentEmployer.BusinessPartnerNumber, periodDate);
        //
        //     if (isRegistrationDateAfterNLEDate ==  false)
        //     {
        //         ViewData["ErrorReg"] = "Period falls on dates when Employer was not active";
        //         return PartialView("_DeclarationPartial");
        //     }
        //
        //     SubmittedPreviousContributionDto submittedPreviousContributionDto = await _findContributionsService.HasSubmittedPreviousContributionsAsync(periodDate.ToString("yyMM"), ssrNumber, commencementDate);
        //     if (!submittedPreviousContributionDto.IsValidated.ToUpper().Equals("Y"))
        //     {
        //         ViewBag.currency = new SelectList(await _findSelectListService.GetActiveCurrencies(), "CurrencyName", "CurrencyName");
        //         ViewData["ErrorReg"] = submittedPreviousContributionDto.ErrorMessage;
        //         return PartialView("_DeclarationPartial");
        //     }
        //     PeriodDeclarationResponseDto response = await _findPeriodDeclarationService.GetPeriodDeclarationsAsync(ssrNumber, periodDate);
        //     if (!response.IsSuccessful)
        //     {
        //         ViewBag.currency = new SelectList(await _findSelectListService.GetActiveCurrencies(), "CurrencyName", "CurrencyName");
        //         ViewData["ErrorReg"] = response.Message;
        //         return PartialView("_DeclarationPartial");
        //     }
        //     else
        //     {
        //         response.contributionsHeader.Period = period;
        //         if (response.contributionsHeader.Currency is not null && response.contributionsHeader.ContributionsConversionRate <= 0)
        //         {
        //             response.contributionsHeader.ContributionsConversionRate = await _findContributionRatesService.GetRate(response.contributionsHeader.Currency, periodDate);
        //         }
        //
        //         response.contributionsHeader.ContributionsConversionRate = Math.Round(response.contributionsHeader.ContributionsConversionRate, 6);
        //         ViewBag.currency = new SelectList(await _findSelectListService.GetActiveCurrencies(), "CurrencyName", "CurrencyName", response.contributionsHeader.Currency);
        //         ViewData["ErrorReg"] = response.Message;
        //         return PartialView("_DeclarationPartial", response.contributionsHeader);
        //     }
        // }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ValidationsAsync()
        {
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result?.UserName;

            if (ssrNumber is null || currentUser is null)
            {
                return View("Declaration");
            }
            
            CurrentEmployer currentEmployer = await _findEmployeeService.GetCurrentEmployerDetails(ssrNumber.ToUpper());
            
            try
            {
                string contributionData = HttpContext.Session.GetString("ContributionData");
                
                if (contributionData is null)
                {
                    return View("Declaration");
                }
                
                ContributionPreviewResponseDto contributionPreviewResponseDto = 
                    JsonConvert.DeserializeObject<ContributionPreviewResponseDto>(contributionData);
                
                HttpContext.Session.Remove("ContributionData");
                ViewData["LOCK"] = "FALSE";

                int totalSuccess = contributionPreviewResponseDto.TotalSuccess;
                int totalRecords = contributionPreviewResponseDto.TotalRecords;
                
                decimal percentageSuccess = (decimal) totalSuccess / totalRecords * 100;
                
                ViewData["POBSEE"] = contributionPreviewResponseDto.upPOBSempCount;
                ViewData["APWCSEE"] = contributionPreviewResponseDto.upAPWCSempCount;
                ViewData["POBSAMOUNT"] = contributionPreviewResponseDto.upPOBSempAmount;
                ViewData["APWCSAMOUNT"] = contributionPreviewResponseDto.upAPWCSempAmount;
                ViewData["TOTALSUCCESS"] = totalSuccess;
                ViewData["TOTALERRORS"] = contributionPreviewResponseDto.TotalErrors;
                ViewData["TOTALREC"] = totalRecords;
                ViewData["BATCHNO"] = contributionPreviewResponseDto.batchNo;

                ViewData["Percentage"] = (int)percentageSuccess + "%";
                if (percentageSuccess < 100)
                {
                    ViewData["LOCK"] = "TRUE";
                    ViewData["ERROR"] = @"The file contains " + contributionPreviewResponseDto.TotalErrors + " records with errors, click on the 'No' button for a particular record to view the errors. Please correct the red flagged records and try again!!. ";
                }
                else ViewData["ERROR"] = "";

                if (contributionPreviewResponseDto.upPOBSempCount + contributionPreviewResponseDto.EmmpCount > contributionPreviewResponseDto.pobsEmp && contributionPreviewResponseDto.pobsEmp >= contributionPreviewResponseDto.wcifEmp)
                {
                    ViewData["LOCK"] = "TRUE";
                    ViewData["ERRORPOBSCOUNT"] = $"Number of employees already submitted ({contributionPreviewResponseDto.EmmpCount}) and the current count of ({contributionPreviewResponseDto.upPOBSempCount}) for POBS exceeds the declared number.";
                }
                else ViewData["ERRORPOBSCOUNT"] = "";

                if (contributionPreviewResponseDto.upAPWCSempCount + contributionPreviewResponseDto.EmmpCount > contributionPreviewResponseDto.wcifEmp && contributionPreviewResponseDto.pobsEmp <= contributionPreviewResponseDto.wcifEmp)
                {
                    ViewData["LOCK"] = "TRUE";
                    ViewData["ERRORAPWCSCOUNT"] = $"Number of employees already submitted ({contributionPreviewResponseDto.EmmpCount}) and the current count of ({contributionPreviewResponseDto.upAPWCSempCount}) for APWCS exceeds the declared number.";
                }
                else ViewData["ERRORAPWCSCOUNT"] = "";

                if (Math.Round(contributionPreviewResponseDto.upPOBSempAmount + contributionPreviewResponseDto.POBSTOT, 2) > Math.Round(contributionPreviewResponseDto.pobsAmount, 2))
                {
                    ViewData["LOCK"] = "TRUE";
                    ViewData["ERRORPOBSAMNT"] = $"Amount for POBS already submitted ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", contributionPreviewResponseDto.POBSTOT)}) and the current amount of ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", contributionPreviewResponseDto.upPOBSempAmount)})  exceeds the declared amount ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", Math.Round(contributionPreviewResponseDto.pobsAmount, 2))}).";
                }
                else ViewData["ERRORPOBSAMNT"] = "";

                if (Math.Round(contributionPreviewResponseDto.upAPWCSempAmount + contributionPreviewResponseDto.APWCTOT, 2) > Math.Round(contributionPreviewResponseDto.wcifAmount, 2))
                {
                    ViewData["LOCK"] = "TRUE";
                    ViewData["ERRORAPWCSAMNT"] = $"Amount for APWCS already submitted ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", contributionPreviewResponseDto.APWCTOT)}) and the current amount of ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", contributionPreviewResponseDto.upAPWCSempAmount)}) exceeds the declared amount ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", Math.Round(contributionPreviewResponseDto.wcifAmount, 2))}).";
                }
                else ViewData["ERRORAPWCSAMNT"] = "";

                string msgs = "Failed to upload contributions for batch number " + contributionPreviewResponseDto.batchNo + ". " + ViewData["ERROR"] + " " + ViewData["ERRORPOBSCOUNT"] + " " + ViewData["ERRORAPWCSCOUNT"] + " " + ViewData["ERRORPOBSAMNT"] + " " + ViewData["ERRORAPWCSAMNT"];

                if (ViewData["LOCK"].Equals("TRUE") == true)
                {
                    bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, ssrNumber, contributionPreviewResponseDto.data[0].Period,
                        DateTime.Now, currentUser, "N", msgs, totalRecords);
                }

                return View("Validations", contributionPreviewResponseDto.data);
            }
            catch (Exception ex)
            {
                return View("Declaration");
            }
            
            //return View();
        }

        [HttpPost]
        public async Task<JsonResult> ValidateMaximumInsurableEarnings(
            ValidateContributionsRequestDto validateContributionsRequestDto)
        {
            DateTime periodDate = DateTime.Parse("01 " + validateContributionsRequestDto.Period);
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber.ToUpper();
            
            MaximumInsurableEarningsResponseDto maximumInsurableEarningsResponseDto = await
                _getMaximumInsurableEarnings
                    .GetMaximumInsurableEarnings(periodDate, validateContributionsRequestDto.Currency);
            
            _httpContextAccessor
                .HttpContext?
                .Session
                .SetString("maximumInsurable", maximumInsurableEarningsResponseDto.MaximumInsurableEarnings.ToString());

            DeclarationValidationResponse declarationValidationResponse = 
                await _findPeriodDeclarationService
                    .ValidateContributionsMaximumInsurableEarningAsync(new ValidateContributionsRequestDto
                    {
                        SsrNumber = ssrNumber,
                        Period = validateContributionsRequestDto.Period,
                        Currency = validateContributionsRequestDto.Currency,
                        DeclaredInsurableEarnings = validateContributionsRequestDto.DeclaredInsurableEarnings,
                        DeclaredNumberOfEmployees = validateContributionsRequestDto.DeclaredNumberOfEmployees,
                        MaximumInsurableEarnings = maximumInsurableEarningsResponseDto.MaximumInsurableEarnings
                    }); 
            
            return Json(declarationValidationResponse);
        }
        
        private async Task<StatusResponse> CheckCeiling(DateTime periodDate, int numberOfEmployees, decimal pobsAmount, decimal rate)
        {
            decimal ratedPobsAmount = Math.Round(pobsAmount * rate, 2);
            
            try
            {
                ContributionCeilingResponseDto contributionCeilingResponseDto =
                    await _findScheduleOfInsurable.GetContributionCeiling(periodDate); 
                
                if (contributionCeilingResponseDto.IsSuccessful)
                {
                    decimal insurableEarnings =
                        contributionCeilingResponseDto.maximumInsurablEarning.MaximumInsurableEarnings;
                    
                    decimal maximumInsurableEarnings = Math.Round(insurableEarnings * numberOfEmployees, 2);
                    
                    if (ratedPobsAmount <= maximumInsurableEarnings)
                    {
                        return new StatusResponse()
                        {
                            IsSuccessful = true,
                            Message = ""
                        };
                    }
                    else
                    {
                        return new StatusResponse()
                        {
                            IsSuccessful = false,
                            Message = "POBS amount exceeds the maximum acceptable value"
                        };
                    }
                }
                else
                {
                    return new StatusResponse()
                    {
                        IsSuccessful = false,
                        Message = "Contribution ceiling not found ensure you have selected a valid period."
                    };
                }                   
                
            }
            catch (Exception ex) {
                return new StatusResponse()
                {
                    IsSuccessful = false,
                    Message = "Contribution ceiling not found ensure you have selected a valid period."
                };
            }
        }
        
        [HttpPost]
        public async Task<JsonResult> PreviewAsync(string dcperiod, int npsEmp, int apwcsEmp, decimal npsAmnt,decimal apwcsAmnt, IFormFile file,
            bool hasHdr, string currency, decimal declaredRate)
        {
            string selectedCurrency = currency;
            decimal rate = declaredRate;
            byte[] byteFile;
            List<P4> p4 = new();
            IdNumber idValidation = new();
            DateTime commencementDate = DateTime.Now;
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result?.UserName;
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber.ToUpper();
            _logService.LoadUser(currentUser, ssrNumber);
            CurrentEmployer currentEmployer = await _findEmployeeService.GetCurrentEmployerDetails(ssrNumber);
            if (currentEmployer is not null) commencementDate = currentEmployer.CommencementDate;
            DateTime periodDate = _periodToDateConvertor.ConvertToDate(dcperiod, "start");

            await _savePeriodDeclarationsService.SaveDeclarationAsync(periodDate, ssrNumber, apwcsEmp, npsEmp, npsAmnt, apwcsAmnt, selectedCurrency, rate, currentUser);
            
            PeriodDeclarationResponseDto periodDeclarationResponseDto = 
                await _findPeriodDeclarationService.GetPeriodDeclarationsAsync(ssrNumber, currency, periodDate);
            
            if (periodDeclarationResponseDto.IsSuccessful == false)
            {
                ViewBag.ErrorMessage = "Records for the period do not exist. Please ensure you have saved contributions totals.";

                bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, ssrNumber, periodDate.ToString("yyMM"),
                    DateTime.Now, currentUser, "N", ViewBag.ErrorMessage, 0);

                //Serilog.Log.Error($"Upload Contributions => {ViewBag.ErrorMessage}");
                //return View("NotFound");
                return JsonErrorResult(null, ViewBag.ErrorMessage);
            }
            
            string valPeriod = periodDeclarationResponseDto.contributionsHeader.Period;
            int pobsEmp = periodDeclarationResponseDto.contributionsHeader.NumberOfEmployeesPobs;
            int wcifEmp = periodDeclarationResponseDto.contributionsHeader.NumberOfEmployeesApwcs;
            decimal pobsRate = periodDeclarationResponseDto.contributionsHeader.ContributionPercentage;
            decimal pobsAmount = periodDeclarationResponseDto.contributionsHeader.TotalInsurableEarningsPobs;
            decimal wcifAmount = periodDeclarationResponseDto.contributionsHeader.TotalInsurableEarningsApwcs;
            decimal pobsMaxInsEarn = periodDeclarationResponseDto.contributionsHeader.MaximumInsurableEarnings;

            string maximumInsurableEarnings = pobsMaxInsEarn.ToString();
            //_httpContextAccessor.HttpContext?.Session.GetString("maximumInsurable");

            pobsMaxInsEarn = maximumInsurableEarnings is null 
                ? pobsMaxInsEarn 
                : decimal.Parse(maximumInsurableEarnings);

            ContributionsUploadTotalsResponseDto contributionsUploadTotalsResponseDto =
                await _findContributionsService.GetContributionsUploadTotalsAsync(periodDate, ssrNumber, currency, rate);

            if (contributionsUploadTotalsResponseDto.IsSuccess == false)
            {
                ViewBag.ErrorMessage =
                    "Records for the period do not exist. Please ensure you have saved contributions totals.";
                return JsonErrorResult(null, ViewBag.ErrorMessage);
            }
           
            decimal insurableEarningsTotalPobs =
                contributionsUploadTotalsResponseDto.contributionsUploadTotal.InsurableEarningsTotalPOBS;
            int employeeCount = contributionsUploadTotalsResponseDto.contributionsUploadTotal.EmployeeCount;
            decimal basicWcifTotal = contributionsUploadTotalsResponseDto.contributionsUploadTotal.BasicWCIFTotal;

            try
            {
                string sourceDoc = DateTime.Now.ToString("ddMMyyyyHHmmss") + "-" + file.FileName;
                string batchNo = ssrNumber + "-" + DateTime.Now.ToString("ddMMyyyyHHmmss");

                string extension = Path.GetExtension(file.FileName);
                
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    byteFile = memoryStream.ToArray();
                };

                AttachmentDto attachmentDto = new()
                {
                    FileContent = byteFile,
                    FileExtension = extension,
                    FileNameWithoutExtension = file.FileName.Replace(extension, "")
                };

                HttpContext.Session.SetString("File", JsonConvert.SerializeObject(attachmentDto));
                
                int thisPeriod;
                decimal thisNpsInsurableEarnings = 0;
                decimal thisNpsContributions = 0;
                decimal thisBasicWcif = 0;
                decimal thisActualInsurableEarnings;
                string thisSsrNumber;
                DateTime thisStartDate;
                DateTime thisEndDate;
                DateTime thisDob;

                int upPobSempCount = 0;
                int upApwcSempCount = 0;
                decimal upPOBSempAmount = 0;
                decimal upAPWCSempAmount = 0;
                int TotalRecords = 0;
                int TotalSuccess = 0;
                int TotalErrors = 0;

                bool IsHeader = hasHdr;

                bool success;
                bool successDOB;
                bool successStartdate;

                if (extension.Equals(".xls") | extension.Equals(".xlsx"))
                {
                    System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                    using (var stream = new MemoryStream())
                    {
                        await file.CopyToAsync(stream);
                        stream.Position = 0;
                        using var reader = ExcelReaderFactory.CreateReader(stream);
                        var conf = new ExcelDataSetConfiguration
                        {
                            ConfigureDataTable = _ => new ExcelDataTableConfiguration
                            {
                            }
                        };

                        var dataSet = reader.AsDataSet(conf);
                        var dataTable = dataSet.Tables[0];

                        int columnCount = dataTable.Columns.Count;

                        if (columnCount < 14)
                        {
                            //SaveNotificationRequestDto saveNotificationRequestDto = new()
                            //{
                            //    CreatedBy = currentUser,
                            //    IsRead = false,
                            //    Profile = "Employer",
                            //    RecipientUserName = currentUser,
                            //    Message = $"Failed to upload contributions for period {periodDate.ToString("YYMM")} and employer with SSR - {SsrNumber}. The contributions file supplied is not in the correct format, Please refer to help document for directions on how to upload P4 forms.",
                            //    Subject = "Contributions ubmission confirmation"
                            //};
                            //await _saveNotificationService.SaveAsync(saveNotificationRequestDto);

                            ViewBag.ErrorMessage = "The contributions file supplied is not in the correct format, Please refer to help document for directions on how to upload P4 forms";
                            //Serilog.Log.Error($"Upload Contributions => {ViewBag.ErrorMessage}");

                            bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, ssrNumber, periodDate.ToString("yyMM"),
                                DateTime.Now, currentUser, "N", ViewBag.ErrorMessage, 0);
                            return JsonErrorResult(null, ViewBag.ErrorMessage);
                        }

                        while (reader.Read()) //Each ROW
                        {
                            if (IsHeader == false)
                            {
                                string isOk = "True";
                                string errors = "";
                                string thisValidationType = "SSN";
                                thisNpsContributions = 0;
                                thisBasicWcif = 0;
                                var p = new P4();
                                if (Convert.ToString(reader.GetValue(0)).Trim().Equals("") == false && Convert.ToString(reader.GetValue(4)).Trim().Equals("") == false)
                                {
                                    try
                                    {
                                        p.Currency = selectedCurrency;
                                        p.Rate = Convert.ToString(rate);
                                        thisSsrNumber = Convert.ToString(reader.GetValue(0)).Trim().ToUpper();
                                        if (thisSsrNumber.Equals(ssrNumber))
                                        {
                                            p.SSRNumber = thisSsrNumber;
                                        }
                                        else
                                        {
                                            p.SSRNumber = thisSsrNumber;
                                            errors += "*Invalid SSR, The SSR of employees you are uploading and your SSR must match. ";
                                            isOk = "False";
                                        }

                                        p.WorksNumber = Convert.ToString(reader.GetValue(1));
                                        p.SSNNumber = Convert.ToString(reader.GetValue(2)).Replace(" ", "").Trim();
                                        if (p.SSNNumber.Equals(""))
                                        {
                                            thisValidationType = "NID";
                                        }

                                        success = Int32.TryParse(Convert.ToString(reader.GetValue(4)), out thisPeriod);
                                        if (success)
                                        {

                                            if (thisPeriod == Convert.ToInt32(periodDate.ToString("yyMM")))
                                            {
                                                p.Period = thisPeriod.ToString();
                                            }
                                            else
                                            {
                                                p.Period = reader.GetValue(4).ToString();
                                                errors += "*This period mismatch, The period for this record is different from the declare upload period.";
                                                isOk = "False";
                                            }
                                        }
                                        else
                                        {
                                            p.Period = Convert.ToString(reader.GetValue(4));
                                            errors += "*Failed conversion of period value. ";
                                            isOk = "False";
                                        }
                                        successDOB = DateTime.TryParse(Convert.ToString(reader.GetValue(5))
                                            .Replace("-", "/"), out thisDob);
                                        if (successDOB)
                                        {
                                            p.BirthDate = thisDob.ToString("dd/MM/yyyy");
                                        }
                                        else
                                        {
                                            p.BirthDate = Convert.ToString(reader.GetValue(5));
                                            errors += "*Failed conversion of Birth Date to Date format.";
                                            isOk = "False";
                                        }
                                        p.Surname = Convert.ToString(reader.GetValue(6));
                                        p.FirstName = Convert.ToString(reader.GetValue(7));

                                        successStartdate = DateTime.TryParse(Convert.ToString(reader.GetValue(8)).Replace(".", "/").Replace("-", "/"), out thisStartDate);
                                        if (successStartdate)
                                        {
                                            p.StartDate = thisStartDate.ToString("dd/MM/yyyy");
                                            int registrationOnStart = (thisStartDate - commencementDate).Days;
                                            if (registrationOnStart < 0)
                                            {
                                                errors += "*Employee Start Date cannot be less than company Registration date.";
                                                isOk = "False";
                                            }
                                        }
                                        else
                                        {
                                            p.StartDate = Convert.ToString(reader.GetValue(8));
                                            errors += "*Failed conversion of Start Date to Date format.";
                                            isOk = "False";
                                        }


                                        if (successDOB == true && successStartdate == true)
                                        {
                                            var workingAge = thisStartDate.Year - thisDob.Year;
                                            if (workingAge < 16)
                                            {
                                                errors += "*The minimum employment age is 16 years. ";
                                                isOk = "False";
                                            }
                                            if (workingAge < 0)
                                            {
                                                errors += "*Start date should not be less than date of birth. ";
                                                isOk = "False";
                                            }
                                        }

                                        success = DateTime.TryParse(Convert.ToString(reader.GetValue(9)).Replace(".", "/").Replace("-", "/"), out thisEndDate);
                                        if (success)
                                        {
                                            p.EndDate = thisEndDate.ToString("dd/MM/yyyy");
                                        }
                                        else
                                        {
                                            p.EndDate = Convert.ToString(reader.GetValue(9));
                                            errors += "*Failed conversion of End Date to Date format. ";
                                            isOk = "False";
                                        }

                                        success = decimal.TryParse(Convert.ToString(reader.GetValue(10)), out thisNpsInsurableEarnings);
                                        if (success)
                                        {
                                            if (thisNpsInsurableEarnings > pobsMaxInsEarn)
                                            {
                                                p.NPSInsurableEarnings = thisNpsInsurableEarnings.ToString();
                                                errors += "*The POBS Insurable Earnings of " + thisNpsInsurableEarnings + "  exceeds the maximum value expected of " + pobsMaxInsEarn + ". ";
                                                isOk = "False";
                                            }
                                            //else if (ThisNPSInsurableEarnings <= 0)
                                            //{
                                            //    errors += "*POBS Insurable Earnings amount should be greater than 0. ";
                                            //    isOk = "False";
                                            //}
                                            else
                                            {
                                                p.NPSInsurableEarnings = thisNpsInsurableEarnings.ToString();
                                                p.ActualContribution = ((pobsRate / 100) * thisNpsInsurableEarnings).ToString();
                                            }
                                        }
                                        else
                                        {
                                            p.NPSInsurableEarnings = Convert.ToString(reader.GetValue(10));
                                            errors += "*Failed conversion of NPS Insurable Earnings value. ";
                                            isOk = "False";
                                        }

                                        success = decimal.TryParse(Convert.ToString(reader.GetValue(11)), out thisNpsContributions);
                                        if (success)
                                        {
                                            decimal actualPobsContribution = Math.Round(((pobsRate / 100) * thisNpsInsurableEarnings), 2);
                                            if (Math.Round(thisNpsContributions, 2) != actualPobsContribution)
                                            {
                                                p.NPSContributions = Math.Round(thisNpsContributions, 2).ToString();
                                                errors += "*The POBS Contribution of " + Math.Round(thisNpsContributions, 2) + "  is not equal to the value expected of " + actualPobsContribution + ". ";
                                                isOk = "False";
                                            }
                                            else
                                            {
                                                p.NPSContributions = Math.Round(thisNpsContributions, 2).ToString();
                                                p.ActualContribution = ((pobsRate / 100) * thisNpsInsurableEarnings).ToString();
                                            }
                                            p.NPSContributionVariance = (Math.Round(((pobsRate / 100) * thisNpsInsurableEarnings), 2) - thisNpsContributions).ToString();
                                        }
                                        else
                                        {
                                            p.NPSContributions = Convert.ToString(reader.GetValue(11));
                                            errors += "*Failed conversion of NPS Contributions value. ";
                                            isOk = "False";
                                        }

                                        success = decimal.TryParse(Convert.ToString(reader.GetValue(12)), out thisBasicWcif);
                                        if (success)
                                        {
                                            if (thisBasicWcif <= 0)
                                            {
                                                errors += "*The Basic WCIF amount should be greater than 0. ";
                                                isOk = "False";
                                            }
                                            p.BasicWCIF = Math.Round(thisBasicWcif).ToString();
                                        }
                                        else
                                        {
                                            p.BasicWCIF = Convert.ToString(reader.GetValue(12));
                                            errors += "*Failed conversion of Basic WCIF value. ";
                                            isOk = "False";
                                        }
                                        success = decimal.TryParse(Convert.ToString(reader.GetValue(13)), out thisActualInsurableEarnings);
                                        if (success)
                                        {
                                            //if (ThisActualInsurableEarnings <= 0)
                                            //{
                                            //    errors += "*The Actual Insurable earnings amount should be greater than 0. ";
                                            //    isOk = "False";
                                            //}
                                            p.ActualInsurableEarnings = Math.Round(thisActualInsurableEarnings).ToString();
                                        }
                                        else
                                        {
                                            p.ActualInsurableEarnings = Convert.ToString(reader.GetValue(13));
                                            errors += "*Failed conversion of Actual Insurable Earnings value. ";
                                            isOk = "False";
                                        }
                                        ContributionValidationResponseDto contributionValidationResponseDto = await
                                            _validateContributionsService.ValidateContributionAsync(p.SSNNumber, thisValidationType, ssrNumber, Convert.ToDateTime(p.StartDate),
                                                Convert.ToString(reader.GetValue(3)), p.NPSInsurableEarnings, periodDate.ToString("yyMM"));
                                        if (contributionValidationResponseDto.IsOk.ToLower().Equals("true") )
                                        {
                                            p.NationalIDNumber = Convert.ToString(reader.GetValue(3));
                                            p.PersonBP = contributionValidationResponseDto.PersonBp;
                                            p.SSNNumber = contributionValidationResponseDto.SystemSsn;
                                        }
                                        else
                                        {
                                            if (contributionValidationResponseDto.PersonBp.Length <= 0) {
                                                success = idValidation.IsValidIdNumber(Convert.ToString(reader.GetValue(3)).Replace(" ", ""));
                                                if (success)
                                                {
                                                    ContributionValidationResponseDto checkFormatedID = await
                                                        _validateContributionsService.ValidateContributionAsync(p.SSNNumber, thisValidationType, ssrNumber, Convert.ToDateTime(p.StartDate),
                                                            idValidation.FormatId(Convert.ToString(reader.GetValue(3)).Replace(" ", "")), p.NPSInsurableEarnings, periodDate.ToString("yyMM"));
                                                    if (checkFormatedID.IsOk.ToLower().Equals("true"))
                                                    {
                                                        p.NationalIDNumber = idValidation.FormatId(Convert.ToString(reader.GetValue(3)).Replace(" ", ""));
                                                        p.PersonBP = checkFormatedID.PersonBp;
                                                        p.SSNNumber = checkFormatedID.SystemSsn;
                                                    }
                                                    else
                                                    {
                                                        isOk = "False";
                                                        errors += String.Concat("*", checkFormatedID.Errors);
                                                        p.NationalIDNumber = Convert.ToString(reader.GetValue(3));
                                                    }
                                                }
                                                else
                                                {
                                                    p.NationalIDNumber = Convert.ToString(reader.GetValue(3));
                                                    errors += "*National Identity number is not in the correct format.";
                                                    isOk = "False";
                                                }
                                            } else {

                                                p.NationalIDNumber = Convert.ToString(reader.GetValue(3));
                                                errors += string.Concat("*", contributionValidationResponseDto.Errors);
                                                isOk = "False";
                                            }
                                            
                                        }
                                        p.InsurableEarningsVariance = "0";
                                    }
                                    catch (Exception ex3)
                                    {
                                        errors = errors + " " + Convert.ToString(ex3.Message);
                                        isOk = "False";
                                    }

                                    p.IsOK = isOk;
                                    if (isOk.Equals("True"))
                                    {
                                        p.ErrMsg = "";
                                        TotalSuccess += 1;
                                        upPobSempCount += 1;
                                        upApwcSempCount += 1;
                                        upPOBSempAmount += thisNpsInsurableEarnings;
                                        upAPWCSempAmount += thisBasicWcif;
                                    }
                                    else
                                    {
                                        p.ErrMsg = errors;
                                        TotalErrors += 1;
                                    }
                                    p.BatchNo = batchNo;
                                    p.SourceDoc = sourceDoc;

                                    p4.Add(p);
                                    TotalRecords += 1;
                                }
                            }
                            IsHeader = false;
                        }
                    }
                }
                else if (extension.Equals(".csv"))
                {
                    //using var streamReader = System.IO.File.OpenText(fileidentity);
                    using var streamReader = new StreamReader(file.OpenReadStream());
                    if (streamReader.ReadLine().Split(new[] { ',' }).Count() < 14)
                    {
                        //SaveNotificationRequestDto saveNotificationRequestDto = new()
                        //{
                        //    CreatedBy = currentUser,
                        //    IsRead = false,
                        //    Profile = "Employer",
                        //    RecipientUserName = currentUser,
                        //    Message = $"Failed to upload contributions for period {periodDate.ToString("YYMM")} and employer with SSR - {SsrNumber}. The contributions file supplied is not in the correct format, Please refer to help document for directions on how to upload P4 forms.",
                        //    Subject = "Contributions ubmission confirmation"
                        //};
                        //await _saveNotificationService.SaveAsync(saveNotificationRequestDto);

                        ViewBag.ErrorMessage = "The contributions file supplied is not in the correct format, Please refer to help document for directions on how to upload contributions";
                        // Serilog.Log.Error($"Upload Contributions => {ViewBag.ErrorMessage}");
                        bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, ssrNumber, periodDate.ToString("yyMM"),
                            DateTime.Now, currentUser, "N", ViewBag.ErrorMessage, 0);

                        return JsonErrorResult(null, ViewBag.ErrorMessage);
                    }
                    while (!streamReader.EndOfStream)
                    {
                        if (IsHeader == false)
                        {
                            var line = streamReader.ReadLine();
                            var data = line.Split(new[] { ',' });
                            int columnCount = line.Split(new[] { ',' }).Count();
                            if (columnCount != 14)
                            {

                            }
                            string isOk = "True";
                            string errors = "";
                            string thisValidationType = "SSN";

                            P4 p = new();

                            if (data[0].Trim().Equals("") == false && data[4].Trim().Equals("") == false)
                            {
                                try
                                {
                                    p.Currency = selectedCurrency;
                                    p.Rate = Convert.ToString(rate);
                                    thisSsrNumber = Convert.ToString(data[0]).ToUpper();
                                    if (thisSsrNumber.Equals(ssrNumber))
                                    {
                                        p.SSRNumber = thisSsrNumber;
                                    }
                                    else
                                    {
                                        p.SSRNumber = thisSsrNumber;
                                        errors += "*Invalid SSR, The SSR of employees you are uploading and your SSR must match. ";
                                        isOk = "False";
                                    }
                                    p.WorksNumber = Convert.ToString(data[1]);
                                    p.SSNNumber = Convert.ToString(data[2]);
                                    if (p.SSNNumber.Equals(""))
                                    {
                                        thisValidationType = "NID";
                                    }

                                    success = Int32.TryParse(Convert.ToString(data[4]), out thisPeriod);
                                    if (success)
                                    {
                                        if (thisPeriod == Convert.ToInt32(periodDate.ToString("yyMM")))
                                        {
                                            p.Period = thisPeriod.ToString();
                                        }
                                        else
                                        {
                                            p.Period = data[4].ToString();
                                            errors += "*This period mismatch, The period for this record is different from the declare upload period.";
                                            isOk = "False";
                                        }
                                    }
                                    else
                                    {
                                        p.Period = Convert.ToString(data[4]);
                                        errors += "*Failed conversion of period value. ";
                                        isOk = "False";
                                    }

                                    successDOB = DateTime.TryParse(Convert.ToString(data[5]).Replace(".", "/").Replace("-", "/"), out thisDob);
                                    if (successDOB)
                                    {
                                        p.BirthDate = thisDob.ToString("dd/MM/yyyy");
                                    }
                                    else
                                    {
                                        p.BirthDate = Convert.ToString(data[5]);
                                        errors += "*Failed conversion of Start Date to Date format. ";
                                        isOk = "False";
                                    }

                                    p.Surname = Convert.ToString(data[6]);
                                    p.FirstName = Convert.ToString(data[7]);
                                    successStartdate = DateTime.TryParse(Convert.ToString(data[8]).Replace(".", "/").Replace("-", "/"), out thisStartDate);
                                    if (successStartdate)
                                    {
                                        p.StartDate = thisStartDate.ToString("dd/MM/yyyy");
                                        int registrationOnStart = (thisStartDate - commencementDate).Days;
                                        if (registrationOnStart < 0)
                                        {
                                            errors += "*Employee Start Date cannot be less than company Registration date.";
                                            isOk = "False";
                                        }
                                    }
                                    else
                                    {
                                        p.StartDate = Convert.ToString(data[8]);
                                        errors += "*Failed conversion of Start Date to Date format. ";
                                        isOk = "False";
                                    }
                                    if (successDOB == true && successStartdate == true)
                                    {
                                        var workingAge = thisStartDate.Year - thisDob.Year;
                                        if (workingAge < 16)
                                        {
                                            errors += "*The minimum employment age is 16 years. ";
                                            isOk = "False";
                                        }
                                        if (workingAge < 0)
                                        {
                                            errors += "*Start date should not be less than date of birth. ";
                                            isOk = "False";
                                        }
                                    }

                                    success = DateTime.TryParse(Convert.ToString(data[9]).Replace(".", "/").Replace("-", "/"), out thisEndDate);
                                    if (success)
                                    {
                                        p.EndDate = thisEndDate.ToString("dd/MM/yyyy");
                                    }
                                    else
                                    {
                                        p.EndDate = Convert.ToString(data[9]);
                                        errors += "*Failed conversion of End Date to Date format. ";
                                        isOk = "False";
                                    }

                                    success = decimal.TryParse(Convert.ToString(data[10]), out thisNpsInsurableEarnings);
                                    if (success)
                                    {
                                        if (thisNpsInsurableEarnings > pobsMaxInsEarn)
                                        {
                                            p.NPSInsurableEarnings = Math.Round(thisNpsInsurableEarnings).ToString();
                                            errors += "*The POBS Insurable Earnings of " + Math.Round(thisNpsInsurableEarnings) + "  exceeds the maximum value expected of " + Math.Round(pobsMaxInsEarn) + ". ";
                                            isOk = "False";
                                        }
                                        //else if (ThisNPSInsurableEarnings <= 0)
                                        //{
                                        //    errors += "*The POBS Insurable Earnings amount should be greater than 0. ";
                                        //    isOk = "False";
                                        //}
                                        else
                                        {
                                            p.NPSInsurableEarnings = Math.Round(thisNpsInsurableEarnings).ToString();
                                            p.ActualContribution = (Math.Round((pobsRate / 100) * thisNpsInsurableEarnings)).ToString();
                                        }
                                    }
                                    else
                                    {
                                        p.NPSInsurableEarnings = Convert.ToString(data[10]);
                                        errors += "*Failed conversion of NPS Insurable Earnings value. ";
                                        isOk = "False";
                                    }

                                    success = decimal.TryParse(Convert.ToString(data[11]), out thisNpsContributions);
                                    if (success)
                                    {
                                        decimal actualPobsContribution = Math.Round(((pobsRate / 100) * thisNpsInsurableEarnings), 2);
                                        if (Math.Round(thisNpsContributions, 2) != actualPobsContribution)
                                        {
                                            p.NPSContributions = Math.Round(thisNpsContributions, 2).ToString();
                                            errors += "*The POBS Contribution of " + Math.Round(thisNpsContributions, 2) + "  is not equal to the value expected of " + actualPobsContribution + ". ";
                                            isOk = "False";
                                        }
                                        else
                                        {
                                            p.NPSContributions = Math.Round(thisNpsContributions, 2).ToString();
                                            p.ActualContribution = ((pobsRate / 100) * thisNpsInsurableEarnings).ToString();
                                        }
                                        p.NPSContributionVariance = (Math.Round(((pobsRate / 100) * thisNpsInsurableEarnings), 2) - thisNpsContributions).ToString();
                                    }
                                    else
                                    {
                                        p.NPSContributions = Convert.ToString(data[11]);
                                        errors += "*Failed conversion of NPS Contributions value. ";
                                        isOk = "False";
                                    }
                                    success = decimal.TryParse(Convert.ToString(data[12]), out thisBasicWcif);
                                    if (success)
                                    {
                                        if (thisBasicWcif <= 0)
                                        {
                                            errors += "*The Basic WCIF amount should be greater than 0. ";
                                            isOk = "False";
                                        }
                                        p.BasicWCIF = Math.Round(thisBasicWcif).ToString();
                                    }
                                    else
                                    {
                                        p.BasicWCIF = Convert.ToString(data[12]);
                                        errors += "*Failed conversion of Basic WCIF value. ";
                                        isOk = "False";
                                    }

                                    success = decimal.TryParse(Convert.ToString(data[13]), out thisActualInsurableEarnings);
                                    if (success)
                                    {
                                        //if (ThisActualInsurableEarnings <= 0)
                                        //{
                                        //    errors += "*The Actual Insurable earnings amount should be greater than 0. ";
                                        //    isOk = "False";
                                        //}
                                        p.ActualInsurableEarnings = Math.Round(thisActualInsurableEarnings).ToString();
                                    }
                                    else
                                    {
                                        p.ActualInsurableEarnings = Convert.ToString(data[13]);
                                        errors += "*Failed conversion of Actual Insurable Earnings value. ";
                                        isOk = "False";
                                    }
                                    p.InsurableEarningsVariance = "0";
                                    ContributionValidationResponseDto contributionValidationResponseDto = await
                                        _validateContributionsService.ValidateContributionAsync(p.SSNNumber, thisValidationType, ssrNumber, Convert.ToDateTime(p.StartDate),
                                            Convert.ToString(data[3]), p.NPSInsurableEarnings, periodDate.ToString("yyMM"));
                                    if (contributionValidationResponseDto.IsOk.ToLower().Equals("true"))
                                    {
                                        p.NationalIDNumber = Convert.ToString(data[3]);
                                        p.PersonBP = contributionValidationResponseDto.PersonBp;
                                        p.SSNNumber = contributionValidationResponseDto.SystemSsn;
                                    }
                                    else
                                    {
                                        success = idValidation.IsValidIdNumber(Convert.ToString(data[3]).Replace(" ", ""));
                                        if (success)
                                        {
                                            ContributionValidationResponseDto checkFormatedID = await
                                                _validateContributionsService.ValidateContributionAsync(p.SSNNumber, thisValidationType, ssrNumber, Convert.ToDateTime(p.StartDate),
                                                    idValidation.FormatId(Convert.ToString(data[3]).Replace(" ", "")), p.NPSInsurableEarnings, periodDate.ToString("yyMM"));
                                            if (checkFormatedID.IsOk.ToLower().Equals("true"))
                                            {
                                                p.NationalIDNumber = idValidation.FormatId(Convert.ToString(data[3]).Replace(" ", ""));
                                                p.PersonBP = checkFormatedID.PersonBp;
                                                p.SSNNumber = checkFormatedID.SystemSsn;
                                            }
                                            else
                                            {
                                                isOk = "False";
                                                errors += String.Concat("*", checkFormatedID.Errors);
                                                p.NationalIDNumber = Convert.ToString(data[3]);
                                            }
                                        }
                                        else
                                        {
                                            p.NationalIDNumber = Convert.ToString(data[3]);
                                            errors += "*National Identity number is not in the correct format.";
                                            isOk = "False";
                                        }
                                    }
                                }
                                catch (Exception ex3)
                                {
                                    errors = errors + " " + Convert.ToString(ex3.Message);
                                    isOk = "False";
                                }
                                p.IsOK = isOk;
                                if (isOk.Equals("True"))
                                {
                                    p.ErrMsg = "";
                                    TotalSuccess += 1;
                                    upPobSempCount += 1;
                                    upApwcSempCount += 1;
                                    upPOBSempAmount += thisNpsInsurableEarnings;
                                    upAPWCSempAmount += thisBasicWcif;
                                }
                                else
                                {
                                    p.ErrMsg = errors;
                                    TotalErrors += 1;
                                }

                                p.BatchNo = batchNo;
                                p.SourceDoc = sourceDoc;

                                p4.Add(p);
                                TotalRecords += 1;
                            }
                        }
                        IsHeader = false;
                    }
                }
                else
                {
                    ViewBag.ErrorMessage = "Invalid file format, Recommend formats are .csv/.xls/.xlsx. Please refer to help document for directions on how to upload P4 forms";
                    bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, ssrNumber, periodDate.ToString("yyMM"),
                        DateTime.Now, currentUser, "N", ViewBag.ErrorMessage, 0);
                    return JsonErrorResult(null, ViewBag.ErrorMessage);
                }

                //ViewData["LOCK"] = "FALSE";
                decimal percSuccess = (decimal)TotalSuccess / TotalRecords * 100;
                //ViewData["POBSEE"] = upPOBSempCount;
                //ViewData["APWCSEE"] = upAPWCSempCount;
                //ViewData["POBSAMOUNT"] = upPOBSempAmount;
                //ViewData["APWCSAMOUNT"] = upAPWCSempAmount;
                //ViewData["TOTALSUCCESS"] = TotalSuccess;
                //ViewData["TOTALERRORS"] = TotalErrors;
                //ViewData["TOTALREC"] = TotalRecords;
                //ViewData["BATCHNO"] = batchNo;

                //ViewData["Percentage"] = (int)percSuccess + "%";
                //if (percSuccess < 100)
                //{
                //    ViewData["LOCK"] = "TRUE";
                //    ViewData["ERROR"] = @"The file contains " + TotalErrors + " records with errors, hover on the 'False' text for a particular record to view the errors. Please correct the red flagged records and try again!!. ";
                //}
                //else ViewData["ERROR"] = "";

                //if (upPOBSempCount + EmmpCount > pobsEmp && pobsEmp >= wcifEmp)
                //{
                //    ViewData["LOCK"] = "TRUE";
                //    ViewData["ERRORPOBSCOUNT"] = $"Number of employees already submitted ({EmmpCount}) and the current count of ({upPOBSempCount}) for POBS exceeds the declared number.";
                //}
                //else ViewData["ERRORPOBSCOUNT"] = "";

                //if (upAPWCSempCount + EmmpCount > wcifEmp && pobsEmp <= wcifEmp)
                //{
                //    ViewData["LOCK"] = "TRUE";
                //    ViewData["ERRORAPWCSCOUNT"] = $"Number of employees already submitted ({EmmpCount}) and the current count of ({upAPWCSempCount}) for APWCS exceeds the declared number.";
                //}
                //else ViewData["ERRORAPWCSCOUNT"] = "";

                //if (Math.Round(upPOBSempAmount + POBSTOT, 2) > Math.Round(pobsAmount, 2))
                //{
                //    ViewData["LOCK"] = "TRUE";
                //    ViewData["ERRORPOBSAMNT"] = $"Amount for POBS already submitted ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", POBSTOT)}) and the current amount of ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", upPOBSempAmount)})  exceeds the declared amount ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", Math.Round(pobsAmount, 2))}).";
                //}
                //else ViewData["ERRORPOBSAMNT"] = "";

                //if (Math.Round(upAPWCSempAmount + APWCTOT, 2) > Math.Round(wcifAmount, 2))
                //{
                //    ViewData["LOCK"] = "TRUE";
                //    ViewData["ERRORAPWCSAMNT"] = $"Amount for APWCS already submitted ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", APWCTOT)}) and the current amount of ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", upAPWCSempAmount)}) exceeds the declared amount ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", Math.Round(wcifAmount, 2))}).";
                //}
                //else ViewData["ERRORAPWCSAMNT"] = "";
                //Serilog.Log.Information($"Upload Contribution => Validated file name {file.FileName} for SSR {SsrNumber}.");
                //return View("Validations", p4);

                //if(TotalErrors > 0)
                //{
                //    string errorMessage = "Failed to upload contribution ";
                //    bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, SsrNumber, periodDate.ToString("yyMM"),
                //                                                           DateTime.Now, currentUser, "N", ViewBag.ErrorMessage, TotalRecords);
                //}


                ContributionPreviewResponseDto contributionPreviewResponseDto = new()
                {
                    SuccessStatus = "true",
                    EmmpCount = employeeCount,
                    pobsEmp = pobsEmp,
                    wcifEmp = wcifEmp,
                    pobsAmount = pobsAmount,
                    wcifAmount = wcifAmount,
                    POBSTOT = insurableEarningsTotalPobs,
                    APWCTOT = basicWcifTotal,
                    percSuccess = percSuccess,
                    upPOBSempCount = upPobSempCount,
                    upAPWCSempCount = upApwcSempCount,
                    upAPWCSempAmount = upAPWCSempAmount,
                    upPOBSempAmount = upPOBSempAmount,
                    TotalSuccess = TotalSuccess,
                    TotalErrors = TotalErrors,
                    TotalRecords = TotalRecords,
                    batchNo = batchNo,
                    Message = "Success",
                    data = p4
                };

                HttpContext.Session.SetString("ContributionData", JsonConvert.SerializeObject(contributionPreviewResponseDto));
                return JsonSuccessResult(contributionPreviewResponseDto);

            }
            catch (Exception exception)
            {
                string msg = $"An error has occurred, Please refer to help document for directions on how to upload P4 forms. {exception.Message}";

                //Serilog.Log.Error($"Upload Contribution => {msg}");
                ViewBag.ErrorMessage = msg;
                bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, ssrNumber, periodDate.ToString("yyMM"), 
                    DateTime.Now, currentUser, "N", msg, 0);
                return JsonErrorResult(null, msg);
                
            }
        }
        // [HttpPost]
        // public async Task<JsonResult> PreviewAsync(string dcperiod, int npsEmp, int apwcsEmp, decimal npsAmnt,decimal apwcsAmnt, IFormFile file,
        //                                               bool hasHdr, string currency, decimal declaredRate)
        // {
        //     string selectedCurrency = currency;
        //     decimal rate = declaredRate;
        //     byte[] byteFile;
        //     List<P4> p4 = new();
        //     IDNumber idValidation = new();
        //     DateTime commencementDate = DateTime.Now;
        //     string SsrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber.ToUpper();
        //     string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.UserName;
        //     _logService.LoadUser(currentUser, SsrNumber);
        //     CurrentEmployer currentEmployer = await _findEmployeeService.GetCurrentEmployerDetails(_userManager.GetUserAsync(HttpContext.User).Result.SsrNumber.ToUpper());
        //     if (currentEmployer is not null) commencementDate = currentEmployer.CommencementDate;
        //     DateTime periodDate = _periodToDateConvertor.ConvertToDate(dcperiod, "start");
        //
        //     //StatusResponse statusResponse = await CheckCeiling(periodDate, npsEmp, npsAmnt, rate);
        //     //if (!statusResponse.IsSuccessful) {
        //
        //     //    ViewBag.ErrorMessage = statusResponse.Message;
        //
        //     //    bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, SsrNumber, periodDate.ToString("yyMM"),
        //     //                                                                DateTime.Now, currentUser, "N", ViewBag.ErrorMessage, 0);
        //     //    return JsonErrorResult(null, ViewBag.ErrorMessage);
        //     //}
        //
        //     bool gh = await _savePeriodDeclarationsService.SaveDeclarationAsync(periodDate, SsrNumber, apwcsEmp, npsEmp, npsAmnt, apwcsAmnt, selectedCurrency, rate, currentUser);
        //
        //     PeriodDeclarationResponseDto periodDeclarations = await _findPeriodDeclarationService.GetPeriodDeclarationsAsync(SsrNumber, periodDate);
        //     if (periodDeclarations.IsSuccessful == false)
        //     {
        //         ViewBag.ErrorMessage = "Records for the period do not exist. Please ensure you have saved contributions totals.";
        //
        //         bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, SsrNumber, periodDate.ToString("yyMM"),
        //                                                                     DateTime.Now, currentUser, "N", ViewBag.ErrorMessage, 0);
        //
        //         //Serilog.Log.Error($"Upload Contributions => {ViewBag.ErrorMessage}");
        //         //return View("NotFound");
        //         return JsonErrorResult(null, ViewBag.ErrorMessage);
        //     }
        //
        //
        //    
        //
        //
        //     string valPeriod = periodDeclarations.contributionsHeader.Period;
        //     int pobsEmp = periodDeclarations.contributionsHeader.NumberOfEmployeesPobs;
        //     int wcifEmp = periodDeclarations.contributionsHeader.NumberOfEmployeesApwcs;
        //     decimal pobsAmount = periodDeclarations.contributionsHeader.TotalInsurableEarningsPobs;
        //     decimal wcifAmount = periodDeclarations.contributionsHeader.TotalInsurableEarningsAPWCS;
        //     decimal pobsRate = periodDeclarations.contributionsHeader.ContributionPercentage;
        //     decimal pobsMaxInsEarn = periodDeclarations.contributionsHeader.MaximumInsurableEarnings;
        //     
        //
        //     ContributionsUploadTotalsResponseDto contributionsUpload = await _findContributionsService.GetContributionsUploadTotalsAsync(periodDate, SsrNumber, currency, rate);
        //
        //     if (contributionsUpload.IsSuccess == false)
        //     {
        //         ViewBag.ErrorMessage = "Records for the period do not exist. Please ensure you have saved contributions totals.";
        //         return JsonErrorResult(null, ViewBag.ErrorMessage);
        //     }
        //    
        //     int EmmpCount = contributionsUpload.contributionsUploadTotal.EmployeeCount;
        //     decimal POBSTOT = contributionsUpload.contributionsUploadTotal.InsurableEarningsTotalPOBS;
        //     decimal APWCTOT = contributionsUpload.contributionsUploadTotal.BasicWCIFTotal;
        //
        //     try
        //     {
        //         string sourcedoc = DateTime.Now.ToString("ddMMyyyyHHmmss") + "-" + file.FileName;
        //         string batchNo = SsrNumber + "-" + DateTime.Now.ToString("ddMMyyyyHHmmss");
        //
        //         string Extension = Path.GetExtension(file.FileName);
        //         using (var memoryStream = new MemoryStream())
        //         {
        //             await file.CopyToAsync(memoryStream);
        //             byteFile = memoryStream.ToArray();
        //         };
        //
        //         AttachmentDto attachmentDto = new()
        //         {
        //             FileContent = byteFile,
        //             FileExtension = Extension,
        //             FileNameWithoutExtension = file.FileName.Replace(Extension, "")
        //         };
        //
        //         HttpContext.Session.SetString("File", JsonConvert.SerializeObject(attachmentDto));
        //         int ThisPeriod;
        //         decimal ThisNPSInsurableEarnings = 0;
        //         decimal ThisNPSContributions = 0;
        //         decimal ThisBasicWCIF = 0;
        //         decimal ThisActualInsurableEarnings;
        //         string ThisSSRNumber;
        //         DateTime ThisStartDate;
        //         DateTime ThisEndDate;
        //         DateTime ThisDOB;
        //
        //         int upPOBSempCount = 0;
        //         int upAPWCSempCount = 0;
        //         decimal upPOBSempAmount = 0;
        //         decimal upAPWCSempAmount = 0;
        //         int TotalRecords = 0;
        //         int TotalSuccess = 0;
        //         int TotalErrors = 0;
        //
        //         bool IsHeader = hasHdr;
        //
        //         bool success;
        //         bool successDOB;
        //         bool successStartdate;
        //
        //         if (Extension.Equals(".xls") | Extension.Equals(".xlsx"))
        //         {
        //             System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        //
        //             using (var stream = new MemoryStream())
        //             {
        //                 await file.CopyToAsync(stream);
        //                 stream.Position = 0;
        //                 using var reader = ExcelReaderFactory.CreateReader(stream);
        //                 var conf = new ExcelDataSetConfiguration
        //                 {
        //                     ConfigureDataTable = _ => new ExcelDataTableConfiguration
        //                     {
        //                     }
        //                 };
        //
        //                 var dataSet = reader.AsDataSet(conf);
        //                 var dataTable = dataSet.Tables[0];
        //
        //                 int columnCount = dataTable.Columns.Count;
        //
        //                 if (columnCount < 14)
        //                 {
        //                     //SaveNotificationRequestDto saveNotificationRequestDto = new()
        //                     //{
        //                     //    CreatedBy = currentUser,
        //                     //    IsRead = false,
        //                     //    Profile = "Employer",
        //                     //    RecipientUserName = currentUser,
        //                     //    Message = $"Failed to upload contributions for period {periodDate.ToString("YYMM")} and employer with SSR - {SsrNumber}. The contributions file supplied is not in the correct format, Please refer to help document for directions on how to upload P4 forms.",
        //                     //    Subject = "Contributions ubmission confirmation"
        //                     //};
        //                     //await _saveNotificationService.SaveAsync(saveNotificationRequestDto);
        //
        //                     ViewBag.ErrorMessage = "The contributions file supplied is not in the correct format, Please refer to help document for directions on how to upload P4 forms";
        //                     //Serilog.Log.Error($"Upload Contributions => {ViewBag.ErrorMessage}");
        //
        //                     bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, SsrNumber, periodDate.ToString("yyMM"),
        //                                                                     DateTime.Now, currentUser, "N", ViewBag.ErrorMessage, 0);
        //                     return JsonErrorResult(null, ViewBag.ErrorMessage);
        //                 }
        //
        //                 while (reader.Read()) //Each ROW
        //                 {
        //                     if (IsHeader == false)
        //                     {
        //                         string isOk = "True";
        //                         string errors = "";
        //                         string thisValidationType = "SSN";
        //                         ThisNPSContributions = 0;
        //                         ThisBasicWCIF = 0;
        //                         var p = new P4();
        //                         if (Convert.ToString(reader.GetValue(0)).Trim().Equals("") == false && Convert.ToString(reader.GetValue(4)).Trim().Equals("") == false)
        //                         {
        //                             try
        //                             {
        //                                 p.Currency = selectedCurrency;
        //                                 p.Rate = Convert.ToString(rate);
        //                                 ThisSSRNumber = Convert.ToString(reader.GetValue(0)).Trim().ToUpper();
        //                                 if (ThisSSRNumber.Equals(SsrNumber))
        //                                 {
        //                                     p.SsrNumber = ThisSSRNumber;
        //                                 }
        //                                 else
        //                                 {
        //                                     p.SsrNumber = ThisSSRNumber;
        //                                     errors += "*Invalid SSR, The SSR of employees you are uploading and your SSR must match. ";
        //                                     isOk = "False";
        //                                 }
        //
        //                                 p.WorksNumber = Convert.ToString(reader.GetValue(1));
        //                                 p.SSNNumber = Convert.ToString(reader.GetValue(2)).Replace(" ", "").Trim();
        //                                 if (p.SSNNumber.Equals(""))
        //                                 {
        //                                     thisValidationType = "NID";
        //                                 }
        //
        //                                 success = Int32.TryParse(Convert.ToString(reader.GetValue(4)), out ThisPeriod);
        //                                 if (success)
        //                                 {
        //
        //                                     if (ThisPeriod == Convert.ToInt32(periodDate.ToString("yyMM")))
        //                                     {
        //                                         p.Period = ThisPeriod.ToString();
        //                                     }
        //                                     else
        //                                     {
        //                                         p.Period = reader.GetValue(4).ToString();
        //                                         errors += "*This period mismatch, The period for this record is different from the declare upload period.";
        //                                         isOk = "False";
        //                                     }
        //                                 }
        //                                 else
        //                                 {
        //                                     p.Period = Convert.ToString(reader.GetValue(4));
        //                                     errors += "*Failed conversion of period value. ";
        //                                     isOk = "False";
        //                                 }
        //                                 successDOB = DateTime.TryParse(Convert.ToString(reader.GetValue(5))
        //                                     .Replace("-", "/"), out ThisDOB);
        //                                 if (successDOB)
        //                                 {
        //                                     p.BirthDate = ThisDOB.ToString("dd/MM/yyyy");
        //                                 }
        //                                 else
        //                                 {
        //                                     p.BirthDate = Convert.ToString(reader.GetValue(5));
        //                                     errors += "*Failed conversion of Birth Date to Date format.";
        //                                     isOk = "False";
        //                                 }
        //                                 p.Surname = Convert.ToString(reader.GetValue(6));
        //                                 p.FirstName = Convert.ToString(reader.GetValue(7));
        //
        //                                 successStartdate = DateTime.TryParse(Convert.ToString(reader.GetValue(8)).Replace(".", "/").Replace("-", "/"), out ThisStartDate);
        //                                 if (successStartdate)
        //                                 {
        //                                     p.StartDate = ThisStartDate.ToString("dd/MM/yyyy");
        //                                     int registrationOnStart = (ThisStartDate - commencementDate).Days;
        //                                     if (registrationOnStart < 0)
        //                                     {
        //                                         errors += "*Employee Start Date cannot be less than company Registration date.";
        //                                         isOk = "False";
        //                                     }
        //                                 }
        //                                 else
        //                                 {
        //                                     p.StartDate = Convert.ToString(reader.GetValue(8));
        //                                     errors += "*Failed conversion of Start Date to Date format.";
        //                                     isOk = "False";
        //                                 }
        //
        //
        //                                 if (successDOB == true && successStartdate == true)
        //                                 {
        //                                     var workingAge = ThisStartDate.Year - ThisDOB.Year;
        //                                     if (workingAge < 16)
        //                                     {
        //                                         errors += "*The minimum employment age is 16 years. ";
        //                                         isOk = "False";
        //                                     }
        //                                     if (workingAge < 0)
        //                                     {
        //                                         errors += "*Start date should not be less than date of birth. ";
        //                                         isOk = "False";
        //                                     }
        //                                 }
        //
        //                                 success = DateTime.TryParse(Convert.ToString(reader.GetValue(9)).Replace(".", "/").Replace("-", "/"), out ThisEndDate);
        //                                 if (success)
        //                                 {
        //                                     p.EndDate = ThisEndDate.ToString("dd/MM/yyyy");
        //                                 }
        //                                 else
        //                                 {
        //                                     p.EndDate = Convert.ToString(reader.GetValue(9));
        //                                     errors += "*Failed conversion of End Date to Date format. ";
        //                                     isOk = "False";
        //                                 }
        //
        //                                 success = decimal.TryParse(Convert.ToString(reader.GetValue(10)), out ThisNPSInsurableEarnings);
        //                                 if (success)
        //                                 {
        //                                     if (ThisNPSInsurableEarnings > pobsMaxInsEarn)
        //                                     {
        //                                         p.NPSInsurableEarnings = ThisNPSInsurableEarnings.ToString();
        //                                         errors += "*The POBS Insurable Earnings of " + ThisNPSInsurableEarnings + "  exceeds the maximum value expected of " + pobsMaxInsEarn + ". ";
        //                                         isOk = "False";
        //                                     }
        //                                     //else if (ThisNPSInsurableEarnings <= 0)
        //                                     //{
        //                                     //    errors += "*POBS Insurable Earnings amount should be greater than 0. ";
        //                                     //    isOk = "False";
        //                                     //}
        //                                     else
        //                                     {
        //                                         p.NPSInsurableEarnings = ThisNPSInsurableEarnings.ToString();
        //                                         p.ActualContribution = ((pobsRate / 100) * ThisNPSInsurableEarnings).ToString();
        //                                     }
        //                                 }
        //                                 else
        //                                 {
        //                                     p.NPSInsurableEarnings = Convert.ToString(reader.GetValue(10));
        //                                     errors += "*Failed conversion of NPS Insurable Earnings value. ";
        //                                     isOk = "False";
        //                                 }
        //
        //                                 success = decimal.TryParse(Convert.ToString(reader.GetValue(11)), out ThisNPSContributions);
        //                                 if (success)
        //                                 {
        //                                     decimal actualPobsContribution = Math.Round(((pobsRate / 100) * ThisNPSInsurableEarnings), 2);
        //                                     if (Math.Round(ThisNPSContributions, 2) != actualPobsContribution)
        //                                     {
        //                                         p.NPSContributions = Math.Round(ThisNPSContributions, 2).ToString();
        //                                         errors += "*The POBS Contribution of " + Math.Round(ThisNPSContributions, 2) + "  is not equal to the value expected of " + actualPobsContribution + ". ";
        //                                         isOk = "False";
        //                                     }
        //                                     else
        //                                     {
        //                                         p.NPSContributions = Math.Round(ThisNPSContributions, 2).ToString();
        //                                         p.ActualContribution = ((pobsRate / 100) * ThisNPSInsurableEarnings).ToString();
        //                                     }
        //                                     p.NPSContributionVariance = (Math.Round(((pobsRate / 100) * ThisNPSInsurableEarnings), 2) - ThisNPSContributions).ToString();
        //                                 }
        //                                 else
        //                                 {
        //                                     p.NPSContributions = Convert.ToString(reader.GetValue(11));
        //                                     errors += "*Failed conversion of NPS Contributions value. ";
        //                                     isOk = "False";
        //                                 }
        //
        //                                 success = decimal.TryParse(Convert.ToString(reader.GetValue(12)), out ThisBasicWCIF);
        //                                 if (success)
        //                                 {
        //                                     if (ThisBasicWCIF <= 0)
        //                                     {
        //                                         errors += "*The Basic WCIF amount should be greater than 0. ";
        //                                         isOk = "False";
        //                                     }
        //                                     p.BasicWCIF = Math.Round(ThisBasicWCIF).ToString();
        //                                 }
        //                                 else
        //                                 {
        //                                     p.BasicWCIF = Convert.ToString(reader.GetValue(12));
        //                                     errors += "*Failed conversion of Basic WCIF value. ";
        //                                     isOk = "False";
        //                                 }
        //                                 success = decimal.TryParse(Convert.ToString(reader.GetValue(13)), out ThisActualInsurableEarnings);
        //                                 if (success)
        //                                 {
        //                                     //if (ThisActualInsurableEarnings <= 0)
        //                                     //{
        //                                     //    errors += "*The Actual Insurable earnings amount should be greater than 0. ";
        //                                     //    isOk = "False";
        //                                     //}
        //                                     p.ActualInsurableEarnings = Math.Round(ThisActualInsurableEarnings).ToString();
        //                                 }
        //                                 else
        //                                 {
        //                                     p.ActualInsurableEarnings = Convert.ToString(reader.GetValue(13));
        //                                     errors += "*Failed conversion of Actual Insurable Earnings value. ";
        //                                     isOk = "False";
        //                                 }
        //                                 ContributionValidationResponseDto contributionValidationResponseDto = await
        //                                     _validateContributionsService.ValidateContributionAsync(p.SSNNumber, thisValidationType, SsrNumber, Convert.ToDateTime(p.StartDate),
        //                                     Convert.ToString(reader.GetValue(3)), p.NPSInsurableEarnings, periodDate.ToString("yyMM"));
        //                                 if (contributionValidationResponseDto.isOk.ToLower().Equals("true") )
        //                                 {
        //                                     p.NationalIDNumber = Convert.ToString(reader.GetValue(3));
        //                                     p.PersonBP = contributionValidationResponseDto.PersonBP;
        //                                     p.SSNNumber = contributionValidationResponseDto.SystemSSN;
        //                                 }
        //                                 else
        //                                 {
        //                                     if (contributionValidationResponseDto.PersonBP.Length <= 0) {
        //                                         success = idValidation.IsValidIdNumber(Convert.ToString(reader.GetValue(3)).Replace(" ", ""));
        //                                         if (success)
        //                                         {
        //                                             ContributionValidationResponseDto checkFormatedID = await
        //                                                 _validateContributionsService.ValidateContributionAsync(p.SSNNumber, thisValidationType, SsrNumber, Convert.ToDateTime(p.StartDate),
        //                                                 idValidation.FormatId(Convert.ToString(reader.GetValue(3)).Replace(" ", "")), p.NPSInsurableEarnings, periodDate.ToString("yyMM"));
        //                                             if (checkFormatedID.isOk.ToLower().Equals("true"))
        //                                             {
        //                                                 p.NationalIDNumber = idValidation.FormatId(Convert.ToString(reader.GetValue(3)).Replace(" ", ""));
        //                                                 p.PersonBP = checkFormatedID.PersonBP;
        //                                                 p.SSNNumber = checkFormatedID.SystemSSN;
        //                                             }
        //                                             else
        //                                             {
        //                                                 isOk = "False";
        //                                                 errors += String.Concat("*", checkFormatedID.Errors);
        //                                                 p.NationalIDNumber = Convert.ToString(reader.GetValue(3));
        //                                             }
        //                                         }
        //                                         else
        //                                         {
        //                                             p.NationalIDNumber = Convert.ToString(reader.GetValue(3));
        //                                             errors += "*National Identity number is not in the correct format.";
        //                                             isOk = "False";
        //                                         }
        //                                     } else {
        //
        //                                         p.NationalIDNumber = Convert.ToString(reader.GetValue(3));
        //                                         errors += String.Concat("*", contributionValidationResponseDto.Errors);
        //                                         isOk = "False";
        //                                     }
        //                                     
        //                                 }
        //                                 p.InsurableEarningsVariance = "0";
        //                             }
        //                             catch (Exception ex3)
        //                             {
        //                                 errors = errors + " " + Convert.ToString(ex3.Message);
        //                                 isOk = "False";
        //                             }
        //
        //                             p.IsOK = isOk;
        //                             if (isOk.Equals("True"))
        //                             {
        //                                 p.ErrMsg = "";
        //                                 TotalSuccess += 1;
        //                                 upPOBSempCount += 1;
        //                                 upAPWCSempCount += 1;
        //                                 upPOBSempAmount += ThisNPSInsurableEarnings;
        //                                 upAPWCSempAmount += ThisBasicWCIF;
        //                             }
        //                             else
        //                             {
        //                                 p.ErrMsg = errors;
        //                                 TotalErrors += 1;
        //                             }
        //                             p.BatchNo = batchNo;
        //                             p.SourceDoc = sourcedoc;
        //
        //                             p4.Add(p);
        //                             TotalRecords += 1;
        //                         }
        //                     }
        //                     IsHeader = false;
        //                 }
        //             }
        //         }
        //         else if (Extension.Equals(".csv"))
        //         {
        //             //using var streamReader = System.IO.File.OpenText(fileidentity);
        //             using var streamReader = new StreamReader(file.OpenReadStream());
        //             if (streamReader.ReadLine().Split(new[] { ',' }).Count() < 14)
        //             {
        //                 //SaveNotificationRequestDto saveNotificationRequestDto = new()
        //                 //{
        //                 //    CreatedBy = currentUser,
        //                 //    IsRead = false,
        //                 //    Profile = "Employer",
        //                 //    RecipientUserName = currentUser,
        //                 //    Message = $"Failed to upload contributions for period {periodDate.ToString("YYMM")} and employer with SSR - {SsrNumber}. The contributions file supplied is not in the correct format, Please refer to help document for directions on how to upload P4 forms.",
        //                 //    Subject = "Contributions ubmission confirmation"
        //                 //};
        //                 //await _saveNotificationService.SaveAsync(saveNotificationRequestDto);
        //
        //                 ViewBag.ErrorMessage = "The contributions file supplied is not in the correct format, Please refer to help document for directions on how to upload contributions";
        //                 // Serilog.Log.Error($"Upload Contributions => {ViewBag.ErrorMessage}");
        //                 bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, SsrNumber, periodDate.ToString("yyMM"),
        //                                                                     DateTime.Now, currentUser, "N", ViewBag.ErrorMessage, 0);
        //
        //                 return JsonErrorResult(null, ViewBag.ErrorMessage);
        //             }
        //             while (!streamReader.EndOfStream)
        //             {
        //                 if (IsHeader == false)
        //                 {
        //                     var line = streamReader.ReadLine();
        //                     var data = line.Split(new[] { ',' });
        //                     int columnCount = line.Split(new[] { ',' }).Count();
        //                     if (columnCount != 14)
        //                     {
        //
        //                     }
        //                     string isOk = "True";
        //                     string errors = "";
        //                     string thisValidationType = "SSN";
        //
        //                     P4 p = new();
        //
        //                     if (data[0].Trim().Equals("") == false && data[4].Trim().Equals("") == false)
        //                     {
        //                         try
        //                         {
        //                             p.Currency = selectedCurrency;
        //                             p.Rate = Convert.ToString(rate);
        //                             ThisSSRNumber = Convert.ToString(data[0]).ToUpper();
        //                             if (ThisSSRNumber.Equals(SsrNumber))
        //                             {
        //                                 p.SsrNumber = ThisSSRNumber;
        //                             }
        //                             else
        //                             {
        //                                 p.SsrNumber = ThisSSRNumber;
        //                                 errors += "*Invalid SSR, The SSR of employees you are uploading and your SSR must match. ";
        //                                 isOk = "False";
        //                             }
        //                             p.WorksNumber = Convert.ToString(data[1]);
        //                             p.SSNNumber = Convert.ToString(data[2]);
        //                             if (p.SSNNumber.Equals(""))
        //                             {
        //                                 thisValidationType = "NID";
        //                             }
        //
        //                             success = Int32.TryParse(Convert.ToString(data[4]), out ThisPeriod);
        //                             if (success)
        //                             {
        //                                 if (ThisPeriod == Convert.ToInt32(periodDate.ToString("yyMM")))
        //                                 {
        //                                     p.Period = ThisPeriod.ToString();
        //                                 }
        //                                 else
        //                                 {
        //                                     p.Period = data[4].ToString();
        //                                     errors += "*This period mismatch, The period for this record is different from the declare upload period.";
        //                                     isOk = "False";
        //                                 }
        //                             }
        //                             else
        //                             {
        //                                 p.Period = Convert.ToString(data[4]);
        //                                 errors += "*Failed conversion of period value. ";
        //                                 isOk = "False";
        //                             }
        //
        //                             successDOB = DateTime.TryParse(Convert.ToString(data[5]).Replace(".", "/").Replace("-", "/"), out ThisDOB);
        //                             if (successDOB)
        //                             {
        //                                 p.BirthDate = ThisDOB.ToString("dd/MM/yyyy");
        //                             }
        //                             else
        //                             {
        //                                 p.BirthDate = Convert.ToString(data[5]);
        //                                 errors += "*Failed conversion of Start Date to Date format. ";
        //                                 isOk = "False";
        //                             }
        //
        //                             p.Surname = Convert.ToString(data[6]);
        //                             p.FirstName = Convert.ToString(data[7]);
        //                             successStartdate = DateTime.TryParse(Convert.ToString(data[8]).Replace(".", "/").Replace("-", "/"), out ThisStartDate);
        //                             if (successStartdate)
        //                             {
        //                                 p.StartDate = ThisStartDate.ToString("dd/MM/yyyy");
        //                                 int registrationOnStart = (ThisStartDate - commencementDate).Days;
        //                                 if (registrationOnStart < 0)
        //                                 {
        //                                     errors += "*Employee Start Date cannot be less than company Registration date.";
        //                                     isOk = "False";
        //                                 }
        //                             }
        //                             else
        //                             {
        //                                 p.StartDate = Convert.ToString(data[8]);
        //                                 errors += "*Failed conversion of Start Date to Date format. ";
        //                                 isOk = "False";
        //                             }
        //                             if (successDOB == true && successStartdate == true)
        //                             {
        //                                 var workingAge = ThisStartDate.Year - ThisDOB.Year;
        //                                 if (workingAge < 16)
        //                                 {
        //                                     errors += "*The minimum employment age is 16 years. ";
        //                                     isOk = "False";
        //                                 }
        //                                 if (workingAge < 0)
        //                                 {
        //                                     errors += "*Start date should not be less than date of birth. ";
        //                                     isOk = "False";
        //                                 }
        //                             }
        //
        //                             success = DateTime.TryParse(Convert.ToString(data[9]).Replace(".", "/").Replace("-", "/"), out ThisEndDate);
        //                             if (success)
        //                             {
        //                                 p.EndDate = ThisEndDate.ToString("dd/MM/yyyy");
        //                             }
        //                             else
        //                             {
        //                                 p.EndDate = Convert.ToString(data[9]);
        //                                 errors += "*Failed conversion of End Date to Date format. ";
        //                                 isOk = "False";
        //                             }
        //
        //                             success = decimal.TryParse(Convert.ToString(data[10]), out ThisNPSInsurableEarnings);
        //                             if (success)
        //                             {
        //                                 if (ThisNPSInsurableEarnings > pobsMaxInsEarn)
        //                                 {
        //                                     p.NPSInsurableEarnings = Math.Round(ThisNPSInsurableEarnings).ToString();
        //                                     errors += "*The POBS Insurable Earnings of " + Math.Round(ThisNPSInsurableEarnings) + "  exceeds the maximum value expected of " + Math.Round(pobsMaxInsEarn) + ". ";
        //                                     isOk = "False";
        //                                 }
        //                                 //else if (ThisNPSInsurableEarnings <= 0)
        //                                 //{
        //                                 //    errors += "*The POBS Insurable Earnings amount should be greater than 0. ";
        //                                 //    isOk = "False";
        //                                 //}
        //                                 else
        //                                 {
        //                                     p.NPSInsurableEarnings = Math.Round(ThisNPSInsurableEarnings).ToString();
        //                                     p.ActualContribution = (Math.Round((pobsRate / 100) * ThisNPSInsurableEarnings)).ToString();
        //                                 }
        //                             }
        //                             else
        //                             {
        //                                 p.NPSInsurableEarnings = Convert.ToString(data[10]);
        //                                 errors += "*Failed conversion of NPS Insurable Earnings value. ";
        //                                 isOk = "False";
        //                             }
        //
        //                             success = decimal.TryParse(Convert.ToString(data[11]), out ThisNPSContributions);
        //                             if (success)
        //                             {
        //                                 decimal actualPobsContribution = Math.Round(((pobsRate / 100) * ThisNPSInsurableEarnings), 2);
        //                                 if (Math.Round(ThisNPSContributions, 2) != actualPobsContribution)
        //                                 {
        //                                     p.NPSContributions = Math.Round(ThisNPSContributions, 2).ToString();
        //                                     errors += "*The POBS Contribution of " + Math.Round(ThisNPSContributions, 2) + "  is not equal to the value expected of " + actualPobsContribution + ". ";
        //                                     isOk = "False";
        //                                 }
        //                                 else
        //                                 {
        //                                     p.NPSContributions = Math.Round(ThisNPSContributions, 2).ToString();
        //                                     p.ActualContribution = ((pobsRate / 100) * ThisNPSInsurableEarnings).ToString();
        //                                 }
        //                                 p.NPSContributionVariance = (Math.Round(((pobsRate / 100) * ThisNPSInsurableEarnings), 2) - ThisNPSContributions).ToString();
        //                             }
        //                             else
        //                             {
        //                                 p.NPSContributions = Convert.ToString(data[11]);
        //                                 errors += "*Failed conversion of NPS Contributions value. ";
        //                                 isOk = "False";
        //                             }
        //                             success = decimal.TryParse(Convert.ToString(data[12]), out ThisBasicWCIF);
        //                             if (success)
        //                             {
        //                                 if (ThisBasicWCIF <= 0)
        //                                 {
        //                                     errors += "*The Basic WCIF amount should be greater than 0. ";
        //                                     isOk = "False";
        //                                 }
        //                                 p.BasicWCIF = Math.Round(ThisBasicWCIF).ToString();
        //                             }
        //                             else
        //                             {
        //                                 p.BasicWCIF = Convert.ToString(data[12]);
        //                                 errors += "*Failed conversion of Basic WCIF value. ";
        //                                 isOk = "False";
        //                             }
        //
        //                             success = decimal.TryParse(Convert.ToString(data[13]), out ThisActualInsurableEarnings);
        //                             if (success)
        //                             {
        //                                 //if (ThisActualInsurableEarnings <= 0)
        //                                 //{
        //                                 //    errors += "*The Actual Insurable earnings amount should be greater than 0. ";
        //                                 //    isOk = "False";
        //                                 //}
        //                                 p.ActualInsurableEarnings = Math.Round(ThisActualInsurableEarnings).ToString();
        //                             }
        //                             else
        //                             {
        //                                 p.ActualInsurableEarnings = Convert.ToString(data[13]);
        //                                 errors += "*Failed conversion of Actual Insurable Earnings value. ";
        //                                 isOk = "False";
        //                             }
        //                             p.InsurableEarningsVariance = "0";
        //                             ContributionValidationResponseDto contributionValidationResponseDto = await
        //                                     _validateContributionsService.ValidateContributionAsync(p.SSNNumber, thisValidationType, SsrNumber, Convert.ToDateTime(p.StartDate),
        //                                     Convert.ToString(data[3]), p.NPSInsurableEarnings, periodDate.ToString("yyMM"));
        //                             if (contributionValidationResponseDto.isOk.ToLower().Equals("true"))
        //                             {
        //                                 p.NationalIDNumber = Convert.ToString(data[3]);
        //                                 p.PersonBP = contributionValidationResponseDto.PersonBP;
        //                                 p.SSNNumber = contributionValidationResponseDto.SystemSSN;
        //                             }
        //                             else
        //                             {
        //                                 success = idValidation.IsValidIdNumber(Convert.ToString(data[3]).Replace(" ", ""));
        //                                 if (success)
        //                                 {
        //                                     ContributionValidationResponseDto checkFormatedID = await
        //                                         _validateContributionsService.ValidateContributionAsync(p.SSNNumber, thisValidationType, SsrNumber, Convert.ToDateTime(p.StartDate),
        //                                         idValidation.FormatId(Convert.ToString(data[3]).Replace(" ", "")), p.NPSInsurableEarnings, periodDate.ToString("yyMM"));
        //                                     if (checkFormatedID.isOk.ToLower().Equals("true"))
        //                                     {
        //                                         p.NationalIDNumber = idValidation.FormatId(Convert.ToString(data[3]).Replace(" ", ""));
        //                                         p.PersonBP = checkFormatedID.PersonBP;
        //                                         p.SSNNumber = checkFormatedID.SystemSSN;
        //                                     }
        //                                     else
        //                                     {
        //                                         isOk = "False";
        //                                         errors += String.Concat("*", checkFormatedID.Errors);
        //                                         p.NationalIDNumber = Convert.ToString(data[3]);
        //                                     }
        //                                 }
        //                                 else
        //                                 {
        //                                     p.NationalIDNumber = Convert.ToString(data[3]);
        //                                     errors += "*National Identity number is not in the correct format.";
        //                                     isOk = "False";
        //                                 }
        //                             }
        //                         }
        //                         catch (Exception ex3)
        //                         {
        //                             errors = errors + " " + Convert.ToString(ex3.Message);
        //                             isOk = "False";
        //                         }
        //                         p.IsOK = isOk;
        //                         if (isOk.Equals("True"))
        //                         {
        //                             p.ErrMsg = "";
        //                             TotalSuccess += 1;
        //                             upPOBSempCount += 1;
        //                             upAPWCSempCount += 1;
        //                             upPOBSempAmount += ThisNPSInsurableEarnings;
        //                             upAPWCSempAmount += ThisBasicWCIF;
        //                         }
        //                         else
        //                         {
        //                             p.ErrMsg = errors;
        //                             TotalErrors += 1;
        //                         }
        //
        //                         p.BatchNo = batchNo;
        //                         p.SourceDoc = sourcedoc;
        //
        //                         p4.Add(p);
        //                         TotalRecords += 1;
        //                     }
        //                 }
        //                 IsHeader = false;
        //             }
        //         }
        //         else
        //         {
        //             ViewBag.ErrorMessage = "Invalid file format, Recommend formats are .csv/.xls/.xlsx. Please refer to help document for directions on how to upload P4 forms";
        //             bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, SsrNumber, periodDate.ToString("yyMM"),
        //                                                                    DateTime.Now, currentUser, "N", ViewBag.ErrorMessage, 0);
        //             return JsonErrorResult(null, ViewBag.ErrorMessage);
        //         }
        //
        //         //ViewData["LOCK"] = "FALSE";
        //         decimal percSuccess = (decimal)TotalSuccess / TotalRecords * 100;
        //         //ViewData["POBSEE"] = upPOBSempCount;
        //         //ViewData["APWCSEE"] = upAPWCSempCount;
        //         //ViewData["POBSAMOUNT"] = upPOBSempAmount;
        //         //ViewData["APWCSAMOUNT"] = upAPWCSempAmount;
        //         //ViewData["TOTALSUCCESS"] = TotalSuccess;
        //         //ViewData["TOTALERRORS"] = TotalErrors;
        //         //ViewData["TOTALREC"] = TotalRecords;
        //         //ViewData["BATCHNO"] = batchNo;
        //
        //         //ViewData["Percentage"] = (int)percSuccess + "%";
        //         //if (percSuccess < 100)
        //         //{
        //         //    ViewData["LOCK"] = "TRUE";
        //         //    ViewData["ERROR"] = @"The file contains " + TotalErrors + " records with errors, hover on the 'False' text for a particular record to view the errors. Please correct the red flagged records and try again!!. ";
        //         //}
        //         //else ViewData["ERROR"] = "";
        //
        //         //if (upPOBSempCount + EmmpCount > pobsEmp && pobsEmp >= wcifEmp)
        //         //{
        //         //    ViewData["LOCK"] = "TRUE";
        //         //    ViewData["ERRORPOBSCOUNT"] = $"Number of employees already submitted ({EmmpCount}) and the current count of ({upPOBSempCount}) for POBS exceeds the declared number.";
        //         //}
        //         //else ViewData["ERRORPOBSCOUNT"] = "";
        //
        //         //if (upAPWCSempCount + EmmpCount > wcifEmp && pobsEmp <= wcifEmp)
        //         //{
        //         //    ViewData["LOCK"] = "TRUE";
        //         //    ViewData["ERRORAPWCSCOUNT"] = $"Number of employees already submitted ({EmmpCount}) and the current count of ({upAPWCSempCount}) for APWCS exceeds the declared number.";
        //         //}
        //         //else ViewData["ERRORAPWCSCOUNT"] = "";
        //
        //         //if (Math.Round(upPOBSempAmount + POBSTOT, 2) > Math.Round(pobsAmount, 2))
        //         //{
        //         //    ViewData["LOCK"] = "TRUE";
        //         //    ViewData["ERRORPOBSAMNT"] = $"Amount for POBS already submitted ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", POBSTOT)}) and the current amount of ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", upPOBSempAmount)})  exceeds the declared amount ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", Math.Round(pobsAmount, 2))}).";
        //         //}
        //         //else ViewData["ERRORPOBSAMNT"] = "";
        //
        //         //if (Math.Round(upAPWCSempAmount + APWCTOT, 2) > Math.Round(wcifAmount, 2))
        //         //{
        //         //    ViewData["LOCK"] = "TRUE";
        //         //    ViewData["ERRORAPWCSAMNT"] = $"Amount for APWCS already submitted ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", APWCTOT)}) and the current amount of ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", upAPWCSempAmount)}) exceeds the declared amount ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", Math.Round(wcifAmount, 2))}).";
        //         //}
        //         //else ViewData["ERRORAPWCSAMNT"] = "";
        //         //Serilog.Log.Information($"Upload Contribution => Validated file name {file.FileName} for SSR {SsrNumber}.");
        //         //return View("Validations", p4);
        //
        //         //if(TotalErrors > 0)
        //         //{
        //         //    string errorMessage = "Failed to upload contribution ";
        //         //    bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, SsrNumber, periodDate.ToString("yyMM"),
        //         //                                                           DateTime.Now, currentUser, "N", ViewBag.ErrorMessage, TotalRecords);
        //         //}
        //
        //
        //         ContributionPreviewResponseDto contributionPreviewResponseDto = new()
        //         {
        //             SuccessStatus = "true",
        //             EmmpCount = EmmpCount,
        //             pobsEmp = pobsEmp,
        //             wcifEmp = wcifEmp,
        //             pobsAmount = pobsAmount,
        //             wcifAmount = wcifAmount,
        //             POBSTOT = POBSTOT,
        //             APWCTOT = APWCTOT,
        //             percSuccess = percSuccess,
        //             upPOBSempCount = upPOBSempCount,
        //             upAPWCSempCount = upAPWCSempCount,
        //             upAPWCSempAmount = upAPWCSempAmount,
        //             upPOBSempAmount = upPOBSempAmount,
        //             TotalSuccess = TotalSuccess,
        //             TotalErrors = TotalErrors,
        //             TotalRecords = TotalRecords,
        //             batchNo = batchNo,
        //             Message = "Success",
        //             data = p4
        //         };
        //
        //         HttpContext.Session.SetString("ContributionData", JsonConvert.SerializeObject(contributionPreviewResponseDto));
        //         return JsonSuccessResult(contributionPreviewResponseDto);
        //
        //     }
        //     catch (Exception exception)
        //     {
        //         string msg = $"An error has occurred, Please refer to help document for directions on how to upload P4 forms. {exception.Message}";
        //
        //         //Serilog.Log.Error($"Upload Contribution => {msg}");
        //         ViewBag.ErrorMessage = msg;
        //         bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, SsrNumber, periodDate.ToString("yyMM"), 
        //                                                                    DateTime.Now, currentUser, "N", msg, 0);
        //         return JsonErrorResult(null, msg);
        //         
        //     }
        // }

        public JsonResult JsonSuccessResult(ContributionPreviewResponseDto contributionPreviewResponseDto)
        {
            return Json(contributionPreviewResponseDto);
        }

        public JsonResult JsonErrorResult(List<P4> p4, string message)
        {
            return Json(new ContributionPreviewResponseDto
            {
                SuccessStatus = "false",
                EmmpCount = 0,
                pobsEmp = 0,
                wcifEmp = 0,
                pobsAmount = 0,
                wcifAmount = 0,
                POBSTOT = 0,
                APWCTOT = 0,
                percSuccess = 0,
                upPOBSempCount = 0,
                upAPWCSempCount = 0,
                upAPWCSempAmount = 0,
                upPOBSempAmount = 0,
                TotalSuccess = 0,
                TotalErrors = 0,
                TotalRecords = 0,
                batchNo = string.Empty,
                Message = message,
                data = p4
            });

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveRecords([FromBody] List<P4> p4data)
        {
            List<P4Output> OutputP4 = new();
            AttachmentDto attachmentDto = JsonConvert.DeserializeObject<AttachmentDto>(HttpContext.Session.GetString("File"));
            int totalRecords = p4data.Count;
            int totalSuccess = 0;
            int totalFailure = 0;
            string batchNum = "";
            var SSRNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
            CurrentEmployer currentEmployer = await _findEmployeeService.GetCurrentEmployerDetails(SSRNumber);
            var UserName = _userManager.GetUserAsync(HttpContext.User).Result.UserName;
            var FullName = string.Concat(_userManager.GetUserAsync(HttpContext.User).Result.FirstName, " ", _userManager.GetUserAsync(HttpContext.User).Result.LastName);
            string uploadPeriod = string.Empty;
            _logService.LoadUser(UserName, SSRNumber);
            for (int i = 0; i < p4data.Count; i++)
            {
                var p = new P4Output();
                if (i == 0)
                {
                    uploadPeriod = p4data[i].Period;
                    if (await _saveContributionsService.AttachFileAsync(attachmentDto, p4data[i].BatchNo, "", "", UserName) == false)
                    {
                        break;
                    }
                }
                else batchNum = p4data[i].BatchNo;
                string errors = "";
                bool success = false;
                if (p4data[i].IsOK.Contains("btn btn-xs btn-success") && p4data[i].IsOK.Contains("Yes"))
                {
                    StatusResponse statusResponse = await _saveContributionsService.SaveContributionAsync(p4data[i], UserName, "PORTAL");
                    if (statusResponse.IsSuccessful) success = true;
                    else
                    {
                        success = false;
                        errors = errors + " * " + statusResponse.Message;
                    }
                }
                p.SSRNumber = p4data[i].SSRNumber;
                p.SSNNumber = p4data[i].SSNNumber;
                p.PersonBP = p4data[i].PersonBP;
                p.WorksNumber = p4data[i].WorksNumber;
                p.NationalIDNumber = p4data[i].NationalIDNumber;
                p.Period = p4data[i].Period;
                p.BirthDate = p4data[i].BirthDate;
                p.Surname = p4data[i].Surname;
                p.FirstName = p4data[i].FirstName;
                p.StartDate = p4data[i].StartDate;
                p.EndDate = p4data[i].EndDate;
                p.NPSInsurableEarnings = p4data[i].NPSInsurableEarnings;
                p.NPSContributions = p4data[i].NPSContributions;
                p.BasicWCIF = p4data[i].NPSContributions;
                p.ActualInsurableEarnings = p4data[i].ActualInsurableEarnings;
                if (success == true)
                {
                    p.IsOK = "True";
                    totalSuccess += 1;
                    p.ErrMsg = p4data[i].ErrMsg;
                }
                else
                {
                    p.IsOK = "False";
                    totalFailure += 1;
                    p.ErrMsg = p4data[i].ErrMsg + " * " + errors;
                }

                p.BatchNo = p4data[i].BatchNo;
                p.SourceDoc = p4data[i].SourceDoc;
                OutputP4.Add(p);
            }

            decimal percSuccess = (decimal)totalSuccess / totalRecords * 100;

            ViewData["Percentage"] = (int)percSuccess + "%";
            ViewData["TOTALUPSUCCESS"] = totalSuccess;
            ViewData["TOTALUPERRORS"] = totalFailure;
            ViewData["TOTALUPREC"] = totalRecords;
            ViewData["UPBATCHNO"] = batchNum;
            ViewData["sPercentage"] = (int)percSuccess + "%";

            if (totalFailure > 0)
            {
                ViewData["ERRMSG"] = "Failed to upload : " + totalFailure + " record(s). Please correct the error(s) in a new file and try again";
                bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, SSRNumber, uploadPeriod,
                    DateTime.Now, UserName, "N", ViewBag.ErrorMessage, totalRecords);

                //Serilog.Log.Information($"Save Contributions => {ViewData["ERRMSG"]}");
            }
            else
            {
                ViewData["ERRMSG"] = "";
                //Serilog.Log.Information($"Save Contributions => Successfully saved {totalSuccess} records.");
            }
            HttpContext.Session.Remove("File");

            if (percSuccess > 0)
            {
                string phoneNumber = _userManager.GetUserAsync(HttpContext.User).Result.PhoneNumber;
                if (NullToString(phoneNumber).Length > 0)
                {
                    string message = $"{uploadPeriod} Monthly contributions for company with SSR {SSRNumber} have been successfully uploaded."
                                     + "Visit selfservice@nssa.org.zw to view more details.";
                    bool saveContributionSubmission = await _saveContributionsService.SaveContributionSubmission(currentEmployer.BusinessPartnerNumber, SSRNumber, uploadPeriod,
                        DateTime.Now, UserName, "Y", message, totalRecords);


                    SendSmsRequestDto sendSmsRequestDto = new()
                    {
                        BusinessPartnerNumber = 0,
                        DestinationMobileNumber = phoneNumber,
                        MessageProcess = "Contributions submission confirmation",
                        MessageSource = "Portal",
                        BatchNumber = phoneNumber + DateTime.Now.ToString("ddMMyyyyHHmmss"),
                        SmsMessage = message,
                        Username = UserName
                    };

                    await _sendSmsService.SendSms(sendSmsRequestDto);
                }

                string emailBody = $"<h4>Hello " + FullName + ", </h4> <br>" +
                                   $"<h4>{uploadPeriod} Monthly contributions for company with SSR {SSRNumber} have been successfully uploaded,</h4>" +
                                   $"<h4> Visit <a href = 'selfservice@nssa.org.zw'>selfservice@nssa.org.zw</a> to view more details.</h4> <br />";
                SaveNotificationRequestDto saveNotificationRequestDto = new()
                {
                    CreatedBy = UserName,
                    IsRead = false,
                    Profile = "Employer",
                    RecipientUserName = UserName,
                    Message = $"{uploadPeriod} Monthly contributions for company with SSR {SSRNumber} have been successfully uploaded",
                    Subject = "Contributions ubmission confirmation"
                };
                await _saveNotificationService.SaveAsync(saveNotificationRequestDto);

                //await _sendEmailService.Sendmail(UserName, emailBody, FullName, "Contributions submission confirmation");
            }

            return PartialView("_Results", OutputP4);
        }

        public string NullToString(string value)
        {
            return value == null ? string.Empty : value;
        }

        private string  getMonthName(string period)
        {
            return CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(Convert.ToInt32(period.Substring(2, 2)));
        }

        private string getYear(string period)
        {
            int yr = Convert.ToInt32(period.Substring(0, 2));
            if (yr < 94)
                return string.Concat("20", yr);
            else
                return string.Concat("19", yr);
        }


        [HttpGet]
        public IActionResult ContributionsStatistic()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UploadHistoryAsync()
        {
            string SSRNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
            List<ContibutionUploadHistory> contibutionUploadHistories = await _findContributionsService.GetContributionsHistoryAsync(SSRNumber);
            return View(contibutionUploadHistories);
        }

        [HttpPost]
        public async Task<JsonResult> GetContributionUploadStatisticPerYear(string Year)
        {
            try
            {
                string SSR = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
                List<AnnualContributionStatistic> statistic = await _findContributionsUploadStatisticsService.GetAnnualContributionStatistic(SSR, Year);

                string[] MonthNames = statistic.Select(m => m.MonthName).ToArray();
                int[] declaredContributions = statistic.Select(m => m.DeclaredContributions).ToArray();
                int[] uploadedContrbutions = statistic.Select(m => m.UploadedContributions).ToArray();

                List<Dataset> datasets = new();

                Dataset declaredContributionsDataset = new()
                {
                    label = "Declared Contributions",
                    backgroundColor = "rgba(60,141,188,0.9)",
                    borderColor = "rgba(60,141,188,0.8)",
                    pointRadius = false,
                    pointColor = "#3b8bba",
                    pointStrokeColor = "rgba(60,141,188,1)",
                    pointHighlightFill = "#fff",
                    pointHighlightStroke = "rgba(60,141,188,1)",
                    data = declaredContributions,
                };
                datasets.Add(declaredContributionsDataset);

                Dataset uploadedContributionsDataset = new()
                {
                    label = "Uploaded Contributions",
                    backgroundColor = "rgba(210, 214, 222, 1)",
                    borderColor = "rgba(210, 214, 222, 1)",
                    pointRadius = false,
                    pointColor = "rgba(210, 214, 222, 1)",
                    pointStrokeColor = "#c1c7d1",
                    pointHighlightFill = "#fff",
                    pointHighlightStroke = "rgba(220,220,220,1)",
                    data = uploadedContrbutions
                };
                datasets.Add(uploadedContributionsDataset);

                Rootobject rootobject = new();
                rootobject.labels = MonthNames;
                rootobject.datasets = datasets.ToArray();

                return Json(rootobject);
            }
            catch (Exception)
            {
                return null;
            }
        }

    }
}