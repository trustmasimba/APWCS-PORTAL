using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Portal.Areas.Identity.Data;
using Portal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Portal.EventLog.Services;
using Portal.EmployerDetails.Services.Find;
using Portal.EmployerDetails.Models;
using Portal.SelectLists.Services.Find;
using Portal.EmployerDetails.Services.Update;
using System.Collections.Generic;
using System.Linq;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.EmployerDetails.Controllers
{
    [Authorize(Roles = "Administrator,User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class EmployerDetailsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private IHttpContextAccessor _accessor;
        private ILogService _logService;
        private readonly IFindEmployerServices _findEmployerServices;
        private readonly IFindSelectListService _findSelectListService;
        private readonly IUpdateEmployerService _updateEmployerService;
        private static List<EmployerRegistrationDocument> employerDocuments = new List<EmployerRegistrationDocument>();

        public EmployerDetailsController(AppDbContext context, 
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration, IWebHostEnvironment env,
            IHttpContextAccessor accessor,
            ILogService logService,
            IFindEmployerServices findEmployerServices,
            IFindSelectListService findSelectListService,
            IUpdateEmployerService updateEmployerService)
        {
            _context = context;
            _userManager = userManager;
            _configuration = configuration;
            _env = env;
            _accessor = accessor;
            _logService = logService;
            _findEmployerServices = findEmployerServices;
            _findSelectListService = findSelectListService;
            _updateEmployerService = updateEmployerService;
        }

        [HttpGet]
        public async Task<IActionResult> IndexAsync()
        {
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
            string loggedOnUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            _logService.LoadUser(loggedOnUser, ssrNumber);

            UpdateEmployerViewModel updateEmployerViewModel = await _findEmployerServices.GetCurrentEmployerDetailsForUpdate(ssrNumber);
            List<EmployerRegistrationDocument> documents = await _findEmployerServices.GetDocuments(updateEmployerViewModel.BusinessPartnerNumber);
            employerDocuments = documents;
            ViewBag.Documents = documents;
            if (updateEmployerViewModel is not null) await LoadListsAndSelectedAsync(updateEmployerViewModel);
            else
            return Redirect("Home/Index");

            //Serilog.Log.Information($"EmployerDetails => Viewed main details for employer with  SSR : {ssrNumber}");
            return View("Index", updateEmployerViewModel);
        }

        [HttpGet]
        public FileResult DownLoadFile(string fileName)
        {

            List<EmployerRegistrationDocument> ObjFiles = employerDocuments;

            var FileById = (from FC in ObjFiles
                            where FC.DocumentName.Equals(fileName)
                            select new { FC.FileName, FC.FileContent }).ToList().FirstOrDefault();

            //var ggg = ObjFiles.Find(fi => fi.DocumentName.Equals(fileName));

            return File(FileById.FileContent, "application/pdf", FileById.FileName);

        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<string> GetCompanyNameAsync(string ssrNumber)
        {
            CurrentEmployer employer = await _findEmployerServices.GetCurrentEmployerDetails(ssrNumber);
            if (employer != null)
                return employer.TradeName;
            else return "";
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> getBranchAsync(string bankcode)
        {
            return Json(new SelectList(
                    await _findSelectListService.GetBankBranches(bankcode), "Code", "CodeDescription"));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployerAsync(UpdateEmployerViewModel updateEmployerViewModel)
        {
            if (ModelState.IsValid)
            {
                string loggedOnUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
                StatusResponse statusResponse = await _updateEmployerService.UpdateEmployerDetails(updateEmployerViewModel, loggedOnUser);
                if (statusResponse.IsSuccessful == false)ModelState.AddModelError("", statusResponse.Message);
                else
                {
                    await LoadListsAndSelectedAsync(updateEmployerViewModel);
                    ViewBag.Result = "Record successfully updated!";
                    return View("Index", updateEmployerViewModel);
                }
            }
            await LoadListsAndSelectedAsync(updateEmployerViewModel);
            return View("Index", updateEmployerViewModel);
        }
        
        private async Task LoadListsAndSelectedAsync(UpdateEmployerViewModel updateEmployerViewModel)
        {
            ViewBag.bankSelectList = new SelectList(
                await _findSelectListService.GetBanks(), "Code", "CodeDescription", updateEmployerViewModel.BankName);
            ViewBag.physicalcountrySelectList = new SelectList(
                await _findSelectListService.GetCountries(), "Code", "Description", updateEmployerViewModel.CountryName);
            ViewBag.postalCountrySelectList = new SelectList(
                await _findSelectListService.GetCountries(), "Code", "Description", updateEmployerViewModel.PostalCountry);
            ViewBag.employerTypeSelectList = new SelectList(
                await _findSelectListService.GetEmployerType(), "EmployerTypeCode", "EmployerTypeDescription", updateEmployerViewModel.EmployerType);
            ViewBag.companyTypeSelectList = new SelectList(
                await _findSelectListService.GetCompanyType(), "CompanyTypeCode", "CompanyTypeDescription", updateEmployerViewModel.CompanyType);
            ViewBag.industrySelectList = new SelectList(
                await _findSelectListService.GetIndustry(), "IndustryCode", "IndustryName", updateEmployerViewModel.IndustryCode);
            ViewBag.physicalTownSelectList = new SelectList(
                await _findSelectListService.GetCities(), "CityCode", "CityName", updateEmployerViewModel.City);
            ViewBag.postalTownSelectList = new SelectList(
                await _findSelectListService.GetCities(), "CityCode", "CityName", updateEmployerViewModel.PostalTownCode);
            ViewBag.physicalRegionSelectList = new SelectList(
                await _findSelectListService.GetRegions(), "code", "codeDescription", updateEmployerViewModel.RegionName);
            ViewBag.postalRegionSelectList = new SelectList(
                await _findSelectListService.GetRegions(), "code", "codeDescription", updateEmployerViewModel.PostalRegion);
            ViewBag.schemeTypeSelectList = new SelectList(
                await _findSelectListService.GetSchemeType(), "SchemeTypeCode", "SchemeTypeDescription", updateEmployerViewModel.SchemeType);
            ViewBag.bankBranchSelectList = new SelectList(
                await _findSelectListService.GetBankBranches(updateEmployerViewModel.BankName), "Code", "CodeDescription", updateEmployerViewModel.BranchCode);
            ViewBag.isActiveApwcsSelectList = new SelectList(
                _findSelectListService.GetYesOrNoOption(), "Value", "Text", updateEmployerViewModel.WCIFEmployer);
        }
    }
}






