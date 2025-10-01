using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Portal.Areas.Identity.Data;
using Portal.Convertors;
using Portal.EmployerInspection.Dtos;
using Portal.EmployerInspection.Services.Find;
using Portal.EventLog.Services;
using Portal.Models;
//using Serilog.Context;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.EmployerInspection.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class EmployerInspectionController : Controller
    {
        private readonly ILogService _logService;
        private readonly IPeriodToDateConvertor _periodToDateConvertor;
        private readonly IGetInspectionSheetService _getInspectionSheetService;
        private readonly UserManager<ApplicationUser> _userManager;
        private IConverter _converter;
        public EmployerInspectionController(ILogService logService,
                                            IPeriodToDateConvertor periodToDateConvertor,
                                            IGetInspectionSheetService getInspectionSheetService,
                                            UserManager<ApplicationUser> userManager,
                                            IConverter converter)
        {
            _logService = logService;
            _periodToDateConvertor = periodToDateConvertor;
            _getInspectionSheetService = getInspectionSheetService;
            _userManager = userManager;
            _converter = converter;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> IndexAsync(InspectionSheetRequestDto inspectionSheetRequestDto)
        {
            InspectionRequest inspectionRequest = new()
            { 
                StartDate = _periodToDateConvertor.ConvertToDate(inspectionSheetRequestDto.SelectionRangeStart, "start"),
                EndDate = _periodToDateConvertor.ConvertToDate(inspectionSheetRequestDto.SelectionRangeEnd, "end")
            };

            if (inspectionRequest.StartDate == new DateTime(1900, 12, 31)) ModelState.AddModelError("SelectionRangeStart", "Invalid Starting period.");
            if (inspectionRequest.EndDate == new DateTime(1900, 12, 31)) ModelState.AddModelError("SelectionRangeEnd", "Invalid Endping period.");
            if (inspectionRequest.StartDate > inspectionRequest.EndDate) ModelState.AddModelError("SelectionRangeEnd", "Starting period cannot be greater than Ending period.");

            if (ModelState.IsValid)
            {
                 string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
                 string loggedOnUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
                _logService.LoadUser(loggedOnUser, ssrNumber);
                string userFullName = string.Concat(_userManager.GetUserAsync(HttpContext.User).Result.FirstName, " ", _userManager.GetUserAsync(HttpContext.User).Result.LastName);
                 StatusResponse statusResponse = await _getInspectionSheetService.GenerateReport(ssrNumber, inspectionRequest, userFullName);
                if (statusResponse.IsSuccessful == false)
                {
                   ModelState.AddModelError("", statusResponse.Message);
                   return View("Index", inspectionSheetRequestDto);
                }    
                else
                {
                        var globalSettings = new GlobalSettings
                        {
                            ColorMode = ColorMode.Color,
                            Orientation = Orientation.Landscape,
                            PaperSize = PaperKind.A4,
                            Margins = new MarginSettings { Top = 10, Bottom = 10, Right = 10, Left = 10 },
                            DocumentTitle = "Summary of Declarations and Payments"
                        };

                        var objectSettings = new ObjectSettings
                        {
                            PagesCount = true,
                            HtmlContent = statusResponse.Message,
                            WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\reportcss", "statementRpt.css") },
                            HeaderSettings = { FontName = "Courier New", FontSize = 9, Right = "Page [page] of [toPage]", Line = false },
                            FooterSettings = { FontName = "Courier New", FontSize = 9, Line = false, Left = "Generated on :" + DateTime.Now }
                        };

                        var pdf = new HtmlToPdfDocument()
                        {
                            GlobalSettings = globalSettings,
                            Objects = { objectSettings }
                        };

                        var file = _converter.Convert(pdf);
                        return File(file, "application/pdf");
                }
            }
            return View("Index", inspectionSheetRequestDto);
        }



    }
}
