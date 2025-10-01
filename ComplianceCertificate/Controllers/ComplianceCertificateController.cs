using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Areas.Identity.Data;
using Portal.ComplianceCertificate.Dtos;
using Portal.ComplianceCertificate.Services;
using Portal.ComplianceCertificates.Dtos;
using Portal.EventLog.Services;
using Portal.SelectLists.Models;
using Portal.SelectLists.Services.Find;

namespace Portal.ComplianceCertificate.Controllers
{
    [Authorize(Roles = "Administrator,User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ComplianceCertificateController : Controller
    {
        private readonly IConverter _converter;
        private readonly ILogService _logService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFindSelectListService _findSelectListService;
        private readonly IGenerateCertificateService _generateCertificateService;
        private readonly IVerifyComplianceCertificateService _verifyComplianceCertificateService;

        public ComplianceCertificateController(
            IConverter converter,
            ILogService logService,
            UserManager<ApplicationUser> userManager,
            IFindSelectListService findSelectListService,
            IGenerateCertificateService generateCertificateService,
            IVerifyComplianceCertificateService verifyComplianceCertificateService)
        {
            _converter = converter;
            _logService = logService;
            _userManager = userManager;
            _findSelectListService = findSelectListService;
            _generateCertificateService = generateCertificateService;
            _verifyComplianceCertificateService = verifyComplianceCertificateService;
        }

        public async Task<IActionResult> ComplianceCertificateAsync(string currencyCode = "ZIG")
        {
            string username = _userManager.GetUserAsync(HttpContext.User).Result?.UserName;
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;

            _logService.LoadUser(username, ssrNumber);

            ComplianceCertificateResponseDto complianceCertificateResponseDto =
                await _generateCertificateService.GetCertificateAsync(ssrNumber, username, currencyCode);

            if (complianceCertificateResponseDto.IsSuccessful)
            {
                GlobalSettings globalSettings = new()
                {
                    ColorMode = ColorMode.Color,
                    PaperSize = PaperKind.A4,
                    Orientation = Orientation.Portrait,
                    Margins = new MarginSettings { Top = 20, Bottom = 20 },
                    DocumentTitle = "Compliance Certificate " + ssrNumber
                };

                ObjectSettings objectSettings = new()
                {
                    PagesCount = true,
                    HtmlContent = complianceCertificateResponseDto.Message,
                    WebSettings =
                    {
                        DefaultEncoding = "utf-8",
                        UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\reportcss",
                            "ClearanceCertificate.css")
                    }
                };

                HtmlToPdfDocument htmlToPdfDocument = new()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                return File(_converter.Convert(htmlToPdfDocument), "application/pdf");
            }

            List<Currency> currencies = await _findSelectListService.GetActiveCurrencies();
            ViewBag.currency = new SelectList(currencies, "CurrencyName", "CurrencyName", currencyCode);

            ViewBag.ErrorList = complianceCertificateResponseDto.ErrorList;
            return View("Index");
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> VerificationAsync(
            ComplianceCertificateValidationRequestDto complianceCertificateValidationRequest)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View("Verification", complianceCertificateValidationRequest);

                ViewData["Verify"] = "Yes";
                ComplianceCertificateValidationResponseDto complianceCertificateValidationResponse =
                    await _verifyComplianceCertificateService
                        .ValidateCertificateAsync(complianceCertificateValidationRequest);

                if (complianceCertificateValidationResponse.IsSuccessful)
                    return View("Certificateresponse", complianceCertificateValidationResponse.CertificateResponse);

                ModelState.AddModelError("", "");
                return View("Certificateresponse");
            }
            catch (Exception exception)
            {
                ModelState.AddModelError("", exception.Message);
                return View("Certificateresponse");
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [EnableCors("MyPolicy")]
        public async Task<IActionResult> VerificationHtmlAsync(
            [FromBody] ComplianceCertificateValidationRequestDto complianceCertificateValidationRequest)
        {
            ComplianceCertificateValidationResponseDto complianceCertificateValidationResponse = new();
            try
            {
                complianceCertificateValidationResponse =
                    await _verifyComplianceCertificateService.ValidateCertificateAsync(
                        complianceCertificateValidationRequest);
            }
            catch (Exception exception)
            {
                // ModelState.AddModelError("", ex.Message);
            }

            return PartialView("_CertificateVerificationResponsePartial",
                complianceCertificateValidationResponse.CertificateResponse);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> VerificationsAsync(string ssrNumber, string certificateNumber, string securityCode)
        {
            try
            {
                ComplianceCertificateValidationRequestDto complianceCertificateValidationRequest = new()
                {
                    SSRnumber = ssrNumber.ToUpper() + "",
                    SecurityCode = securityCode.ToUpper() + "",
                    CertificateNumber = certificateNumber.ToUpper() + ""
                };

                ViewData["Verify"] = "Yes";

                ComplianceCertificateValidationResponseDto complianceCertificateValidationResponse =
                    await _verifyComplianceCertificateService
                        .ValidateCertificateAsync(complianceCertificateValidationRequest);

                if (complianceCertificateValidationResponse.IsSuccessful)
                    return View("Certificateresponse", complianceCertificateValidationResponse.CertificateResponse);

                ModelState.AddModelError("", "");
                return View("Certificateresponse");
            }
            catch (Exception exception)
            {
                ModelState.AddModelError("", exception.Message);
                return View("Certificateresponse");
            }
        }

        [AllowAnonymous]
        public IActionResult Verification()
        {
            ViewData["Verify"] = "No";
            return View();
        }
    }
}