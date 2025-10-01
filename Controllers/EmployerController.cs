using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Portal.Areas.Identity.Data;
using Portal.Models;
using Portal.SelectLists.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [Authorize(Roles = "Administrator,User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class EmployerController : Controller
    {
        private readonly AppDbContext _appDbContext;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly EmployerViewModel _employerViewModel = new();

        public EmployerController(
            AppDbContext appDbContext,
            IConfiguration configuration,
            IWebHostEnvironment webHostEnvironment,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor)
        {
            _appDbContext = appDbContext;
            _userManager = userManager;
            _configuration = configuration;
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult Index()
        {
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;

            Employer employer = _appDbContext.Employers
                .FromSqlRaw("EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}", ssrNumber)
                .ToList()
                .FirstOrDefault();
            
            return View(employer);
        }

        [AllowAnonymous]
        public IActionResult EmployerRegistration()
        {
            List<Country> countryList = _appDbContext.Countries
                .FromSqlRaw(
                    "Select COUNTRY_ACODE As Code, COUNTRY_NAME As Description from REG.tblCountry Order by COUNTRY_NAME DESC")
                .ToList();
            ViewBag.CountrySelectList = new SelectList(countryList, "Code", "Description");

            List<Nationality> nationList = _appDbContext.Nationalities
                .FromSqlRaw("Select * from [REG].[tblNationality]").OrderByDescending(b => b.NationalityDescription)
                .ToList();
            ViewBag.NationalitySelectList = new SelectList(nationList, "NationalityCode", "NationalityDescription");

            List<EmployerType> employerTypeList = _appDbContext.EmployerTypes
                .FromSqlRaw("SELECT EmployerTypeCode, EmployerTypeDescription FROM REG.tblEmployerType").ToList();
            ViewBag.EmployerTypeSelectList =
                new SelectList(employerTypeList, "EmployerTypeCode", "EmployerTypeDescription");

            List<CompanyType> companyTypeList = _appDbContext.CompanyTypes
                .FromSqlRaw("SELECT CompanyTypeCode, CompanyTypeDescription FROM REG.tblCompanyType").ToList();
            ViewBag.CompanyTypeSelectList =
                new SelectList(companyTypeList, "CompanyTypeCode", "CompanyTypeDescription");

            List<Industry> industryList = _appDbContext.Industries
                .FromSqlRaw("SELECT IndustryCode, IndustryName FROM REG.tblIndustryCodes order by IndustryCode ASC")
                .ToList();
            ViewBag.IndustrySelectList = new SelectList(industryList, "IndustryCode", "IndustryName");

            List<City> cityList = _appDbContext.Cities.FromSqlRaw("Select * from REG.tblCity").ToList();
            ViewBag.CitySelectList = new SelectList(cityList, "CityCode", "CityName");

            List<Title> titleList = _appDbContext.Titles.FromSqlRaw("Select * from REG.tblTitle").ToList();
            ViewBag.TitleSelectList = new SelectList(titleList, "TitleCode", "TitleDescription");

            List<Sex> sexList = _appDbContext.Gender.FromSqlRaw("Select * from REG.tblGender").ToList();
            ViewBag.SexSelectList = new SelectList(sexList, "Code", "CodeDescription");

            List<MaritalStatus> maritalStatusList =
                _appDbContext.MaritalStatuses.FromSqlRaw("Select * from REG.tblMaritalStatus").ToList();
            ViewBag.MaritalstatusSelectList = new SelectList(maritalStatusList, "Code", "CodeDescription");

            List<Citizenship> citizenshipList =
                _appDbContext.Citizenships.FromSqlRaw("Select * from REG.tblCitizenship").ToList();
            ViewBag.CitizenshipSelectList =
                new SelectList(citizenshipList, "CitizenshipCode", "CitizenshipDescription");

            List<Regions> regionList = _appDbContext.Region
                .FromSqlRaw(
                    "Select Code As code, CodeDescription As codeDescription from [APW].[vwRegionsAPWCS] where Code Not IN('PNM')")
                .ToList();
            ViewBag.RegionSelectList = new SelectList(regionList, "code", "codeDescription");

            List<Scheme> schemeList = _appDbContext.Schemes
                .FromSqlRaw("SELECT * FROM REG.tblSchemeType where SchemeTypeCode <> 'INFR'").ToList();
            ViewBag.SchemeSelectList = new SelectList(schemeList, "SchemeTypeCode", "SchemeTypeDescription");

            List<Banks> bankList =
                _appDbContext.Bank.FromSqlRaw("SELECT BankCode, BankName FROM Com.tblBanks").ToList();
            ViewBag.BankSelectList = new SelectList(bankList, "BankCode", "BankName");

            string sql = "SELECT BankCode, BranchCode, BranchName FROM Com.tblBranches order by BankCode, BranchCode";
            List<Branches> branchList = _appDbContext.Branch.FromSqlRaw(sql).ToList();
            ViewBag.BranchSelectList = new SelectList(branchList, "BankCode", "BankName");
            
            ViewBag.DirectorCitizenshipSelectList =
                new SelectList(citizenshipList, "CitizenshipCode", "CitizenshipDescription");

            ViewBag.DirectorMaritalstatusSelectList = new SelectList(maritalStatusList, "Code", "CodeDescription");

            ViewBag.DirectorSexSelectList = new SelectList(sexList, "Code", "CodeDescription");

            ViewBag.DirectorTitleSelectList = new SelectList(titleList, "TitleCode", "TitleDescription");

            ViewBag.DirectorNationalitySelectList =
                new SelectList(nationList, "NationalityCode", "NationalityDescription");

            List<DirectorType> directorTypes = _appDbContext.DirectorTypes
                .FromSqlRaw("Select Code, CodeDescription from Reg.vwDirectorTypes")
                .ToList();
            
            ViewBag.DirectorTypeSelectList = new SelectList(directorTypes, "Code", "CodeDescription");

            List<SelectListItem> options = new();
            options.Add(new SelectListItem { Value = "Y", Text = "Yes" });
            options.Add(new SelectListItem { Value = "N", Text = "No" });
            ViewBag.apwcsSelectList = new SelectList(options, "Value", "Text");
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public JsonResult getBranch(string bankCode)
        {
            string sql = "SELECT BranchCode, BranchName FROM Com.tblBranches where BankCode = '" + bankCode +
                         "' order by BankCode, BranchCode";
            List<Branches> branchList = _appDbContext.Branch.FromSqlRaw(sql).ToList();
            return Json(new SelectList(branchList, "BranchCode", "BranchName"));
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> EmployerRegistration(EmployerRegistration model)
        {
            //LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());

            List<Country> countryList = _appDbContext.Countries
                .FromSqlRaw(
                    "Select COUNTRY_ACODE As Code, COUNTRY_NAME As Description from REG.tblCountry Order by COUNTRY_NAME DESC")
                .ToList();
            List<EmployerType> employerTypeList = _appDbContext.EmployerTypes
                .FromSqlRaw("SELECT EmployerTypeCode ,EmployerTypeDescription FROM REG.tblEmployerType").ToList();
            List<Nationality> nationList = _appDbContext.Nationalities
                .FromSqlRaw("Select * from [REG].[tblNationality]").OrderByDescending(b => b.NationalityDescription)
                .ToList();
            List<CompanyType> companyTypeList = _appDbContext.CompanyTypes
                .FromSqlRaw("SELECT CompanyTypeCode,CompanyTypeDescription FROM REG.tblCompanyType").ToList();
            List<Industry> industryList = _appDbContext.Industries
                .FromSqlRaw("SELECT IndustryCode ,IndustryName FROM REG.tblIndustryCodes").ToList();
            List<City> cityList = _appDbContext.Cities.FromSqlRaw("Select * from REG.tblCity").ToList();
            List<Regions> regionList = _appDbContext.Region
                .FromSqlRaw(
                    "Select Code As code, CodeDescription As codeDescription from [APW].[vwRegionsAPWCS] where Code Not IN('PNM')")
                .ToList();
            List<Scheme> schemeList = _appDbContext.Schemes
                .FromSqlRaw("SELECT * FROM REG.tblSchemeType where SchemeTypeCode <> 'INFR'").ToList();
            List<Banks> bankList =
                _appDbContext.Bank.FromSqlRaw("SELECT BankCode, BankName FROM Com.tblBanks").ToList();
            List<Branches> branchList = _appDbContext.Branch
                .FromSqlRaw("SELECT BranchCode, BranchName FROM Com.tblBranches").ToList();
            List<SelectListItem> options = new();
            options.Add(new SelectListItem { Value = "Y", Text = "Yes" });
            options.Add(new SelectListItem { Value = "N", Text = "No" });

            List<Title> titleList = _appDbContext.Titles.FromSqlRaw("Select * from REG.tblTitle").ToList();
            List<Sex> sexList = _appDbContext.Gender.FromSqlRaw("Select * from REG.tblGender").ToList();
            List<MaritalStatus> maritalstatusList =
                _appDbContext.MaritalStatuses.FromSqlRaw("Select * from REG.tblMaritalStatus").ToList();
            List<Citizenship> citizenshipList =
                _appDbContext.Citizenships.FromSqlRaw("Select * from REG.tblCitizenship").ToList();
            List<DirectorType> directorTypes = _appDbContext.DirectorTypes
                .FromSqlRaw("Select Code, CodeDescription from Reg.vwDirectorTypes").ToList();

            if (ModelState.IsValid)
                try
                {
                    model.IDType = model.NationalityCode == 1 ? "NID" : "FID";
                    string directorIdType = model.DirectorNationalityCode == 1 ? "NID" : "FID";

                    using (DbCommand cmd = _appDbContext.Database.GetDbConnection().CreateCommand())
                    {
                        cmd.CommandText = "[SelfServicePortal].[uspInsertEmployerFromPortal]";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.VarChar, 9)
                            { Direction = ParameterDirection.Output });
                        cmd.Parameters.Add(new SqlParameter("@BusinessPartnerNumber", SqlDbType.BigInt)
                            { Direction = ParameterDirection.Output });
                        cmd.Parameters.Add(new SqlParameter("@EcNumber", SqlDbType.VarChar, 9)
                            { Value = ParameterDirection.Output });
                        cmd.Parameters.Add(new SqlParameter("@EmployerType", SqlDbType.VarChar, 5)
                            { Value = model.EmployerType + "" });
                        cmd.Parameters.Add(new SqlParameter("@LegalName", SqlDbType.VarChar, 60)
                            { Value = model.LegalName + "" });
                        cmd.Parameters.Add(new SqlParameter("@TradeName", SqlDbType.VarChar, 60)
                            { Value = model.TradeName + "" });
                        cmd.Parameters.Add(new SqlParameter("@MainBusinessActivity", SqlDbType.VarChar, 200)
                            { Value = model.MainBusinessActivity + "" });
                        cmd.Parameters.Add(new SqlParameter("@CommencementDate", SqlDbType.DateTime)
                            { Value = model.CommencementDate });
                        cmd.Parameters.Add(new SqlParameter("@RegistrationDate", SqlDbType.DateTime)
                            { Value = DateTime.Today });
                        cmd.Parameters.Add(new SqlParameter("@IndustryCode", SqlDbType.VarChar, 5)
                            { Value = model.IndustryCode + "" });
                        cmd.Parameters.Add(new SqlParameter("@EmployerClass", SqlDbType.VarChar, 1) 
                            { Value = "D" });
                        cmd.Parameters.Add(new SqlParameter("@CompanyType", SqlDbType.VarChar, 5)
                            { Value = model.CompanyType + "" });
                        cmd.Parameters.Add(new SqlParameter("@WCIFEmployer", SqlDbType.VarChar, 1)
                            { Value = model.WCIFEmployer + "" });
                        cmd.Parameters.Add(new SqlParameter("@VoluntarySSN", SqlDbType.VarChar, 9)
                            { Value = model.VoluntarySSN + "" });
                        cmd.Parameters.Add(new SqlParameter("@NPSInsurableEarnings", SqlDbType.Decimal)
                            { Value = model.NPSInsurableEarnings });
                        cmd.Parameters.Add(new SqlParameter("@WCIFWageBill", SqlDbType.Decimal)
                            { Value = model.NPSInsurableEarnings });
                        cmd.Parameters.Add(new SqlParameter("@ActivityStatus", SqlDbType.VarChar, 3) 
                            { Value = "ACT" });
                        cmd.Parameters.Add(new SqlParameter("@TotalWCIFEmployees", SqlDbType.Int)
                            { Value = model.TotalNPSEmployees });
                        cmd.Parameters.Add(new SqlParameter("@TotalNPSEmployees", SqlDbType.Int)
                            { Value = model.TotalNPSEmployees });
                        cmd.Parameters.Add(new SqlParameter("@Address1", SqlDbType.VarChar, 100)
                            { Value = model.Address1 + "" });
                        cmd.Parameters.Add(new SqlParameter("@Address2", SqlDbType.VarChar, 100)
                            { Value = model.Address2 + "" });
                        cmd.Parameters.Add(new SqlParameter("@Address3", SqlDbType.VarChar, 100)
                            { Value = model.Address3 + "" });
                        cmd.Parameters.Add(new SqlParameter("@Address4", SqlDbType.VarChar, 100)
                            { Value = model.Address4 + "" });
                        cmd.Parameters.Add(new SqlParameter("@TownCode", SqlDbType.Int) 
                            { Value = model.TownCode });
                        cmd.Parameters.Add(new SqlParameter("@RegionCode", SqlDbType.VarChar, 10)
                            { Value = model.RegionName + "" });
                        cmd.Parameters.Add(new SqlParameter("@CountryCode", SqlDbType.VarChar, 3)
                            { Value = model.CountryName });
                        cmd.Parameters.Add(new SqlParameter("@BankCode", SqlDbType.VarChar, 5)
                            { Value = model.BankName + "" });
                        cmd.Parameters.Add(new SqlParameter("@BranchCode", SqlDbType.VarChar, 6)
                            { Value = model.BranchCode + "" });
                        cmd.Parameters.Add(new SqlParameter("@AccountNumber", SqlDbType.VarChar, 20)
                            { Value = model.AccountNumber + "" });
                        cmd.Parameters.Add(new SqlParameter("@PostalAddress1", SqlDbType.VarChar, 100)
                            { Value = model.PostalAddress1 + "" });
                        cmd.Parameters.Add(new SqlParameter("@PostalAddress2", SqlDbType.VarChar, 100)
                            { Value = model.PostalAddress2 + "" });
                        cmd.Parameters.Add(new SqlParameter("@PostalAddress3", SqlDbType.VarChar, 100)
                            { Value = model.PostalAddress3 + "" });
                        cmd.Parameters.Add(new SqlParameter("@PostalAddress4", SqlDbType.VarChar, 100)
                            { Value = model.PostalAddress4 + "" });
                        cmd.Parameters.Add(new SqlParameter("@PostalTownCode", SqlDbType.Int)
                            { Value = model.PostalTownCode });
                        cmd.Parameters.Add(new SqlParameter("@ZoneCode", SqlDbType.VarChar, 100)
                            { Value = string.Empty + "" });
                        cmd.Parameters.Add(new SqlParameter("@PostalRegionCode", SqlDbType.VarChar, 10)
                            { Value = model.PostalRegion + "" });
                        cmd.Parameters.Add(new SqlParameter("@PostalCountryCode", SqlDbType.VarChar, 10)
                            { Value = model.PostalCountry + "" });
                        cmd.Parameters.Add(new SqlParameter("@MobilePhone", SqlDbType.VarChar, 20)
                            { Value = model.MobilePhone + "" });
                        cmd.Parameters.Add(new SqlParameter("@TelephoneNumber", SqlDbType.VarChar, 20)
                            { Value = model.TelephoneNumber + "" });
                        cmd.Parameters.Add(new SqlParameter("@DirectorBpNumber", SqlDbType.BigInt) 
                            { Value = 0 });
                        cmd.Parameters.Add(new SqlParameter("@DirectorStartDate", SqlDbType.DateTime)
                            { Value = model.DirectorStartDate });
                        cmd.Parameters.Add(new SqlParameter("@DirectorEndDate", SqlDbType.DateTime)
                            { Value = new DateTime(9999, 12, 31) });
                        cmd.Parameters.Add(new SqlParameter("@DirectorType", SqlDbType.VarChar, 3)
                            { Value = model.DirectorType });
                        cmd.Parameters.Add(new SqlParameter("@DirectorSSN", SqlDbType.VarChar, 11)
                            { Value = model.DirectorSSN + "" });
                        cmd.Parameters.Add(new SqlParameter("@DirectorIDType", SqlDbType.VarChar, 6)
                            { Value = directorIdType + "" });
                        cmd.Parameters.Add(new SqlParameter("@DirectorIDNumber", SqlDbType.VarChar, 20)
                            { Value = model.DirectorIDNumber + "" });
                        cmd.Parameters.Add(new SqlParameter("@DirectorTitle", SqlDbType.VarChar, 1)
                            { Value = model.DirectorTitle + "" });
                        cmd.Parameters.Add(new SqlParameter("@DirectorFirstName", SqlDbType.VarChar, 60)
                            { Value = model.DirectorFirstName + "" });
                        cmd.Parameters.Add(new SqlParameter("@DirectorSurname", SqlDbType.VarChar, 60)
                            { Value = model.DirectorSurname + "" });
                        cmd.Parameters.Add(new SqlParameter("@DirectorSex", SqlDbType.VarChar, 1)
                            { Value = model.DirectorSex + "" });
                        cmd.Parameters.Add(new SqlParameter("@DirectorEmailAddress", SqlDbType.VarChar, 60)
                            { Value = model.DirectorEmailAddress + "" });
                        cmd.Parameters.Add(new SqlParameter("@DirectorDateOfBirth", SqlDbType.DateTime)
                            { Value = model.DirectorDateOfBirth });
                        cmd.Parameters.Add(new SqlParameter("@DirectorMaritalStatusCode", SqlDbType.Int)
                            { Value = model.DirectorMaritalStatusCode });
                        cmd.Parameters.Add(new SqlParameter("@DirectorNationalityCode", SqlDbType.Int)
                            { Value = model.DirectorNationalityCode });
                        cmd.Parameters.Add(new SqlParameter("@DirectorCitizenshipCode", SqlDbType.Int)
                            { Value = model.DirectorCitizenshipCode });
                        cmd.Parameters.Add(new SqlParameter("@DirectorPhoneNumber", SqlDbType.BigInt)
                            { Value = model.DirectorPhoneNumber });
                        cmd.Parameters.Add(new SqlParameter("@EmailAddress", SqlDbType.VarChar, 100)
                            { Value = model.EmailAddress + "" });
                        cmd.Parameters.Add(new SqlParameter("@Website", SqlDbType.VarChar, 100)
                            { Value = model.Website + "" });
                        cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.BigInt) { Value = 0 });
                        cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 100)
                            { Value = model.ContactIDNumber + "" });
                        cmd.Parameters.Add(new SqlParameter("@ContactPersonBPNumber", SqlDbType.BigInt) 
                            { Value = 0 });
                        cmd.Parameters.Add(new SqlParameter("@ContactPersonSSN", SqlDbType.VarChar, 11)
                            { Value = string.Empty + "" });
                        cmd.Parameters.Add(new SqlParameter("@IDType", SqlDbType.VarChar, 6)
                            { Value = model.IDType + "" });
                        cmd.Parameters.Add(new SqlParameter("@IDNumber", SqlDbType.VarChar, 20)
                            { Value = model.ContactIDNumber + "" });
                        cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.VarChar, 1) 
                                { Value = model.Title + "" });
                        cmd.Parameters.Add(new SqlParameter("@ContactPersonFirstName", SqlDbType.VarChar, 60)
                            { Value = model.ContactFirstName + "" });
                        cmd.Parameters.Add(new SqlParameter("@ContactPersonSurname", SqlDbType.VarChar, 60)
                            { Value = model.ContactSurname + "" });
                        cmd.Parameters.Add(new SqlParameter("@Sex", SqlDbType.VarChar, 1) 
                            { Value = model.Sex + "" });
                        cmd.Parameters.Add(new SqlParameter("@DateOfBirth", SqlDbType.DateTime)
                            { Value = model.DateOfBirth });
                        cmd.Parameters.Add(new SqlParameter("@MaritalStatusCode", SqlDbType.Int)
                            { Value = model.MaritalStatusCode });
                        cmd.Parameters.Add(new SqlParameter("@NationalityCode", SqlDbType.Int)
                            { Value = model.NationalityCode });
                        cmd.Parameters.Add(new SqlParameter("@CitizenshipCode", SqlDbType.Int)
                            { Value = model.CitizenshipCode });
                        cmd.Parameters.Add(new SqlParameter("@ContactPersonEmailAddress", SqlDbType.NVarChar, 60)
                            { Value = model.ContactEmailAddress + "" });
                        cmd.Parameters.Add(new SqlParameter("@ContactPersonPhoneNumber", SqlDbType.BigInt)
                            { Value = model.ContactMobilePhone + "" });
                        cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int)
                            { Direction = ParameterDirection.Output });
                        cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt)
                            { Direction = ParameterDirection.Output });
                        cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 150)
                            { Direction = ParameterDirection.Output });
                        
                        if (cmd.Connection.State != ConnectionState.Open) cmd.Connection.Open();

                        await cmd.ExecuteNonQueryAsync();
                        InsertEERResult responseAddEmployer = new();
                        responseAddEmployer.RowsAffected = (int)cmd.Parameters["@RowsAffected"].Value;
                        responseAddEmployer.ErrorMessage = Convert.ToString(cmd.Parameters["@ErrorMessage"].Value);
                        responseAddEmployer.SSRNumber = Convert.ToString(cmd.Parameters["@SsrNumber"].Value);
                        responseAddEmployer.BusinessPartnerNumber =
                            Convert.ToInt64(cmd.Parameters["@BusinessPartnerNumber"].Value);

                        if (responseAddEmployer.RowsAffected <= 0)
                        {
                            ModelState.AddModelError("", responseAddEmployer.ErrorMessage);
                        }
                        else
                        {
                            try
                            {
                                if (model.FileUploads != null && model.FileUploads.Count > 0)
                                    foreach (IFormFile fileuploads in model.FileUploads)
                                    {
                                        string sourcedoc = DateTime.Now.ToString("ddMMyyyyHHmmss") + "-" +
                                                           fileuploads.FileName;
                                        string fileIdentity = $"{_webHostEnvironment.WebRootPath}\\UploadFiles\\{sourcedoc}";

                                        using (FileStream fileStream = System.IO.File.Create(fileIdentity))
                                        {
                                            await fileuploads.CopyToAsync(fileStream);
                                            await fileStream.FlushAsync();
                                        }

                                        if (AttachFile(sourcedoc, model.RegionName, model.ContactIDNumber,
                                                responseAddEmployer.SSRNumber,
                                                Convert.ToString(responseAddEmployer.BusinessPartnerNumber)) ==
                                            false) break;
                                    }
                            }
                            catch (Exception exc)
                            {
                                //Serilog.Log.Information($"Register Employer => {exc.Message}.");
                            }

                            responseAddEmployer.ErrorMessage =
                                "Registration has been sent for verification, we will notify you once the verification process is complete.";
                            ViewBag.Result = responseAddEmployer.ErrorMessage +
                                             ". For follow-up use the following details, Reference Number: " +
                                             responseAddEmployer.BusinessPartnerNumber + ".";
                            //Serilog.Log.Information($"Register Employer => {ViewBag.Result}.");
                            ModelState.Clear();
                            return View("Result");
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Encountered an error while saving record." + ex.Message);
                    // Serilog.Log.Error($"Register Employer => Record not saved. {ex.Message}");
                }

            ViewBag.CountrySelectList = new SelectList(countryList, "Code", "Description");
            ViewBag.EmployerTypeSelectList =
                new SelectList(employerTypeList, "EmployerTypeCode", "EmployerTypeDescription");
            ViewBag.NationalitySelectList = new SelectList(nationList, "NationalityCode", "NationalityDescription");
            ViewBag.CompanyTypeSelectList =
                new SelectList(companyTypeList, "CompanyTypeCode", "CompanyTypeDescription");
            ViewBag.IndustrySelectList = new SelectList(industryList, "IndustryCode", "IndustryName");
            ViewBag.CitySelectList = new SelectList(cityList, "CityCode", "CityName");
            ViewBag.RegionSelectList = new SelectList(regionList, "code", "codeDescription");
            ViewBag.SchemeSelectList = new SelectList(schemeList, "SchemeTypeCode", "SchemeTypeDescription");
            ViewBag.BankSelectList = new SelectList(bankList, "BankCode", "BankName", model.BankName);
            getBranch(model.BankName);
            ViewBag.BranchSelectList2 = new SelectList(branchList, "BranchCode", "BranchName", model.BranchCode);
            ViewBag.apwcsSelectList = new SelectList(options, "Value", "Text");

            ViewBag.TitleSelectList = new SelectList(titleList, "TitleCode", "TitleDescription");
            ViewBag.SexSelectList = new SelectList(sexList, "Code", "CodeDescription");
            ViewBag.MaritalstatusSelectList = new SelectList(maritalstatusList, "Code", "CodeDescription");
            ViewBag.CitizenshipSelectList =
                new SelectList(citizenshipList, "CitizenshipCode", "CitizenshipDescription");

            ViewBag.BranchSelectList = new SelectList(branchList, "BankCode", "BankName", model.BranchCode);
            ViewBag.DirectorCitizenshipSelectList =
                new SelectList(citizenshipList, "CitizenshipCode", "CitizenshipDescription");
            ViewBag.DirectorMaritalstatusSelectList = new SelectList(maritalstatusList, "Code", "CodeDescription");
            ViewBag.DirectorSexSelectList = new SelectList(sexList, "Code", "CodeDescription");
            ViewBag.DirectorTitleSelectList = new SelectList(titleList, "TitleCode", "TitleDescription");
            ViewBag.DirectorNationalitySelectList =
                new SelectList(nationList, "NationalityCode", "NationalityDescription");
            ViewBag.DirectorTypeSelectList = new SelectList(directorTypes, "Code", "CodeDescription");

            return View(model);
        }

        [HttpGet]
        public IActionResult UpdateEmployer()
        {
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;
            string queryStatement = "EXEC P4Portal.uspGetEmployerDetails @SsrNumber = '" + ssrNumber + "'";

            EmployerViewModel employerViewModel = _appDbContext.employerViewModels.FromSqlRaw(queryStatement)
                .ToList().FirstOrDefault();

            if (employerViewModel != null)
            {
                this._employerViewModel.BusinessPartnerNumber = employerViewModel.BusinessPartnerNumber;
                this._employerViewModel.SSRNumber = employerViewModel.SSRNumber;
                this._employerViewModel.AccountNumber = employerViewModel.AccountNumber;
                this._employerViewModel.Address1 = employerViewModel.Address1;
                this._employerViewModel.Address2 = employerViewModel.Address2;
                this._employerViewModel.Address3 = employerViewModel.Address3;
                this._employerViewModel.Address4 = employerViewModel.Address4;
                this._employerViewModel.PostalAddress1 = employerViewModel.PostalAddress1;
                this._employerViewModel.PostalAddress2 = employerViewModel.PostalAddress2;
                this._employerViewModel.PostalAddress3 = employerViewModel.PostalAddress3;
                this._employerViewModel.PostalAddress4 = employerViewModel.PostalAddress4;
                this._employerViewModel.MainBusinessActivity = employerViewModel.MainBusinessActivity;
                this._employerViewModel.MobilePhone = employerViewModel.MobilePhone;
                this._employerViewModel.EmailAddress = employerViewModel.EmailAddress;
                this._employerViewModel.Website = employerViewModel.Website;
                this._employerViewModel.TelephoneNumber = employerViewModel.TelephoneNumber;
                this._employerViewModel.LegalName = employerViewModel.LegalName;
                this._employerViewModel.TradeName = employerViewModel.TradeName;
                this._employerViewModel.CommencementDate = employerViewModel.CommencementDate;
                this._employerViewModel.RegistrationDate = employerViewModel.RegistrationDate;
                this._employerViewModel.NPSInsurableEarnings = employerViewModel.NPSInsurableEarnings;
                this._employerViewModel.WCIFWageBill = employerViewModel.WCIFWageBill;
                this._employerViewModel.TotalNPSEmployees = employerViewModel.TotalNPSEmployees;
                this._employerViewModel.TotalWCIFEmployees = employerViewModel.TotalWCIFEmployees;

                this._employerViewModel.ZoneCode = employerViewModel.ZoneCode;
                this._employerViewModel.WCIFRate = employerViewModel.WCIFRate;
                this._employerViewModel.ZoneName = employerViewModel.ZoneName;
                this._employerViewModel.VoluntarySSN = employerViewModel.VoluntarySSN;
                //vwEER.Address2 = er.Address2;

                List<Country> countryList = _appDbContext.Countries
                    .FromSqlRaw(
                        "Select COUNTRY_ACODE As Code, COUNTRY_NAME As Description from REG.tblCountry Order by COUNTRY_NAME DESC")
                    .ToList();
                ViewBag.CountrySelectList =
                    new SelectList(countryList, "Code", "Description", employerViewModel.CountryName);

                List<Country> pscountryList = _appDbContext.Countries
                    .FromSqlRaw(
                        "Select COUNTRY_ACODE As Code, COUNTRY_NAME As Description from REG.tblCountry Order by COUNTRY_NAME DESC")
                    .ToList();
                ViewBag.psCountrySelectList =
                    new SelectList(pscountryList, "Code", "Description", employerViewModel.PostalCountry);

                List<EmployerType> employerTypeList = _appDbContext.EmployerTypes
                    .FromSqlRaw("SELECT EmployerTypeCode ,EmployerTypeDescription FROM REG.tblEmployerType").ToList();
                ViewBag.EmployerTypeSelectList = new SelectList(employerTypeList, "EmployerTypeCode",
                    "EmployerTypeDescription", employerViewModel.EmployerType);

                List<CompanyType> companyTypeList = _appDbContext.CompanyTypes
                    .FromSqlRaw("SELECT CompanyTypeCode,CompanyTypeDescription FROM REG.tblCompanyType").ToList();
                ViewBag.CompanyTypeSelectList = new SelectList(companyTypeList, "CompanyTypeCode",
                    "CompanyTypeDescription", employerViewModel.CompanyType);

                List<Industry> industryList = _appDbContext.Industries
                    .FromSqlRaw(
                        "SELECT LTRIM(RTRIM(IndustryCode)) As IndustryCode ,IndustryName FROM REG.tblIndustryCodes order by IndustryCode ASC")
                    .ToList();
                ViewBag.IndustrySelectList = new SelectList(industryList, "IndustryCode", "IndustryName",
                    employerViewModel.IndustryCode);

                List<City> cityList = _appDbContext.Cities.FromSqlRaw("Select * from REG.tblCity").ToList();
                ViewBag.TownSelectList = new SelectList(cityList, "CityCode", "CityName", employerViewModel.City);

                List<City> pscityList = _appDbContext.Cities.FromSqlRaw("Select * from REG.tblCity").ToList();
                ViewBag.psTownSelectList =
                    new SelectList(pscityList, "CityCode", "CityName", employerViewModel.PostalTownCode);

                List<Regions> regionList = _appDbContext.Region
                    .FromSqlRaw(
                        "Select Code As code, CodeDescription As codeDescription from [APW].[vwRegionsAPWCS] where Code Not IN('PNM')")
                    .ToList();
                ViewBag.RegionSelectList =
                    new SelectList(regionList, "code", "codeDescription", employerViewModel.RegionName);

                List<Regions> psregionList = _appDbContext.Region
                    .FromSqlRaw(
                        "Select Code As code, CodeDescription As codeDescription from [APW].[vwRegionsAPWCS] where Code Not IN('PNM')")
                    .ToList();
                ViewBag.psRegionSelectList = new SelectList(psregionList, "code", "codeDescription",
                    employerViewModel.PostalRegion);

                List<Scheme> schemeList = _appDbContext.Schemes
                    .FromSqlRaw("SELECT * FROM REG.tblSchemeType where SchemeTypeCode <> 'INFR'").ToList();
                ViewBag.SchemeSelectList = new SelectList(schemeList, "SchemeTypeCode", "SchemeTypeDescription",
                    employerViewModel.SchemeType);

                List<Banks> bankList = _appDbContext.Bank.FromSqlRaw("SELECT BankCode, BankName FROM Com.tblBanks")
                    .ToList();
                ViewBag.BankSelectList = new SelectList(bankList, "BankCode", "BankName", employerViewModel.BankName);

                List<Branches> branchList = _appDbContext.Branch
                    .FromSqlRaw("SELECT BranchCode, BranchName FROM Com.tblBranches").ToList();
                ViewBag.BranchSelectList2 =
                    new SelectList(branchList, "BranchCode", "BranchName", employerViewModel.BranchCode);

                List<SelectListItem> options = new();
                options.Add(new SelectListItem { Value = "Y", Text = "Yes" });
                options.Add(new SelectListItem { Value = "N", Text = "No" });
                ViewBag.apwcsSelectList = new SelectList(options, "Value", "Text", employerViewModel.WCIFEmployer);
            }
            else
            {
                return Redirect("Home/Index");
            }

            return View(this._employerViewModel);
        }


        [HttpPost]
        public IActionResult UpdateEmployer(EmployerViewModel model)
        {
            List<Country> countryList = _appDbContext.Countries
                .FromSqlRaw(
                    "Select COUNTRY_ACODE As Code, COUNTRY_NAME As Description from REG.tblCountry Order by COUNTRY_NAME DESC")
                .ToList();
            List<Country> pscountryList = _appDbContext.Countries
                .FromSqlRaw(
                    "Select COUNTRY_ACODE As Code, COUNTRY_NAME As Description from REG.tblCountry Order by COUNTRY_NAME DESC")
                .ToList();
            List<EmployerType> employerTypeList = _appDbContext.EmployerTypes
                .FromSqlRaw("SELECT EmployerTypeCode ,EmployerTypeDescription FROM REG.tblEmployerType").ToList();
            List<CompanyType> companyTypeList = _appDbContext.CompanyTypes
                .FromSqlRaw("SELECT CompanyTypeCode,CompanyTypeDescription FROM REG.tblCompanyType").ToList();
            List<Industry> industryList = _appDbContext.Industries
                .FromSqlRaw(
                    "SELECT LTRIM(RTRIM(IndustryCode)) As IndustryCode ,IndustryName FROM REG.tblIndustryCodes  order by IndustryCode ASC")
                .ToList();
            List<City> cityList = _appDbContext.Cities.FromSqlRaw("Select * from REG.tblCity").ToList();
            List<Regions> regionList = _appDbContext.Region
                .FromSqlRaw(
                    "Select Code As code, CodeDescription As codeDescription from [APW].[vwRegionsAPWCS] where Code Not IN('PNM')")
                .ToList();
            List<Scheme> schemeList = _appDbContext.Schemes
                .FromSqlRaw("SELECT * FROM REG.tblSchemeType where SchemeTypeCode <> 'INFR'").ToList();
            List<Banks> bankList =
                _appDbContext.Bank.FromSqlRaw("SELECT BankCode, BankName FROM Com.tblBanks").ToList();
            List<Branches> branchList = _appDbContext.Branch
                .FromSqlRaw("SELECT BranchCode, BranchName FROM Com.tblBranches").ToList();
            List<SelectListItem> options = new();
            options.Add(new SelectListItem { Value = "Y", Text = "Yes" });
            options.Add(new SelectListItem { Value = "N", Text = "No" });

            if (ModelState.IsValid)
                try
                {
                    string sql = "DECLARE @RowsAffected int, @ErrorNumber int, @ErrorMessage nvarchar(200) " +
                                 " EXEC[P4Portal].[uspUpdateEmployerBasicDetails] " +
                                 " @BusinessPartnerNumber = '" + model.BusinessPartnerNumber + "', " +
                                 " @SsrNumber = '" + model.SSRNumber + "', " +
                                 " @NPSInsurableEarnings = '" + model.WCIFWageBill + "', " +
                                 " @WCIFWageBill = '" + model.TotalWCIFEmployees + "', " +
                                 " @TotalNPSEmployees = '" + model.TotalNPSEmployees + "', " +
                                 " @TotalWCIFEmployees = '" + model.TotalWCIFEmployees + "', " +
                                 " @Address1 = '" + model.Address1 + "', " +
                                 " @Address2 = '" + model.Address2 + "', " +
                                 " @Address3 = '" + model.Address3 + "', " +
                                 " @Address4 = '" + model.Address4 + "', " +
                                 " @TownCode = '" + model.City + "', " +
                                 " @RegionCode = '" + model.RegionName + "', " +
                                 " @CountryCode = '" + model.CountryName + "', " +
                                 " @PostalAddress1 = '" + model.PostalAddress1 + "', " +
                                 " @PostalAddress2 = '" + model.PostalAddress2 + "', " +
                                 " @PostalAddress3 = '" + model.PostalAddress3 + "', " +
                                 " @PostalAddress4 = '" + model.PostalAddress4 + "', " +
                                 " @PostalTownCode = '" + model.PostalTownCode + "', " +
                                 " @ZoneCode = '" + model.ZoneName + "', " +
                                 " @PostalRegionCode = '" + model.PostalRegion + "', " +
                                 " @PostalCountryCode = '" + model.PostalCountry + "', " +
                                 " @MobilePhone = '" + model.MobilePhone + "', " +
                                 " @TelephoneNumber = '" + model.TelephoneNumber + "', " +
                                 " @EmailAddress = '" + model.EmailAddress + "', " +
                                 " @Website = '" + model.Website + "', " +
                                 " @UserId = '0', " +
                                 " @UserName = '" + _userManager.GetUserAsync(HttpContext.User).Result.Email + "', " +
                                 " @BankCode = '" + model.BankName + "', " +
                                 " @BranchCode = '" + model.BranchCode + "', " +
                                 " @AccountNumber = '" + model.AccountNumber + "', " +
                                 " @SchemeType = '" + model.SchemeType + "', " +
                                 " @RowsAffected = @RowsAffected OUTPUT,  " +
                                 " @ErrorNumber = @ErrorNumber OUTPUT, " +
                                 " @ErrorMessage = @ErrorMessage OUTPUT " +
                                 " SELECT  @RowsAffected as RowsAffected, @ErrorNumber as ErrorNumber, @ErrorMessage as ErrorMessage";

                    EmployerResult result = _appDbContext.EmployerResults.FromSqlRaw(sql).ToList().FirstOrDefault();
                    if (result.RowsAffected <= 0)
                    {
                        ModelState.AddModelError("", result.ErrorMessage);
                    }
                    else
                    {
                        ViewBag.CountrySelectList =
                            new SelectList(countryList, "Code", "Description", model.CountryName);
                        ViewBag.psCountrySelectList =
                            new SelectList(pscountryList, "Code", "Description", model.PostalCountry);
                        ViewBag.EmployerTypeSelectList = new SelectList(employerTypeList, "EmployerTypeCode",
                            "EmployerTypeDescription", model.EmployerType);
                        ViewBag.CompanyTypeSelectList = new SelectList(companyTypeList, "CompanyTypeCode",
                            "CompanyTypeDescription", model.CompanyType);
                        ViewBag.IndustrySelectList = new SelectList(industryList, "IndustryCode", "IndustryName",
                            model.IndustryCode);
                        ViewBag.TownSelectList = new SelectList(cityList, "CityCode", "CityName", model.City);
                        ViewBag.psTownSelectList =
                            new SelectList(cityList, "CityCode", "CityName", model.PostalTownCode);
                        ViewBag.RegionSelectList =
                            new SelectList(regionList, "code", "codeDescription", model.RegionName);
                        ViewBag.psRegionSelectList =
                            new SelectList(regionList, "code", "codeDescription", model.PostalRegion);
                        ViewBag.SchemeSelectList = new SelectList(schemeList, "SchemeTypeCode", "SchemeTypeDescription",
                            model.SchemeType);
                        ViewBag.BankSelectList = new SelectList(bankList, "BankCode", "BankName", model.BankName);
                        ViewBag.BranchSelectList2 =
                            new SelectList(branchList, "BranchCode", "BranchName", model.BranchCode);
                        ViewBag.apwcsSelectList = new SelectList(options, "Value", "Text", model.WCIFEmployer);
                        ViewBag.Result = "Record successfully updated!";
                        return View(model);
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Encountered an error while saving record. " + ex.Message);
                }

            ViewBag.CountrySelectList = new SelectList(countryList, "Code", "Description", model.CountryName);
            ViewBag.psCountrySelectList = new SelectList(pscountryList, "Code", "Description", model.PostalCountry);
            ViewBag.EmployerTypeSelectList = new SelectList(employerTypeList, "EmployerTypeCode",
                "EmployerTypeDescription", model.EmployerType);
            ViewBag.CompanyTypeSelectList = new SelectList(companyTypeList, "CompanyTypeCode", "CompanyTypeDescription",
                model.CompanyType);
            ViewBag.IndustrySelectList =
                new SelectList(industryList, "IndustryCode", "IndustryName", model.IndustryCode);
            ViewBag.TownSelectList = new SelectList(cityList, "CityCode", "CityName", model.City);
            ViewBag.psTownSelectList = new SelectList(cityList, "CityCode", "CityName", model.PostalTownCode);
            ViewBag.RegionSelectList = new SelectList(regionList, "code", "codeDescription", model.RegionName);
            ViewBag.psRegionSelectList = new SelectList(regionList, "code", "codeDescription", model.PostalRegion);
            ViewBag.SchemeSelectList =
                new SelectList(schemeList, "SchemeTypeCode", "SchemeTypeDescription", model.SchemeType);
            ViewBag.BankSelectList = new SelectList(bankList, "BankCode", "BankName", model.BankName);
            ViewBag.BranchSelectList2 = new SelectList(branchList, "BranchCode", "BranchName", model.BranchCode);
            ViewBag.apwcsSelectList = new SelectList(options, "Value", "Text", model.WCIFEmployer);
            return View(model);
        }

        public bool AttachFile(string fileName, string regionCode, string username, string ssnNumber, string bpNumber)
        {
            SqlConnection conn = null;
            string connectionString = _configuration.GetConnectionString("NPDbContextConnection");
            string fileIdentity = $"{_webHostEnvironment.WebRootPath}\\UploadFiles\\{fileName}";
            string extension = Path.GetExtension(fileIdentity);
            // string fileName = FileName.Replace(extension, "");  
            string errorMessage = string.Empty;

            conn = new SqlConnection(connectionString);
            conn.Open();

            SqlCommand sqlCommand = new();
            sqlCommand.Connection = conn;
            sqlCommand.CommandTimeout = 900000;
            sqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                sqlCommand.CommandText = "[SelfServicePortal].[uspInsertIntoDocumentStore]";
                sqlCommand.Parameters.Add("@BpNumber", SqlDbType.VarChar, 20).Value = bpNumber;
                sqlCommand.Parameters.Add("@SSN", SqlDbType.VarChar, 8).Value = ssnNumber;
                sqlCommand.Parameters.Add("@Reference", SqlDbType.VarChar, 200).Value = bpNumber;
                sqlCommand.Parameters.Add("@DocumentName", SqlDbType.VarChar, 400).Value =
                    Path.GetFileNameWithoutExtension(fileName);
                sqlCommand.Parameters.Add("@DocumentType", SqlDbType.VarChar, 20).Value = "P2";
                sqlCommand.Parameters.Add("@Filename", SqlDbType.VarChar, 200).Value = fileName;
                sqlCommand.Parameters.Add("@FileContent", SqlDbType.VarBinary).Value =
                    System.IO.File.ReadAllBytes(Path.GetFullPath(fileIdentity));
                sqlCommand.Parameters.Add("@FileExtension", SqlDbType.VarChar, 6).Value = Path.GetExtension(fileName);
                sqlCommand.Parameters.Add("@SourceModule", SqlDbType.VarChar, 30).Value = "Employer Registration";
                sqlCommand.Parameters.Add("@DocumentNotes", SqlDbType.VarChar, 400).Value = string.Empty + "";
                sqlCommand.Parameters.Add("@DateUploaded", SqlDbType.DateTime).Value = DateTime.Now;
                sqlCommand.Parameters.Add("@VerifiedBy", SqlDbType.VarChar, 60).Value = string.Empty + "";
                sqlCommand.Parameters.Add("@DateVerified", SqlDbType.DateTime).Value = new DateTime(9999, 12, 31);
                sqlCommand.Parameters.Add("@Deleted", SqlDbType.NVarChar, 1).Value = "0";
                sqlCommand.Parameters.Add("@DeletedBy", SqlDbType.NVarChar, 60).Value = string.Empty + "";
                sqlCommand.Parameters.Add("@DateDeleted", SqlDbType.DateTime).Value = new DateTime(9999, 12, 31);
                sqlCommand.Parameters.Add("@CancellationReason", SqlDbType.NVarChar, 50).Value = string.Empty + "";
                sqlCommand.Parameters.Add("@RegionCode", SqlDbType.VarChar, 3).Value = regionCode + "";
                sqlCommand.Parameters.Add("@UserName", SqlDbType.VarChar, 60).Value = username;
                sqlCommand.Parameters.Add("@RowsAffected", SqlDbType.BigInt).Direction = ParameterDirection.Output;
                sqlCommand.Parameters.Add("@ErrorNumber", SqlDbType.BigInt).Direction = ParameterDirection.Output;
                sqlCommand.Parameters.Add("@ErrorMessage", SqlDbType.VarChar, 200).Direction =
                    ParameterDirection.Output;

                sqlCommand.ExecuteNonQuery();

                long rowsAffected = Convert.ToInt64(sqlCommand.Parameters["@RowsAffected"].Value);

                rowsAffected = Convert.ToInt64(sqlCommand.Parameters["@RowsAffected"].Value);
                if (rowsAffected <= 0)
                {
                    errorMessage = Convert.ToString(sqlCommand.Parameters["@ErrorMessage"].Value);
                    return false;
                }

                return true;
            }
            catch (Exception exception)
            {
                return false;
            }
        }
    }
}