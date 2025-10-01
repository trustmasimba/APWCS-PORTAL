using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Areas.Identity.Data;
using Portal.Claims.Dtos;
using Portal.ComplianceCertificate.Services;
using Portal.ComplianceCertificates.Dtos;
using Portal.E_Commerce.Dtos;
using Portal.E_Commerce.Models;
using Portal.E_Commerce.Services;
using Portal.EmployerDetails.Models;
using Portal.EmployerDetails.Services.Find;
using Portal.ManageEmployments.Services.Find;
using Portal.SelectLists.Models;
using Portal.SelectLists.Services.Find;
using Portal.Services.Currency.GetCurrencyDropDownElements;
using Portal.Services.GetBaseCurrency;
using Portal.Services.GetEmployerClearanceCertificateClosingBalance;
using Portal.Services.GetEmployerClosingBalance;
using Portal.Services.GetEmployerClosingBalance.Dtos;

namespace Portal.Controllers
{
    [Authorize(Roles = "Administrator,User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class DisplayEmployerBalanceController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ECommerceApiSettings _eCommerceApiSettings;
        private readonly IFindEmployerServices _findEmployerServices;
        private readonly IFindSelectListService _findSelectListService;
        private readonly IPrepareCheckoutService _prepareCheckoutService;
        private readonly IGetBaseCurrencyService _getBaseCurrencyService;
        private readonly ICheckPaymentStatusService _checkPaymentStatusService;
        private readonly IGenerateCertificateService _generateCertificateService;
        private readonly IGetEmployerClosingBalanceService _getEmployerClosingBalanceService;
        private readonly IGetEmployerClearanceCertificateClosingBalanceService _getEmployerClearanceCertificateClosingBalanceService;
        private readonly IGetCurrencyDropDownElementsService _getCurrencyDropDownElementsService;

        public DisplayEmployerBalanceController(
            ILogger<HomeController> logger,
            IFindEmployeeService findEmployeeService,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor, 
            IFindEmployerServices findEmployerServices,
            IFindSelectListService findSelectListService,
            IGetBaseCurrencyService getBaseCurrencyService,
            IPrepareCheckoutService prepareCheckoutService,
            IOptions<ECommerceApiSettings> eCommerceApiSettings,
            ICheckPaymentStatusService checkPaymentStatusService,
            IGenerateCertificateService generateCertificateService,
            IGetEmployerClosingBalanceService getEmployerClosingBalanceService,
             IGetEmployerClearanceCertificateClosingBalanceService getEmployerClearanceCertificateClosingBalanceService,
            IGetCurrencyDropDownElementsService getCurrencyDropDownElementsService)
        {
            _logger = logger;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _findEmployerServices = findEmployerServices;
            _findSelectListService = findSelectListService;
            _getBaseCurrencyService = getBaseCurrencyService;
            _prepareCheckoutService = prepareCheckoutService;
            _eCommerceApiSettings = eCommerceApiSettings.Value;
            _checkPaymentStatusService = checkPaymentStatusService;
            _generateCertificateService = generateCertificateService;
            _getEmployerClosingBalanceService = getEmployerClosingBalanceService;
            _getEmployerClearanceCertificateClosingBalanceService = getEmployerClearanceCertificateClosingBalanceService;
            _getCurrencyDropDownElementsService = getCurrencyDropDownElementsService;
        }

        public async Task<IActionResult> Index()
        {
            List<Currency> currencies = await _findSelectListService.GetActiveCurrencies();
            ViewBag.currency = new SelectList(currencies, "CurrencyName", "CurrencyName");
            
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;

            if (ssrNumber is null)
            {
                throw new ApplicationException("SSRNumber not found");
            }

            _httpContextAccessor.HttpContext?.Session.SetString("employerSsrNumber", ssrNumber);

            CurrentEmployer currentEmployer = await _findEmployerServices.GetCurrentEmployerDetails(ssrNumber);

            string baseCurrency = await _getBaseCurrencyService.GetBaseCurrency();

            EmployerClosingBalanceResponseDto employerClosingBalanceResponseDto = await
                _getEmployerClosingBalanceService.GetEmployerClosingBalance(new EmployerClosingBalanceRequestDto
            {
                ToCurrency = "ZIG",
                SchemeType = "POBS",
                EndDate = DateTime.Now,
                StartDate = DateTime.Now,
                BaseCurrency = baseCurrency,
                BusinessPartnerNumber = currentEmployer.BusinessPartnerNumber
            });

            return View(employerClosingBalanceResponseDto);
        }

        [HttpPost]
        public async Task<JsonResult> GetEmployerBalanceByCurrency(string currency)
        {
            string baseCurrency = await _getBaseCurrencyService.GetBaseCurrency();
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;
            CurrentEmployer currentEmployer = await _findEmployerServices.GetCurrentEmployerDetails(ssrNumber);
            
            EmployerClosingBalanceResponseDto employerClosingBalanceResponseDto = await
                _getEmployerClosingBalanceService.GetEmployerClosingBalance(new EmployerClosingBalanceRequestDto
                {
                    ToCurrency = currency,
                    SchemeType = "POBS",
                    EndDate = DateTime.Now,
                    StartDate = DateTime.Now,
                    BaseCurrency = baseCurrency,
                    BusinessPartnerNumber = currentEmployer.BusinessPartnerNumber
                });
            
            employerClosingBalanceResponseDto.Currency = currency;

            return Json(employerClosingBalanceResponseDto);
        }

        


        [HttpPost]
        public async Task<JsonResult> GetEmployerClearanceCertificateBalanceByCurrency(string currency)
        {
            string baseCurrency = await _getBaseCurrencyService.GetBaseCurrency();
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;
            CurrentEmployer currentEmployer = await _findEmployerServices.GetCurrentEmployerDetails(ssrNumber);

            EmployerClearanceCertificateClosingBalanceResponseDto employerClearanceCertificateClosingBalanceResponseDto = await
                _getEmployerClearanceCertificateClosingBalanceService.GetEmployerClearanceCertificateClosingBalance(new EmployerClearanceCertificateClosingBalanceRequestDto
                {
                    Currency = currency,
                    SchemeType = "POBS",
                    EndDate = DateTime.Now,
                    StartDate = DateTime.Now,
                  
                    BusinessPartnerNumber = currentEmployer.BusinessPartnerNumber
                });

           employerClearanceCertificateClosingBalanceResponseDto.Currency = currency;


            return Json(employerClearanceCertificateClosingBalanceResponseDto);
        }



        //public DateTime StartDate { get; set; }
        //public DateTime EndDate { get; set; }
        //public string SchemeType { get; set; }
        //public string Currency { get; set; }
        //public long BusinessPartnerNumber { get; set; }






        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public async Task<IActionResult> GetPaymentDetails()
        {
            string username = _userManager.GetUserAsync(HttpContext.User).Result?.UserName;
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;

            _httpContextAccessor.HttpContext?.Session.SetString("employerSsrNumber", ssrNumber);

            ComplianceCertificateResponseDto complianceCertificateResponseDto =
                await _generateCertificateService.GetCertificateAsync(ssrNumber, username,"ZIG");

            // return View(complianceCertificateResponseDto);

            return View(new BeneficiaryBankDropDownElements
            {
                BanksDropDownElements = null,
                ComplianceCertificateErrorList = complianceCertificateResponseDto.ErrorList is null
                    ? "Your account is paid up"
                    : complianceCertificateResponseDto.ErrorList[0],
                CurrenciesDropDownElements = _getCurrencyDropDownElementsService.GetCurrencyDropDownElements()
            });
        }

        [HttpGet]
        public async Task<IActionResult> MakePayment()
        {
            string username = _userManager.GetUserAsync(HttpContext.User).Result?.UserName;
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;

            _httpContextAccessor.HttpContext?.Session.SetString("employerSsrNumber", ssrNumber);

            ComplianceCertificateResponseDto complianceCertificateResponseDto =
                await _generateCertificateService.GetCertificateAsync(ssrNumber, username,"ZIG");

            return View("GetPaymentDetails", new BeneficiaryBankDropDownElements
            {
                BanksDropDownElements = null,
                ComplianceCertificateErrorList = complianceCertificateResponseDto.ErrorList is null
                    ? "Your account is paid up"
                    : complianceCertificateResponseDto.ErrorList[0],
                CurrenciesDropDownElements = _getCurrencyDropDownElementsService.GetCurrencyDropDownElements()
            });
        }

        [HttpPost]
        public IActionResult ProcessPaymentDetails(string currency, decimal apwcsAmount, decimal pobsAmount)
        {
            //Home/ProcessPaymentDetails?totalAmount=12.88&currency=ZWL&ssrNumber=123456T&apwcsAmount=6.44&pobsAmount=6.44&returnUrl=https://localhost:44375/Home/CheckPaymentStatus

            string transactionCurrency = currency.ToLower().Equals("zig") ? "ZWL" : currency.ToUpper();

            decimal totalAmount = pobsAmount + apwcsAmount;
            string returnUrl = _eCommerceApiSettings.BaseUrl + "DisplayEmployerBalance/CheckPaymentStatus";
            string ssrNumber = _httpContextAccessor.HttpContext?.Session.GetString("employerSsrNumber");

            PaymentRequestDto paymentRequestDto = new()
            {
                SourceBankName = "",
                ReturnUrl = returnUrl,
                SsrNumber = ssrNumber,
                TotalPaid = totalAmount,
                Reference = "REFERENCE",
                PobsAmount = pobsAmount,
                ValueDate = DateTime.Now,
                ApwcsAmount = apwcsAmount,
                DateCreated = DateTime.Now,
                DestinationBankName = "NBS",
                SourceBankAccountNumber = "",
                Currency = transactionCurrency.ToString(),
                DestinationBankAccountNumber = _eCommerceApiSettings.AccountNumber
            };

            CheckoutResponseDto checkoutResponseDto = _prepareCheckoutService.PrepareCheckout(paymentRequestDto);
            return View("MakePayment", checkoutResponseDto);
        }

        [HttpGet]
        public async Task<IActionResult> CheckPaymentStatus(string id)
        {
            PaymentStatusResponseDto paymentStatusResponseDto = await _checkPaymentStatusService.CheckPaymentStatus(id);
            string paymentStatus = paymentStatusResponseDto.PaymentStatusResultDto.Description;
            return Redirect(_eCommerceApiSettings.BaseUrl
                            + "DisplayEmployerBalance/DisplayPaymentStatus/"
                            + "?paymentStatus=" + paymentStatus);
        }

        [HttpGet]
        public IActionResult DisplayPaymentStatus(string paymentStatus)
        {
            string stringFiedPaymentResponse =
                _httpContextAccessor.HttpContext?.Session.GetString("paymentDisplayResponseDto");
            PaymentDisplayResponseDto paymentDisplayResponseDto =
                JsonConvert.DeserializeObject<PaymentDisplayResponseDto>(stringFiedPaymentResponse);

            return View(paymentDisplayResponseDto);
        }
    }
}