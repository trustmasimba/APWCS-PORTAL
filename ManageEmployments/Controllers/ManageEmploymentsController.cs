using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DinkToPdf;
using DinkToPdf.Contracts;
using ExcelDataReader;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Portal.AppClasses;
using Portal.Areas.Identity.Data;
using Portal.Contributions.Models;
using Portal.EmployerDetails.Models;
using Portal.EmployerDetails.Services.Find;
using Portal.EventLog.Services;
using Portal.ManageEmployments.Dto;
using Portal.ManageEmployments.Models;
using Portal.ManageEmployments.Services.Find;
using Portal.ManageEmployments.Services.Save;
using Portal.Models;
using Portal.SelectLists.Models;
using Portal.SelectLists.Services.Find;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.SendSms;
using Portal.Services.SendSms.Dtos;
using QRCoder;
using ColorMode = DinkToPdf.ColorMode;

namespace Portal.ManageEmployments.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ManageEmploymentsController : Controller
    {
        private readonly AppDbContext _appDbContext;
        private readonly IConverter _converter;
        private readonly IFindEmployeeListingService _findEmployeeListingService;
        private readonly IFindEmployeeService _findEmployeeService;
        private readonly IFindEmployerServices _findEmployerServices;
        private readonly IFindEmploymentsService _findEmploymentsService;
        private readonly IFindSelectListService _findSelectListService;
        private readonly ILogService _logService;
        private readonly ISaveEmployeeService _saveEmployeeService;
        private readonly ISendSmsService _sendSmsService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ManageEmploymentsController(
            IConverter converter,
            ILogService logService,
            AppDbContext appDbContext,
            ISendSmsService sendSmsService,
            UserManager<ApplicationUser> userManager,
            IFindEmployeeService findEmployeeService,
            ISaveEmployeeService saveEmployeeService,
            IFindEmployerServices findEmployerServices,
            IFindSelectListService findSelectListService,
            IFindEmploymentsService findEmploymentsService,
            IFindEmployeeListingService findEmployeeListingService)
        {
            _converter = converter;
            _logService = logService;
            _userManager = userManager;
            _appDbContext = appDbContext;
            _sendSmsService = sendSmsService;
            _saveEmployeeService = saveEmployeeService;
            _findEmployeeService = findEmployeeService;
            _findEmployerServices = findEmployerServices;
            _findSelectListService = findSelectListService;
            _findEmploymentsService = findEmploymentsService;
            _findEmployeeListingService = findEmployeeListingService;
        }

        private PropertyInfo getProperty(string name)
        {
            PropertyInfo[] properties = typeof(FormerEmployee).GetProperties();
            PropertyInfo prop = null;
            foreach (PropertyInfo item in properties)
            {
                prop = item;
                break;
            }

            return prop;
        }

        [HttpGet]
        public IActionResult CurrentEmployees()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> CurrentEmployeesAsync()
        {
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            List<CurrentEmployee> employees = new();
            _logService.LoadUser(currentUser, _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);
            long employerBusinessPartnerNumber =
                await _findEmployerServices.GetCurrentEmployerBusinessPartnerNumber(_userManager
                    .GetUserAsync(HttpContext.User).Result.SSRNumber);
            int totalrows = 0;
            int totalrowsafterfiltering = 0;
            IFormCollection requestFormData = Request.Form;
            string searchValue = requestFormData["search[value]"].ToString();

            int skip = Convert.ToInt32(requestFormData["start"].ToString());
            int pageSize = Convert.ToInt32(requestFormData["length"].ToString());

            StringValues tempOrder = new[] { "" };

            if (requestFormData.TryGetValue("order[0][column]", out tempOrder))
            {
                string columnIndex = requestFormData["order[0][column]"].ToString();
                string sortDirection = requestFormData["order[0][dir]"].ToString();
                tempOrder = new[] { "" };

                if (requestFormData.TryGetValue($"columns[{columnIndex}][data]", out tempOrder))
                    //var columName = requestFormData[$"columns[{columnIndex}][data]"].ToString();
                    if (pageSize > 0)
                        //var prop = getProperty(columnIndex);
                        try
                        {
                            CurrentEmployeesDto currentEmployeesDto =
                                await _findEmployeeListingService.GetCurrentEmployeesAsync(
                                    employerBusinessPartnerNumber,
                                    columnIndex, sortDirection, searchValue);
                            employees = currentEmployeesDto.CurrentEmployees.Skip(skip).Take(pageSize).ToList();

                            totalrows = currentEmployeesDto.Totalrows;
                            totalrowsafterfiltering = currentEmployeesDto.Totalrowsafterfiltering;
                            // Serilog.Log.Information($"Former Employees =>View employees with details: BPN - {employerBusinessPartnerNumber},  SortCol - {columnIndex}, SortDirection - {sortDirection}, serch value - {searchValue}");
                        }
                        catch (Exception)
                        {
                            //Serilog.Log.Error($"Former Employees => Error - {ex.Message}");
                        }
            }

            dynamic response = new
            {
                draw = requestFormData["draw"],
                data = employees,
                recordsTotal = totalrows,
                recordsFiltered = totalrowsafterfiltering
            };
            return Ok(response);
        }

        [HttpGet]
        public IActionResult FormerEmployees()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> FormerEmployeesAsync()
        {
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            List<FormerEmployee> employees = new();
            _logService.LoadUser(currentUser, _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);
            long employerBusinessPartnerNumber =
                await _findEmployerServices.GetCurrentEmployerBusinessPartnerNumber(_userManager
                    .GetUserAsync(HttpContext.User).Result.SSRNumber);
            int totalrows = 0;
            int totalrowsafterfiltering = 0;
            IFormCollection requestFormData = Request.Form;
            string searchValue = requestFormData["search[value]"].ToString();

            int skip = Convert.ToInt32(requestFormData["start"].ToString());
            int pageSize = Convert.ToInt32(requestFormData["length"].ToString());

            StringValues tempOrder = new[] { "" };

            if (requestFormData.TryGetValue("order[0][column]", out tempOrder))
            {
                string columnIndex = requestFormData["order[0][column]"].ToString();
                string sortDirection = requestFormData["order[0][dir]"].ToString();
                tempOrder = new[] { "" };

                if (requestFormData.TryGetValue($"columns[{columnIndex}][data]", out tempOrder))
                    //var columName = requestFormData[$"columns[{columnIndex}][data]"].ToString();
                    if (pageSize > 0)
                        //var prop = getProperty(columnIndex);
                        try
                        {
                            FormerEmployeesDto formerEmployeesDto =
                                await _findEmployeeListingService.GetFormerEmployeesAsync(employerBusinessPartnerNumber,
                                    columnIndex, sortDirection, searchValue);
                            employees = formerEmployeesDto.FormerEmployees.Skip(skip).Take(pageSize).ToList();

                            totalrows = formerEmployeesDto.Totalrows;
                            totalrowsafterfiltering = formerEmployeesDto.Totalrowsafterfiltering;
                            //Serilog.Log.Information($"Former Employees =>View employees with details: BPN - {employerBusinessPartnerNumber},  SortCol - {columnIndex}, SortDirection - {sortDirection}, serch value - {searchValue}");
                        }
                        catch (Exception)
                        {
                            //Serilog.Log.Error($"Former Employees => Error - {ex.Message}");
                        }
            }

            dynamic response = new
            {
                draw = requestFormData["draw"],
                data = employees,
                recordsTotal = totalrows,
                recordsFiltered = totalrowsafterfiltering
            };
            return Ok(response);
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> FindPersonAsync(string selectFilterBy, string searchPhrase)
        {
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result?.Email;
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;
            _logService.LoadUser(currentUser, ssrNumber);

            FindPersonBasicDetailsResponseDto findPersonBasicDetails =
                await _findEmployeeService.GetEmployeeDetailsAsync(selectFilterBy, searchPhrase);

            if (findPersonBasicDetails.IsSuccessful)
            {
                long personBusinessPartnerNumber = findPersonBasicDetails.personBasicDetails.BusinessPartnerNumber;

                long employBusinessPartnerNumber =
                    await _findEmployerServices.GetCurrentEmployerBusinessPartnerNumber(ssrNumber);
                EmploymentsDto employmentsDto =
                    await _findEmploymentsService
                        .GetEmploymentsAsync(personBusinessPartnerNumber, employBusinessPartnerNumber);

                ViewBag.businessPartnerNumber = personBusinessPartnerNumber;
                ViewBag.ssnNumber = findPersonBasicDetails.personBasicDetails.SSNNumber;
                ViewBag.idNumber = findPersonBasicDetails.personBasicDetails.IDNumber;
                ViewBag.fullName = findPersonBasicDetails.personBasicDetails.FullName;
                ViewBag.gender = findPersonBasicDetails.personBasicDetails.Gender;
                ViewBag.Employments = employmentsDto.Employments;
                return View("PersonDetailsAndEmployments");
            }

            if (selectFilterBy.ToUpper().Equals("NID") || selectFilterBy.ToUpper().Equals("FID"))
                TempData["idNumber"] = searchPhrase.ToUpper().Replace(" ", "");
            else
                TempData["idNumber"] = "";
            return RedirectToAction("RegisterEmployee");
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> ValidateEmployeeCommencementDate(long bpNumber, DateTime valueDate)
        {
            bool result = false;
            int rowsfound = 0;
            try
            {
                using (DbCommand cmd = _appDbContext.Database.GetDbConnection().CreateCommand())
                {
                    cmd.CommandText = "[REG].[uspIsEmployeeCommencementDateAfterEmployerNLEDate]";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@BPNumber", SqlDbType.BigInt)
                        { Value = Convert.ToInt64(bpNumber) });
                    cmd.Parameters.Add(new SqlParameter("@ValueDate", SqlDbType.DateTime) { Value = valueDate });
                    cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int)
                        { Direction = ParameterDirection.Output });
                    if (cmd.Connection.State != ConnectionState.Open) cmd.Connection.Open();
                    await cmd.ExecuteNonQueryAsync();

                    rowsfound = Convert.ToInt32(cmd.Parameters["@RowsAffected"].Value);

                    if (rowsfound == 0)
                        result = true;
                    else result = false;
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpGet]
        public async Task<IActionResult> RegisterEmployeeAsync()
        {
            Person person = new()
            {
                IDNumber = TempData["idNumber"].ToString()
            };

            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;

            CurrentEmployer currentEmployer = await _findEmployerServices.GetCurrentEmployerDetails(ssrNumber);
            string userName = _userManager.GetUserAsync(HttpContext.User).Result?.UserName;
            _logService.LoadUser(userName, ssrNumber);
            person.RegistrationDate = currentEmployer?.CommencementDate ?? DateTime.Now.AddDays(1);
            await LoadLookUpListsAsync();
            return View(person);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterEmployeeAsync(Person model)
        {
            CurrentEmployer currentEmployer =
                await _findEmployerServices.GetCurrentEmployerDetails(_userManager.GetUserAsync(HttpContext.User).Result
                    .SSRNumber);
            string userName = _userManager.GetUserAsync(HttpContext.User).Result.UserName;
            if (currentEmployer == null)
                ModelState.AddModelError("", "Employer details not found make sure you have valid session");

            _logService.LoadUser(userName, _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);

            Person personWithCurrency = model;

            if (ModelState.IsValid)
            {
                StatusResponse statusResponse =
                    await _saveEmployeeService.AddEmployeeAsync(model, userName, currentEmployer.BusinessPartnerNumber);
                if (!statusResponse.IsSuccessful)
                {
                    ModelState.AddModelError("", statusResponse.Message);
                }
                else
                {
                    ViewBag.Result = statusResponse.Message;

                    ModelState.Clear();
                    return View(new Person());
                }
            }

            string messages = string.Join(", ", ModelState.Values
                .SelectMany(x => x.Errors)
                .Select(x => x.ErrorMessage));
            // Serilog.Log.Information($"Register Employee => {messages}.");
            await LoadLookUpListsAsync();
            return View(model);
        }

        private async Task LoadLookUpListsAsync()
        {
            ViewBag.NationalitySelectList = new SelectList(await _findSelectListService.GetNationalities(),
                "NationalityCode", "NationalityDescription");
            ViewBag.TypeOfPersonSelectList = new SelectList(await _findSelectListService.GetPersonTypes(),
                "PersonTypeCode", "PersonTypeDescription");
            ViewBag.TitleSelectList =
                new SelectList(await _findSelectListService.GetTitles(), "TitleCode", "TitleDescription");
            ViewBag.SexSelectList = new SelectList(await _findSelectListService.GetGender(), "Code", "CodeDescription");

            List<Currency> currencies = await _findSelectListService.GetActiveAndInactiveCurrencies();

            ViewBag.CurrencySelectList = new SelectList(currencies, "CurrencyName", "CurrencyName");
            ViewBag.MaritalStatusSelectList = new SelectList(await _findSelectListService.GetMaritalStatuses(), "Code",
                "CodeDescription");
            ViewBag.CitizenshipSelectList = new SelectList(await _findSelectListService.GetCitizenship(),
                "CitizenshipCode", "CitizenshipDescription");
            ViewBag.CountrySelectList =
                new SelectList(await _findSelectListService.GetCountries(), "Code", "Description");
            ViewBag.TownSelectList = new SelectList(await _findSelectListService.GetCities(), "CityCode", "CityName");
            ViewBag.RegionSelectList =
                new SelectList(await _findSelectListService.GetRegions(), "code", "codeDescription");
            ViewBag.StatusOfEmploymentSelectList = new SelectList(await _findSelectListService.GetEmploymentStatuses(),
                "StatusOfEmploymentCode", "StatusOfEmploymentDescription");
            ViewBag.NatureOfEmploymentSelectList = new SelectList(await _findSelectListService.GetEmploymentNatures(),
                "NatureOfEmploymentCode", "NatureOfEmploymentDescription");
            ViewBag.MinistrySelectList = new SelectList(await _findSelectListService.GetMinistries(),
                "GovernmentMinistryCode", "GovernmentMinistryDescription");
        }

        [HttpPost]
        public async Task<IActionResult> MassRegistrationValidationsAsync(IFormFile formFile, string hasHeader)
        {
            bool IsHeader;
            if (hasHeader.Equals("on")) IsHeader = true;
            else IsHeader = false;
            byte[] byteFile;
            List<MassRegistrationEmployeeDto> employees = new();
            IdNumber idValidation = new();
            DateTime commencementDate = DateTime.Now;
            string SSRNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber.ToUpper();
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.UserName;

            _logService.LoadUser(currentUser, _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);

            CurrentEmployer currentEmployer =
                await _findEmployerServices.GetCurrentEmployerDetails(_userManager.GetUserAsync(HttpContext.User).Result
                    .SSRNumber.ToUpper());
            if (currentEmployer is not null) commencementDate = currentEmployer.CommencementDate;

            try
            {
                string sourcedoc = DateTime.Now.ToString("ddMMyyyyHHmmss") + "-" + formFile.FileName;
                string batchNo = SSRNumber + "-" + DateTime.Now.ToString("ddMMyyyyHHmmss");
                string Extension = Path.GetExtension(formFile.FileName);
                using (MemoryStream memoryStream = new())
                {
                    await formFile.CopyToAsync(memoryStream);
                    byteFile = memoryStream.ToArray();
                }

                ;

                AttachmentDto attachmentDto = new()
                {
                    FileContent = byteFile,
                    FileExtension = Extension,
                    FileNameWithoutExtension = formFile.FileName.Replace(Extension, "")
                };

                string ThisSSRNumber;
                string ThisNationality;
                string ThisIDnumber;
                decimal ThisSalary;
                bool successDOB;
                DateTime ThisDOB;
                bool successDOE;
                DateTime ThisDOE;
                bool successSalary;
                int TotalRecords = 0;
                int TotalSuccess = 0;
                int TotalErrors = 0;

                HttpContext.Session.SetString("MassRegistrationFile", JsonConvert.SerializeObject(attachmentDto));

                if (Extension.Equals(".xls") | Extension.Equals(".xlsx"))
                {
                    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                    using (MemoryStream stream = new())
                    {
                        await formFile.CopyToAsync(stream);
                        stream.Position = 0;
                        using IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream);
                        ExcelDataSetConfiguration conf = new()
                        {
                            ConfigureDataTable = _ => new ExcelDataTableConfiguration()
                        };

                        DataSet dataSet = reader.AsDataSet(conf);
                        DataTable dataTable = dataSet.Tables[0];

                        int columnCount = dataTable.Columns.Count;

                        if (columnCount < 30)
                        {
                            ViewBag.ErrorMessage =
                                "The Employee registration file supplied is not in the correct format, Please refer to help document for directions on how to upload Employee Mass Registration files";
                            // Serilog.Log.Error($"Mass Employee Registration => {ViewBag.ErrorMessage}");
                            return View("Errors");
                        }

                        while (reader.Read()) //Each ROW
                        {
                            if (IsHeader == false)
                            {
                                string isOk = "True";
                                string errors = null;
                                MassRegistrationEmployeeDto person = new();

                                ThisSSRNumber = Convert.ToString(reader.GetValue(1)).Trim().ToUpper();
                                if (ThisSSRNumber.Equals(SSRNumber))
                                {
                                    person.SSRNumber = ThisSSRNumber;
                                }
                                else
                                {
                                    person.SSRNumber = ThisSSRNumber;
                                    errors +=
                                        "*Invalid SSR, The SSR of employees you are uploading and your SSR must match. ";
                                    isOk = "False";
                                }

                                ThisNationality = Convert.ToString(reader.GetValue(7)).Trim().ToUpper();
                                if (ThisNationality.Length < 2)
                                {
                                    errors +=
                                        "*Invalid Nationality format. ";
                                    isOk = "False";
                                    person.Nationality = Convert.ToString(reader.GetValue(7)).Trim().ToUpper();
                                }
                                else
                                {
                                    person.Nationality = Convert.ToString(reader.GetValue(7)).Trim().ToUpper();
                                }

                                ThisIDnumber = Convert.ToString(reader.GetValue(0));
                                if (ThisIDnumber.Length > 5)
                                {
                                    if (person.Nationality.Equals("ZW"))
                                    {
                                        if (idValidation.IsValidIdNumber(ThisIDnumber.Replace(" ", "")))
                                        {
                                            person.NationalIdNumber =
                                                idValidation.FormatId(Convert.ToString(reader.GetValue(0))
                                                    .Replace(" ", ""));
                                            //FindPersonBasicDetailsResponseDto findPersonBasicDetails = await _findEmployeeService.GetEmployeeDetailsAsync("FID", person.NationalIdNumber);
                                            //if (findPersonBasicDetails.IsSuccessful)
                                            //{
                                            //    PersonBP = findPersonBasicDetails.personBasicDetails.BusinessPartnerNumber;
                                            //}
                                        }
                                        else
                                        {
                                            person.NationalIdNumber = Convert.ToString(reader.GetValue(0));
                                            errors += "*National Identity number is not in the correct format.";
                                            isOk = "False";
                                        }
                                    }
                                    else
                                    {
                                        person.NationalIdNumber = ThisIDnumber;
                                        //FindPersonBasicDetailsResponseDto findPersonBasicDetails = await _findEmployeeService.GetEmployeeDetailsAsync("FID", person.NationalIdNumber);
                                        //if (findPersonBasicDetails.IsSuccessful)
                                        //{
                                        //    PersonBP = findPersonBasicDetails.personBasicDetails.BusinessPartnerNumber;
                                        //}
                                    }
                                }
                                else
                                {
                                    person.NationalIdNumber = Convert.ToString(reader.GetValue(0));
                                    errors += "*National Identity number is not in the correct format.";
                                    isOk = "False";
                                }


                                if (Convert.ToString(reader.GetValue(2)).Trim().ToUpper().Length < 0)
                                {
                                    person.Title = Convert.ToString(reader.GetValue(2)).Trim().ToUpper();
                                    errors += "*Title is required.";
                                    isOk = "False";
                                }
                                else
                                {
                                    person.Title = Convert.ToString(reader.GetValue(2)).Trim().ToUpper();
                                }

                                if (Convert.ToString(reader.GetValue(3)).Trim().ToUpper().Length < 2 ||
                                    Convert.ToString(reader.GetValue(3)).Trim().ToUpper().Length > 100)
                                {
                                    person.Firstname = Convert.ToString(reader.GetValue(3)).Trim().ToUpper();
                                    errors += "*The First Name must be at least 2 and at max 100 characters long.";
                                    isOk = "False";
                                }
                                else
                                {
                                    person.Firstname = Convert.ToString(reader.GetValue(3)).Trim().ToUpper();
                                }

                                person.OtherName = Convert.ToString(reader.GetValue(4)).Trim().ToUpper();
                                if (Convert.ToString(reader.GetValue(5)).Trim().ToUpper().Length < 2 ||
                                    Convert.ToString(reader.GetValue(5)).Trim().ToUpper().Length > 100)
                                {
                                    person.Surname = Convert.ToString(reader.GetValue(5)).Trim().ToUpper();
                                    errors += "*The Surname must be at least 2 and at max 100 characters long.";
                                    isOk = "False";
                                }
                                else
                                {
                                    person.Surname = Convert.ToString(reader.GetValue(5)).Trim().ToUpper();
                                }

                                if (Convert.ToString(reader.GetValue(6)).Trim().ToUpper().Length < 0)
                                {
                                    person.MaritalStatus = Convert.ToString(reader.GetValue(6)).Trim().ToUpper();
                                    errors += "*Marital Status is required.";
                                    isOk = "False";
                                }
                                else
                                {
                                    person.MaritalStatus = Convert.ToString(reader.GetValue(6)).Trim().ToUpper();
                                }

                                if (Convert.ToString(reader.GetValue(8)).Trim().ToUpper().Length < 0)
                                {
                                    person.Citizenship = Convert.ToString(reader.GetValue(8)).Trim().ToUpper();
                                    errors += "*Marital Status is required.";
                                    isOk = "False";
                                }
                                else
                                {
                                    person.Citizenship = Convert.ToString(reader.GetValue(8)).Trim().ToUpper();
                                }

                                successDOB =
                                    DateTime.TryParse(
                                        Convert.ToString(reader.GetValue(9)).Replace(".", "/").Replace("-", "/"),
                                        out ThisDOB);
                                if (successDOB)
                                {
                                    person.BirthDate = ThisDOB.ToString("dd/MM/yyyy");
                                }
                                else
                                {
                                    person.BirthDate = Convert.ToString(reader.GetValue(9));
                                    errors += "*Failed conversion of Birth Date to Date format.";
                                    isOk = "False";
                                }

                                if (Convert.ToString(reader.GetValue(10)).Trim().ToUpper().Length < 0)
                                {
                                    person.Streetnumber = Convert.ToString(reader.GetValue(10)).Trim().ToUpper();
                                    errors += "*Street Number is required.";
                                    isOk = "False";
                                }
                                else
                                {
                                    person.Streetnumber = Convert.ToString(reader.GetValue(10)).Trim().ToUpper();
                                }

                                if (Convert.ToString(reader.GetValue(11)).Trim().ToUpper().Length < 0)
                                {
                                    person.StreetName = Convert.ToString(reader.GetValue(11)).Trim().ToUpper();
                                    errors += "*Street Name is required.";
                                    isOk = "False";
                                }
                                else
                                {
                                    person.StreetName = Convert.ToString(reader.GetValue(11)).Trim().ToUpper();
                                }

                                person.Surburb = Convert.ToString(reader.GetValue(12)).Trim().ToUpper();
                                if (Convert.ToString(reader.GetValue(13)).Trim().ToUpper().Length < 0)
                                {
                                    person.Town = Convert.ToString(reader.GetValue(13)).Trim().ToUpper();
                                    errors += "*Town is required.";
                                    isOk = "False";
                                }
                                else
                                {
                                    person.Town = Convert.ToString(reader.GetValue(13)).Trim().ToUpper();
                                }

                                person.Region = Convert.ToString(reader.GetValue(14)).Trim().ToUpper();
                                if (Convert.ToString(reader.GetValue(15)).Trim().ToUpper().Length < 0)
                                {
                                    person.Country = Convert.ToString(reader.GetValue(15)).Trim().ToUpper();
                                    errors += "*Country is required.";
                                    isOk = "False";
                                }
                                else
                                {
                                    person.Country = Convert.ToString(reader.GetValue(15)).Trim().ToUpper();
                                }

                                if (Convert.ToString(reader.GetValue(16)).Trim().ToUpper().Length < 0)
                                {
                                    person.PostalCode = Convert.ToString(reader.GetValue(16)).Trim().ToUpper();
                                    errors += "*Postal Code is required.";
                                    isOk = "False";
                                }
                                else
                                {
                                    person.PostalCode = Convert.ToString(reader.GetValue(16)).Trim().ToUpper();
                                }

                                person.TelePhoneNumber = Convert.ToString(reader.GetValue(17)).Trim().ToUpper();
                                person.EmailAddress = Convert.ToString(reader.GetValue(18)).Trim().ToUpper();
                                person.BirthCertificatenumber = Convert.ToString(reader.GetValue(19)).Trim().ToUpper();
                                person.DriversLicenceNumber = Convert.ToString(reader.GetValue(20)).Trim().ToUpper();
                                person.PassportNumber = Convert.ToString(reader.GetValue(21)).Trim().ToUpper();
                                person.NatureofEmployment = Convert.ToString(reader.GetValue(22)).Trim().ToUpper();
                                person.CurrentWorksNumber = Convert.ToString(reader.GetValue(23)).Trim().ToUpper();
                                person.EmployeeType = Convert.ToString(reader.GetValue(24)).Trim().ToUpper();
                                successDOE =
                                    DateTime.TryParse(
                                        Convert.ToString(reader.GetValue(25)).Replace(".", "/").Replace("-", "/"),
                                        out ThisDOE);
                                if (successDOE)
                                {
                                    person.DateofEmployment = ThisDOE.ToString("dd/MM/yyyy");
                                    int registrationOnStart = (ThisDOE - commencementDate).Days;
                                    if (registrationOnStart < 0)
                                    {
                                        errors += "*Employee Start Date cannot be less than company Registration date.";
                                        isOk = "False";
                                    }
                                }
                                else
                                {
                                    person.DateofEmployment = Convert.ToString(reader.GetValue(25));
                                    errors += "*Failed conversion of Employment Date to Date format.";
                                    isOk = "False";
                                }

                                if (successDOB && successDOE)
                                {
                                    int workingAge = ThisDOE.Year - ThisDOB.Year;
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

                                person.Station = Convert.ToString(reader.GetValue(26)).Trim().ToUpper();
                                successSalary = decimal.TryParse(Convert.ToString(reader.GetValue(27)), out ThisSalary);
                                if (successDOE)
                                {
                                    person.Salary = Math.Round(ThisSalary, 2).ToString();
                                }
                                else
                                {
                                    person.Salary = Convert.ToString(reader.GetValue(27));
                                    errors += "*Failed conversion of Salary Date to Money format.";
                                    isOk = "False";
                                }

                                person.Ministry = Convert.ToString(reader.GetValue(28)).Trim().ToUpper();
                                person.Occupation = Convert.ToString(reader.GetValue(29)).Trim().ToUpper();

                                //bool conflictingEmployments = await _findEmploymentsService.HasOpenEmploymentAsync(PersonBP.ToString(), currentEmployer.BusinessPartnerNumber.ToString(), 0, Convert.ToDateTime(person.DateofEmployment), new DateTime(9999, 12, 31));
                                //if (conflictingEmployments)
                                //{
                                //    errors += "*.There is a conflict employments.";
                                //    isOk = "False";
                                //}

                                person.IsOK = isOk;
                                if (isOk.Equals("True"))
                                {
                                    person.ErrMsg = "";
                                    TotalSuccess += 1;
                                }
                                else
                                {
                                    person.ErrMsg = errors;
                                    TotalErrors += 1;
                                }

                                person.BatchNo = batchNo;
                                employees.Add(person);
                                TotalRecords += 1;
                            }

                            IsHeader = false;
                        }
                    }
                }
                else if (Extension.Equals(".csv"))
                {
                    //using var streamReader = System.IO.File.OpenText(fileidentity);
                    using StreamReader streamReader = new(formFile.OpenReadStream());
                    if (streamReader.ReadLine().Split(new[] { ',' }).Count() < 30)
                    {
                        ViewBag.ErrorMessage =
                            "The contributions file supplied is not in the correct format, Please refer to help document for directions on how to upload P4 forms";
                        //Serilog.Log.Error($"Upload Contributions => {ViewBag.ErrorMessage}");
                        return View("Errors");
                    }

                    while (!streamReader.EndOfStream)
                    {
                        if (IsHeader == false)
                        {
                            string line = streamReader.ReadLine();
                            string[] data = line.Split(new[] { ',' });
                            int columnCount = line.Split(new[] { ',' }).Count();
                            ////if (columnCount != 14)
                            ////{

                            ////}
                            string isOk = "True";
                            string errors = "";
                            MassRegistrationEmployeeDto person = new();

                            ThisSSRNumber = Convert.ToString(data[1]).Trim().ToUpper();
                            if (ThisSSRNumber.Equals(SSRNumber))
                            {
                                person.SSRNumber = ThisSSRNumber;
                            }
                            else
                            {
                                person.SSRNumber = ThisSSRNumber;
                                errors +=
                                    "*Invalid SSR, The SSR of employees you are uploading and your SSR must match. ";
                                isOk = "False";
                            }

                            ThisNationality = Convert.ToString(data[7]).Trim().ToUpper();
                            if (ThisNationality.Length < 2)
                            {
                                errors +=
                                    "*Invalid Nationality format. ";
                                isOk = "False";
                                person.Nationality = Convert.ToString(data[7]).Trim().ToUpper();
                            }
                            else
                            {
                                person.Nationality = Convert.ToString(data[7]).Trim().ToUpper();
                            }

                            ThisIDnumber = Convert.ToString(data[0]);
                            if (ThisIDnumber.Length > 5)
                            {
                                if (person.Nationality.Equals("ZW"))
                                {
                                    if (idValidation.IsValidIdNumber(ThisIDnumber.Replace(" ", "")))
                                    {
                                        person.NationalIdNumber =
                                            idValidation.FormatId(Convert.ToString(data[0]).Replace(" ", ""));
                                        //FindPersonBasicDetailsResponseDto findPersonBasicDetails = await _findEmployeeService.GetEmployeeDetailsAsync("NID", person.NationalIdNumber);
                                        //if (findPersonBasicDetails.IsSuccessful)
                                        //{
                                        //    PersonBP = findPersonBasicDetails.personBasicDetails.BusinessPartnerNumber;
                                        //}
                                    }
                                    else
                                    {
                                        person.NationalIdNumber = Convert.ToString(data[0]);
                                        errors += "*National Identity number is not in the correct format.";
                                        isOk = "False";
                                    }
                                }
                                else
                                {
                                    person.NationalIdNumber = ThisIDnumber;
                                    //FindPersonBasicDetailsResponseDto findPersonBasicDetails = await _findEmployeeService.GetEmployeeDetailsAsync("FID", person.NationalIdNumber);
                                    //if (findPersonBasicDetails.IsSuccessful)
                                    //{
                                    //    PersonBP = findPersonBasicDetails.personBasicDetails.BusinessPartnerNumber;
                                    //}
                                }
                            }
                            else
                            {
                                person.NationalIdNumber = Convert.ToString(data[0]);
                                errors += "*National Identity number is not in the correct format.";
                                isOk = "False";
                            }

                            if (Convert.ToString(data[2]).Trim().ToUpper().Length < 0)
                            {
                                person.Title = Convert.ToString(data[2]).Trim().ToUpper();
                                errors += "*Title is required.";
                                isOk = "False";
                            }
                            else
                            {
                                person.Title = Convert.ToString(data[2]).Trim().ToUpper();
                            }

                            if (Convert.ToString(data[3]).Trim().ToUpper().Length < 2 ||
                                Convert.ToString(data[3]).Trim().ToUpper().Length > 100)
                            {
                                person.Firstname = Convert.ToString(data[3]).Trim().ToUpper();
                                errors += "*The First Name must be at least 2 and at max 100 characters long.";
                                isOk = "False";
                            }
                            else
                            {
                                person.Firstname = Convert.ToString(data[3]).Trim().ToUpper();
                            }

                            person.OtherName = Convert.ToString(data[4]).Trim().ToUpper();
                            if (Convert.ToString(data[5]).Trim().ToUpper().Length < 2 ||
                                Convert.ToString(data[5]).Trim().ToUpper().Length > 100)
                            {
                                person.Surname = Convert.ToString(data[5]).Trim().ToUpper();
                                errors += "*The Surname must be at least 2 and at max 100 characters long.";
                                isOk = "False";
                            }
                            else
                            {
                                person.Surname = Convert.ToString(data[5]).Trim().ToUpper();
                            }

                            if (Convert.ToString(data[6]).Trim().ToUpper().Length < 0)
                            {
                                person.MaritalStatus = Convert.ToString(data[6]).Trim().ToUpper();
                                errors += "*Marital Status is required.";
                                isOk = "False";
                            }
                            else
                            {
                                person.MaritalStatus = Convert.ToString(data[6]).Trim().ToUpper();
                            }

                            if (Convert.ToString(data[8]).Trim().ToUpper().Length < 0)
                            {
                                person.Citizenship = Convert.ToString(data[8]).Trim().ToUpper();
                                errors += "*Marital Status is required.";
                                isOk = "False";
                            }
                            else
                            {
                                person.Citizenship = Convert.ToString(data[8]).Trim().ToUpper();
                            }

                            successDOB =
                                DateTime.TryParse(Convert.ToString(data[9]).Replace(".", "/").Replace("-", "/"),
                                    out ThisDOB);
                            if (successDOB)
                            {
                                person.BirthDate = ThisDOB.ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                person.BirthDate = Convert.ToString(data[9]);
                                errors += "*Failed conversion of Birth Date to Date format.";
                                isOk = "False";
                            }

                            if (Convert.ToString(data[10]).Trim().ToUpper().Length < 0)
                            {
                                person.Streetnumber = Convert.ToString(data[10]).Trim().ToUpper();
                                errors += "*Street Number is required.";
                                isOk = "False";
                            }
                            else
                            {
                                person.Streetnumber = Convert.ToString(data[10]).Trim().ToUpper();
                            }

                            if (Convert.ToString(data[11]).Trim().ToUpper().Length < 0)
                            {
                                person.StreetName = Convert.ToString(data[11]).Trim().ToUpper();
                                errors += "*Street Name is required.";
                                isOk = "False";
                            }
                            else
                            {
                                person.StreetName = Convert.ToString(data[11]).Trim().ToUpper();
                            }

                            person.Surburb = Convert.ToString(data[12]).Trim().ToUpper();
                            if (Convert.ToString(data[13]).Trim().ToUpper().Length < 0)
                            {
                                person.Town = Convert.ToString(data[13]).Trim().ToUpper();
                                errors += "*Town is required.";
                                isOk = "False";
                            }
                            else
                            {
                                person.Town = Convert.ToString(data[13]).Trim().ToUpper();
                            }

                            person.Region = Convert.ToString(data[14]).Trim().ToUpper();
                            if (Convert.ToString(data[15]).Trim().ToUpper().Length < 0)
                            {
                                person.Country = Convert.ToString(data[15]).Trim().ToUpper();
                                errors += "*Country is required.";
                                isOk = "False";
                            }
                            else
                            {
                                person.Country = Convert.ToString(data[15]).Trim().ToUpper();
                            }

                            if (Convert.ToString(data[16]).Trim().ToUpper().Length < 0)
                            {
                                person.PostalCode = Convert.ToString(data[16]).Trim().ToUpper();
                                errors += "*Postal Code is required.";
                                isOk = "False";
                            }
                            else
                            {
                                person.PostalCode = Convert.ToString(data[16]).Trim().ToUpper();
                            }

                            person.TelePhoneNumber = Convert.ToString(data[17]).Trim().ToUpper();
                            person.EmailAddress = Convert.ToString(data[18]).Trim().ToUpper();
                            person.BirthCertificatenumber = Convert.ToString(data[19]).Trim().ToUpper();
                            person.DriversLicenceNumber = Convert.ToString(data[20]).Trim().ToUpper();
                            person.PassportNumber = Convert.ToString(data[21]).Trim().ToUpper();
                            person.NatureofEmployment = Convert.ToString(data[22]).Trim().ToUpper();
                            person.CurrentWorksNumber = Convert.ToString(data[23]).Trim().ToUpper();
                            person.EmployeeType = Convert.ToString(data[24]).Trim().ToUpper();
                            successDOE =
                                DateTime.TryParse(Convert.ToString(data[25]).Replace(".", "/").Replace("-", "/"),
                                    out ThisDOE);
                            if (successDOE)
                            {
                                person.DateofEmployment = ThisDOE.ToString("dd/MM/yyyy");
                                int registrationOnStart = (ThisDOE - commencementDate).Days;
                                if (registrationOnStart < 0)
                                {
                                    errors += "*Employee Start Date cannot be less than company Registration date.";
                                    isOk = "False";
                                }
                            }
                            else
                            {
                                person.DateofEmployment = Convert.ToString(data[25]);
                                errors += "*Failed conversion of Employment Date to Date format.";
                                isOk = "False";
                            }

                            if (successDOB && successDOE)
                            {
                                int workingAge = ThisDOE.Year - ThisDOB.Year;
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

                            person.Station = Convert.ToString(data[26]).Trim().ToUpper();
                            successSalary = decimal.TryParse(Convert.ToString(data[27]), out ThisSalary);
                            if (successDOE)
                            {
                                person.Salary = Math.Round(ThisSalary, 2).ToString();
                            }
                            else
                            {
                                person.Salary = Convert.ToString(data[27]);
                                errors += "*Failed conversion of Salary Date to Money format.";
                                isOk = "False";
                            }

                            person.Ministry = Convert.ToString(data[28]).Trim().ToUpper();
                            person.Occupation = Convert.ToString(data[29]).Trim().ToUpper();
                            //bool conflictingEmployments = await _findEmploymentsService.HasOpenEmploymentAsync(PersonBP.ToString(), currentEmployer.BusinessPartnerNumber.ToString(), 0, Convert.ToDateTime(person.DateofEmployment), new DateTime(9999, 12, 31));
                            //if (conflictingEmployments)
                            //{
                            //    errors += "*.There is a conflict employments.";
                            //    isOk = "False";
                            //}
                            person.IsOK = isOk;
                            if (isOk.Equals("True"))
                            {
                                person.ErrMsg = "";
                                TotalSuccess += 1;
                            }
                            else
                            {
                                person.ErrMsg = errors;
                                TotalErrors += 1;
                            }

                            person.BatchNo = batchNo;
                            employees.Add(person);
                            TotalRecords += 1;
                        }

                        IsHeader = false;
                    }
                }
                else
                {
                    ViewBag.ErrorMessage =
                        "Invalid file format, Recommend formats are .csv/.xls/.xlsx. Please refer to help document for directions on how to upload Employee Mass Registration forms";
                    return View("Errors");
                }

                ViewData["LOCK"] = "FALSE";
                decimal percSuccess = (decimal)TotalSuccess / TotalRecords * 100;
                ViewData["TOTALSUCCESS"] = TotalSuccess;
                ViewData["TOTALERRORS"] = TotalErrors;
                ViewData["TOTALREC"] = TotalRecords;
                ViewData["Percentage"] = (int)percSuccess + "%";
                ViewData["BATCHNO"] = batchNo;
                if (percSuccess < 100)
                {
                    ViewData["LOCK"] = "TRUE";
                    ViewData["ERROR"] = @"The file contains " + TotalErrors +
                                        " records with errors, hover on the 'False' text for a particular record to view the errors. Please correct the red flagged records and try agian!!. ";
                }
                else
                {
                    ViewData["ERROR"] = "";
                }
            }
            catch (Exception exception)
            {
                string msg =
                    $"An error has occurred, Please refer to help document for directions on how to upload Employee Mass Registration forms. {exception.Message}";
                //Serilog.Log.Error($"Mass Registration => {msg}");
                ViewBag.ErrorMessage = msg;
                return View("Errors");
            }

            return View("MassRegistrationValidations", employees);
        }

        [HttpPost]
        public IActionResult ValidateIdNumber(string myIdNumber)
        {
            IdNumber id = new();

            if (id.IsValidIdNumber(myIdNumber))
                return Json(new { success = true, responseText = "Id number is in the correct format." });
            return Json(new { success = false, responseText = "Id number is not in the correct format." });
        }

        public IActionResult MassRegistrationValidations()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> MassTerminationValidationsAsync(IFormFile massTerminationFile,
            string hasHeaderT)
        {
            bool IsHeader;
            if (!string.IsNullOrEmpty(hasHeaderT))
            {
                if (hasHeaderT.Equals("on")) IsHeader = true;
                else IsHeader = false;
            }
            else
            {
                IsHeader = false;
            }

            byte[] byteFile;
            List<MassTerminationEmployeeDto> employees = new();
            IdNumber idValidation = new();
            DateTime commencementDate = DateTime.Now;
            string SSRNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber.ToUpper();
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.UserName;

            _logService.LoadUser(currentUser, _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);

            CurrentEmployer currentEmployer =
                await _findEmployerServices.GetCurrentEmployerDetails(_userManager.GetUserAsync(HttpContext.User).Result
                    .SSRNumber.ToUpper());
            if (currentEmployer is not null) commencementDate = currentEmployer.CommencementDate;

            try
            {
                string sourcedoc = DateTime.Now.ToString("ddMMyyyyHHmmss") + "-" + massTerminationFile.FileName;
                string batchNo = SSRNumber + "-" + DateTime.Now.ToString("ddMMyyyyHHmmss");
                string Extension = Path.GetExtension(massTerminationFile.FileName);
                using (MemoryStream memoryStream = new())
                {
                    await massTerminationFile.CopyToAsync(memoryStream);
                    byteFile = memoryStream.ToArray();
                }

                ;

                AttachmentDto attachmentDto = new()
                {
                    FileContent = byteFile,
                    FileExtension = Extension,
                    FileNameWithoutExtension = massTerminationFile.FileName.Replace(Extension, "")
                };

                string ThisSSRNumber;
                string ThisNationality;
                string ThisIDnumber;
                bool successDOT;
                DateTime ThisDOT;
                int TotalRecords = 0;
                int TotalSuccess = 0;
                int TotalErrors = 0;
                IsEmployedResponseDto isEmployedResponseDto;
                HttpContext.Session.SetString("MassTerminationFile", JsonConvert.SerializeObject(attachmentDto));

                if (Extension.Equals(".xls") | Extension.Equals(".xlsx"))
                {
                    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                    using (MemoryStream stream = new())
                    {
                        await massTerminationFile.CopyToAsync(stream);
                        stream.Position = 0;
                        using IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream);
                        ExcelDataSetConfiguration conf = new()
                        {
                            ConfigureDataTable = _ => new ExcelDataTableConfiguration()
                        };

                        DataSet dataSet = reader.AsDataSet(conf);
                        DataTable dataTable = dataSet.Tables[0];

                        int columnCount = dataTable.Columns.Count;
                        int rowCount = dataTable.Rows.Count;

                        if (columnCount < 5)
                        {
                            ViewBag.ErrorMessage =
                                "The Employee termination file supplied is not in the correct format, Please refer to help document for directions on how to upload Employee Mass Termination files";
                            //Serilog.Log.Error($"Mass Employee Termination => {ViewBag.ErrorMessage}");
                            return View("Errors");
                        }

                        if (rowCount >= 1000)
                        {
                            ViewBag.ErrorMessage =
                                "The Employee termination file supplied should not contain more than 1000 records.";
                            //Serilog.Log.Error($"Mass Employee Termination => {ViewBag.ErrorMessage}");
                            return View("Errors");
                        }


                        while (reader.Read()) //Each ROW
                        {
                            if (IsHeader == false)
                            {
                                string isOk = "True";
                                string errors = null;
                                MassTerminationEmployeeDto person = new();

                                ThisSSRNumber = Convert.ToString(reader.GetValue(2)).Trim().ToUpper();
                                if (ThisSSRNumber.Equals(SSRNumber))
                                {
                                    person.SSRNumber = ThisSSRNumber;
                                }
                                else
                                {
                                    person.SSRNumber = ThisSSRNumber;
                                    errors +=
                                        "*Invalid SSR, The SSR of employees you are uploading and your SSR must match. ";
                                    isOk = "False";
                                }

                                ThisNationality = Convert.ToString(reader.GetValue(0)).Trim().ToUpper();
                                if (ThisNationality.Length < 2)
                                {
                                    errors +=
                                        "*Invalid Nationality format. ";
                                    isOk = "False";
                                    person.Nationality = Convert.ToString(reader.GetValue(0)).Trim().ToUpper();
                                }
                                else
                                {
                                    person.Nationality = Convert.ToString(reader.GetValue(0)).Trim().ToUpper();
                                }

                                ThisIDnumber = Convert.ToString(reader.GetValue(1));
                                if (ThisIDnumber.Length > 5)
                                {
                                    if (person.Nationality.Equals("ZW"))
                                    {
                                        if (idValidation.IsValidIdNumber(ThisIDnumber.Replace(" ", "")))
                                        {
                                            person.NationalIdNumber =
                                                idValidation.FormatId(Convert.ToString(reader.GetValue(1))
                                                    .Replace(" ", ""));
                                        }
                                        else
                                        {
                                            person.NationalIdNumber = Convert.ToString(reader.GetValue(1));
                                            errors += "*National Identity number is not in the correct format.";
                                            isOk = "False";
                                        }
                                    }
                                    else
                                    {
                                        person.NationalIdNumber = ThisIDnumber;
                                    }
                                }
                                else
                                {
                                    person.NationalIdNumber = Convert.ToString(reader.GetValue(1));
                                    errors += "*National Identity number is not in the correct format.";
                                    isOk = "False";
                                }

                                if (Convert.ToString(reader.GetValue(3)).Trim().ToUpper().Length > 0)
                                {
                                    Regex validSSN = new(@"^([0-9]{7})([A-Z-a-z]{1})$");
                                    if (validSSN.IsMatch(Convert.ToString(reader.GetValue(3)).Trim().ToUpper()))
                                    {
                                        person.SSNNumber = Convert.ToString(reader.GetValue(3)).Trim().ToUpper();
                                    }
                                    else
                                    {
                                        person.SSNNumber = Convert.ToString(reader.GetValue(3)).Trim().ToUpper();
                                        errors += "*Social Security Number is not in the correct format.";
                                        isOk = "False";
                                    }
                                }
                                else
                                {
                                    person.SSNNumber = Convert.ToString(reader.GetValue(3)).Trim().ToUpper();
                                    errors += "*SSNNumber is required.";
                                    isOk = "False";
                                }

                                isEmployedResponseDto =
                                    await _findEmploymentsService.IsEmployedAsync(person.SSNNumber, person.SSRNumber);
                                if (isEmployedResponseDto.IsEmployed == false)
                                {
                                    errors += "*Person  is not employed by  the specified employer.";
                                    isOk = "False";
                                }

                                successDOT =
                                    DateTime.TryParse(
                                        Convert.ToString(reader.GetValue(4)).Replace(".", "/").Replace("-", "/"),
                                        out ThisDOT);
                                if (successDOT)
                                {
                                    person.TerminationDate = ThisDOT.ToString("dd/MM/yyyy");
                                    int terminationOnStart = (ThisDOT - commencementDate).Days;
                                    if (terminationOnStart < 0)
                                    {
                                        errors +=
                                            "*Employee termination  Date cannot be less than company Registration date.";
                                        isOk = "False";
                                    }

                                    if (ThisDOT > DateTime.Today && ThisDOT != Convert.ToDateTime("31/12/9999"))
                                    {
                                        errors += "*Employee termination Date cannot be in future.";
                                        isOk = "False";
                                    }

                                    if (ThisDOT < currentEmployer.CommencementDate)
                                    {
                                        errors += "*Termination Date is less than Commencement Date.";
                                        isOk = "False";
                                    }

                                    if (isEmployedResponseDto.IsEmployed)
                                        if (ThisDOT < isEmployedResponseDto.EmploymentRange.FromDate)
                                        {
                                            errors +=
                                                "*Employee termination  Date cannot be less than employment Start date.";
                                            isOk = "False";
                                        }
                                }
                                else
                                {
                                    person.TerminationDate = Convert.ToString(reader.GetValue(4));
                                    errors += "*Failed conversion of Termination Date to Date format.";
                                    isOk = "False";
                                }

                                person.IsOK = isOk;
                                if (isOk.Equals("True"))
                                {
                                    person.ErrMsg = "";
                                    TotalSuccess += 1;
                                }
                                else
                                {
                                    person.ErrMsg = errors;
                                    TotalErrors += 1;
                                }

                                person.BatchNo = batchNo;
                                employees.Add(person);
                                TotalRecords += 1;
                            }

                            IsHeader = false;
                        }
                    }
                }
                else if (Extension.Equals(".csv"))
                {
                    using StreamReader streamReader = new(massTerminationFile.OpenReadStream());
                    //var lines = streamReader.Split(new char[] { '\n' });           // big array
                    //var count = lines.Count;
                    if (streamReader.ReadLine().Split(new[] { ',' }).Count() < 5)
                    {
                        ViewBag.ErrorMessage =
                            "The Mass Termination file supplied is not in the correct format, Please refer to help document for directions on how to upload P4 forms";
                        //Serilog.Log.Error($"Mass Employee Termination => {ViewBag.ErrorMessage}");
                        return View("Errors");
                    }

                    while (!streamReader.EndOfStream)
                    {
                        if (IsHeader == false)
                        {
                            string line = streamReader.ReadLine();
                            string[] data = line.Split(new[] { ',' });
                            int columnCount = line.Split(new[] { ',' }).Count();
                            //if (columnCount < 5)
                            //{

                            //}
                            string isOk = "True";
                            string errors = "";
                            MassTerminationEmployeeDto person = new();

                            ThisSSRNumber = Convert.ToString(data[2]).Trim().ToUpper();
                            if (ThisSSRNumber.Equals(SSRNumber))
                            {
                                person.SSRNumber = ThisSSRNumber;
                            }
                            else
                            {
                                person.SSRNumber = ThisSSRNumber;
                                errors +=
                                    "*Invalid SSR, The SSR of employees you are uploading and your SSR must match. ";
                                isOk = "False";
                            }

                            ThisNationality = Convert.ToString(data[0]).Trim().ToUpper();
                            if (ThisNationality.Length < 2)
                            {
                                errors +=
                                    "*Invalid Nationality format. ";
                                isOk = "False";
                                person.Nationality = Convert.ToString(data[0]).Trim().ToUpper();
                            }
                            else
                            {
                                person.Nationality = Convert.ToString(data[0]).Trim().ToUpper();
                            }

                            ThisIDnumber = Convert.ToString(data[1]);
                            if (ThisIDnumber.Length > 5)
                            {
                                if (person.Nationality.Equals("ZW"))
                                {
                                    if (idValidation.IsValidIdNumber(ThisIDnumber.Replace(" ", "")))
                                    {
                                        person.NationalIdNumber =
                                            idValidation.FormatId(Convert.ToString(data[1]).Replace(" ", ""));
                                    }
                                    else
                                    {
                                        person.NationalIdNumber = Convert.ToString(data[1]);
                                        errors += "*National Identity number is not in the correct format.";
                                        isOk = "False";
                                    }
                                }
                                else
                                {
                                    person.NationalIdNumber = ThisIDnumber;
                                }
                            }
                            else
                            {
                                person.NationalIdNumber = Convert.ToString(data[1]);
                                errors += "*National Identity number is not in the correct format.";
                                isOk = "False";
                            }

                            if (Convert.ToString(data[3]).Trim().ToUpper().Length > 0)
                            {
                                Regex validSSN = new(@"^([0-9]{7})([A-Z-a-z]{1})$");
                                if (validSSN.IsMatch(Convert.ToString(data[3]).Trim().ToUpper()))
                                {
                                    person.SSNNumber = Convert.ToString(data[3]).Trim().ToUpper();
                                }
                                else
                                {
                                    person.SSNNumber = Convert.ToString(data[3]).Trim().ToUpper();
                                    errors += "*Social Security Number is not in the correct format.";
                                    isOk = "False";
                                }
                            }
                            else
                            {
                                person.SSNNumber = Convert.ToString(data[3]).Trim().ToUpper();
                                errors += "*SSNNumber is required.";
                                isOk = "False";
                            }

                            isEmployedResponseDto =
                                await _findEmploymentsService.IsEmployedAsync(person.SSNNumber, person.SSRNumber);
                            if (isEmployedResponseDto.IsEmployed == false)
                            {
                                errors += "*Person  is not employed by  the specified employer.";
                                isOk = "False";
                            }

                            successDOT =
                                DateTime.TryParse(Convert.ToString(data[4]).Replace(".", "/").Replace("-", "/"),
                                    out ThisDOT);
                            if (successDOT)
                            {
                                person.TerminationDate = ThisDOT.ToString("dd/MM/yyyy");
                                int terminationOnStart = (ThisDOT - commencementDate).Days;
                                if (terminationOnStart < 0)
                                {
                                    errors +=
                                        "*Employee termination  Date cannot be less than company Registration date.";
                                    isOk = "False";
                                }

                                if (ThisDOT > DateTime.Today && ThisDOT != Convert.ToDateTime("31/12/9999"))
                                {
                                    errors += "*Employee termination Date cannot be in future.";
                                    isOk = "False";
                                }

                                if (ThisDOT < currentEmployer.CommencementDate)
                                {
                                    errors += "*Termination Date is less than Commencement Date.";
                                    isOk = "False";
                                }

                                if (isEmployedResponseDto.IsEmployed)
                                    if (ThisDOT < isEmployedResponseDto.EmploymentRange.FromDate)
                                    {
                                        errors +=
                                            "*Employee termination  Date cannot be less than employment Start date.";
                                        isOk = "False";
                                    }
                            }
                            else
                            {
                                person.TerminationDate = Convert.ToString(data[3]);
                                errors += "*Failed conversion of Termination Date to Date format.";
                                isOk = "False";
                            }

                            person.IsOK = isOk;
                            if (isOk.Equals("True"))
                            {
                                person.ErrMsg = "";
                                TotalSuccess += 1;
                            }
                            else
                            {
                                person.ErrMsg = errors;
                                TotalErrors += 1;
                            }

                            person.BatchNo = batchNo;
                            employees.Add(person);
                            TotalRecords += 1;
                        }

                        IsHeader = false;

                        if (TotalRecords >= 1000)
                        {
                            ViewBag.ErrorMessage =
                                "The Employee termination file supplied should not contain more than 1000 records.";
                            //Serilog.Log.Error($"Mass Employee Termination => {ViewBag.ErrorMessage}");
                            return View("Errors");
                        }
                    }
                }
                else
                {
                    ViewBag.ErrorMessage =
                        "Invalid file format, Recommend formats are .csv/.xls/.xlsx. Please refer to help document for directions on how to upload Employee Mass Termination forms";
                    return View("Errors");
                }

                ViewData["LOCK"] = "FALSE";
                decimal percSuccess = (decimal)TotalSuccess / TotalRecords * 100;
                ViewData["TOTALSUCCESS"] = TotalSuccess;
                ViewData["TOTALERRORS"] = TotalErrors;
                ViewData["TOTALREC"] = TotalRecords;
                ViewData["Percentage"] = (int)percSuccess + "%";
                ViewData["BATCHNO"] = batchNo;
                if (percSuccess < 100)
                {
                    ViewData["LOCK"] = "TRUE";
                    ViewData["ERROR"] = @"The file contains " + TotalErrors +
                                        " records with errors, hover on the 'False' text for a particular record to view the errors. Please correct the red flagged records and try agian!!. ";
                }
                else
                {
                    ViewData["ERROR"] = "";
                }
            }
            catch (Exception exception)
            {
                string msg =
                    $"An error has occurred, Please refer to help document for directions on how to upload Employee Mass Termination forms. {exception.Message}";
                //Serilog.Log.Error($"Mass Termination => {msg}");
                ViewBag.ErrorMessage = msg;
                return View("Errors");
            }

            return View("MassTerminationValidations", employees);
        }

        public IActionResult MassTerminationValidations()
        {
            return View();
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterEmployeesAsync(
            [FromBody] List<MassRegistrationEmployeeDto> EmployeeMassRegistration)
        {
            int totalRecords = EmployeeMassRegistration.Count;
            int totalSuccess = 0;
            int totalFailure = 0;
            string batchNum = "";
            string UserName = _userManager.GetUserAsync(HttpContext.User).Result.UserName;
            string SSRNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber.ToUpper();

            _logService.LoadUser(UserName, _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);

            CurrentEmployer employerDetails = _findEmployerServices.GetCurrentEmployerDetails2(SSRNumber.ToUpper());
            List<MassRegistrationEmployeeDto> uploadResult = new();
            foreach (MassRegistrationEmployeeDto personRecord in EmployeeMassRegistration)
            {
                StatusResponse statusResponse =
                    await _saveEmployeeService.MassInsertEmployeeAsync(personRecord,
                        employerDetails.BusinessPartnerNumber, UserName);
                if (statusResponse.IsSuccessful)
                {
                    personRecord.IsOK = "true";
                    totalSuccess += 1;
                }
                else
                {
                    totalFailure += 1;
                    personRecord.IsOK = "False";
                    personRecord.ErrMsg = statusResponse.Message;
                }

                batchNum = personRecord.BatchNo;
                uploadResult.Add(personRecord);
            }

            decimal percSuccess = (decimal)totalSuccess / totalRecords * 100;

            ViewData["Percentage"] = (int)percSuccess + "%";
            ViewData["TOTALUPSUCCESS"] = totalSuccess;
            ViewData["TOTALUPERRORS"] = totalFailure;
            ViewData["TOTALUPREC"] = totalRecords;
            ViewData["UPBATCHNO"] = batchNum;
            ViewData["sPercentage"] = (int)percSuccess + "%";

            if (totalFailure > 0)
                ViewData["ERRMSG"] = "Failed to upload : " + totalFailure +
                                     " record(s). Please correct the error(s) in a new file and try again";
            //Serilog.Log.Information($"Save Contributions => {ViewData["ERRMSG"]}");
            else
                ViewData["ERRMSG"] = "";
            //Serilog.Log.Information($"Save Contributions => Successfully saved {totalSuccess} records.");

            return PartialView("_MassRegistrationResultsPartial", uploadResult);
        }


        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> TerminateEmploymentsAsync(
            [FromBody] List<MassTerminationEmployeeDto> EmployeeMassTermination)
        {
            int totalRecords = EmployeeMassTermination.Count;
            int totalSuccess = 0;
            int totalFailure = 0;
            string batchNum = "0";
            string username = _userManager.GetUserAsync(HttpContext.User).Result.UserName;
            string SSRNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber.ToUpper();
            _logService.LoadUser(username, SSRNumber);
            CurrentEmployer employerDetails = _findEmployerServices.GetCurrentEmployerDetails2(SSRNumber.ToUpper());
            List<MassTerminationEmployeeDto> uploadResult = new();
            foreach (MassTerminationEmployeeDto personRecord in EmployeeMassTermination)
            {
                StatusResponse statusResponse =
                    await _saveEmployeeService.MassTerminateEmploymentAsync(personRecord, username);

                if (statusResponse.IsSuccessful)
                {
                    PersonIDAddress personIdAddress =
                        await _findEmployeeService.GetEmployeePhoneNumberAsync("NID", personRecord.NationalIdNumber);
                    if (NullToString(personIdAddress.MobilePhone).Length > 0)
                    {
                        string message =
                            $"{string.Concat(personIdAddress.FirstName, " ", personIdAddress.Surname).ToUpper()} NSSA No. {personIdAddress.SSNNumber.ToUpper()}'s  employment with employer {SSRNumber} has been terminated from {Convert.ToDateTime(personRecord.TerminationDate)}."
                            + "Visit selfservice@nssa.org.zw to view more details.";
                        SendSmsRequestDto sendSmsRequestDto = new()
                        {
                            BusinessPartnerNumber = 0,
                            DestinationMobileNumber = personIdAddress.MobilePhone,
                            MessageProcess = "Employee Termination",
                            MessageSource = "Portal",
                            BatchNumber = personIdAddress.MobilePhone + DateTime.Now.ToString("ddMMyyyyHHmmss"),
                            SmsMessage = message,
                            Username = username
                        };
                        await _sendSmsService.SendSms(sendSmsRequestDto);
                    }

                    personRecord.IsOK = "True";
                    totalSuccess += 1;
                }
                else
                {
                    totalFailure += 1;
                    personRecord.IsOK = "False";
                    personRecord.ErrMsg = statusResponse.Message;
                }

                batchNum = personRecord.BatchNo;
                uploadResult.Add(personRecord);
            }

            _ = await _saveEmployeeService.InsertMassTerminationBatch(batchNum);
            decimal percSuccess = (decimal)totalSuccess / totalRecords * 100;

            ViewData["Percentage"] = (int)percSuccess + "%";
            ViewData["TOTALUPSUCCESS"] = totalSuccess;
            ViewData["TOTALUPERRORS"] = totalFailure;
            ViewData["TOTALUPREC"] = totalRecords;
            ViewData["UPBATCHNO"] = batchNum;
            ViewData["sPercentage"] = (int)percSuccess + "%";

            if (totalFailure > 0)
                ViewData["ERRMSG"] = "Failed to upload : " + totalFailure +
                                     " record(s). Please correct the error(s) in a new file and try again";
            //Serilog.Log.Information($"Mass Termination => {ViewData["ERRMSG"]}");
            else
                ViewData["ERRMSG"] = "";
            ///Serilog.Log.Information($"Mass Termination => Successfully saved {totalSuccess} records.");
            return PartialView("_MassTerminationResultsPartial", uploadResult);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateEmploymentAsync(string EmpId)
        {
            ViewBag.NatureOfEmploymentSelectList = new SelectList(await _findSelectListService.GetEmploymentNatures(),
                "NatureOfEmploymentCode", "NatureOfEmploymentDescription");
            ViewBag.StatusOfEmploymentSelectList = new SelectList(await _findSelectListService.GetEmploymentStatuses(),
                "StatusOfEmploymentCode", "StatusOfEmploymentDescription");
            ViewBag.MinistrySelectList = new SelectList(await _findSelectListService.GetMinistries(),
                "GovernmentMinistryCode", "GovernmentMinistryDescription");
            Employment employment = await _findEmploymentsService.GetEmploymentByIdAsync(EmpId);
            return PartialView("_UpdateEmployment", employment);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmploymentAsync(string StartDate, string EndDate, string StartingSalary,
            string WorksNumber,
            string WorkStation, string Occupation, string NatureofEmployment, string StatusofEmployment,
            string Ministry,
            string PersonBP, string EmployerBP, string EmploymentSq)
        {
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            _logService.LoadUser(currentUser, _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);

            string SSRNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
            long BPN = 0;
            CurrentEmployer currentEmployer =
                await _findEmployerServices.GetCurrentEmployerDetails(_userManager.GetUserAsync(HttpContext.User).Result
                    .SSRNumber.ToUpper());
            if (currentEmployer is not null) BPN = currentEmployer.BusinessPartnerNumber;


            DateTime? endDates;
            if (EndDate == null || EndDate.Length < 1) endDates = new DateTime(9999, 12, 31);
            else endDates = Convert.ToDateTime(EndDate);

            UpdateEmploymentResultDto updateEmploymentResultDto = new();
            updateEmploymentResultDto.EmployeeBPN = PersonBP;

            DateTime startdate = Convert.ToDateTime(StartDate);
            int dateresult = DateTime.Compare(startdate, currentEmployer.CommencementDate);

            if (startdate >= currentEmployer.CommencementDate)
            {
                /*
                 * PersonBP,
                    BPN.ToString(), Convert.ToInt32(EmploymentSq), Convert.ToDateTime(StartDate), endDates
                 */
                bool conflictingEmployments = await _findEmploymentsService.HasOpenEmploymentAsync(
                    new HasOpenEmploymentRequestDto
                    {
                        EndDate = endDates,
                        StartDate = startdate,
                        EmploymentSequence = int.Parse(EmploymentSq),
                        EmployeeBusinessPartnerNumber = long.Parse(PersonBP),
                        EmployerBusinessPartnerNumber = BPN
                    });
                if (conflictingEmployments == false)
                {
                    StatusResponse statusResponse = await _saveEmployeeService.UpdateEmploymentAsync(StartDate,
                        endDates, StartingSalary, WorksNumber,
                        WorkStation, Occupation, NatureofEmployment, StatusofEmployment,
                        Ministry, PersonBP, EmployerBP, EmploymentSq, currentUser);

                    if (statusResponse.IsSuccessful)
                    {
                        PersonIDAddress personIdAddress =
                            await _findEmployeeService.GetEmployeePhoneNumberAsync("BPN", PersonBP);

                        string mobileNumber = personIdAddress.MobilePhone;
                        
                        if (NullToString(mobileNumber).Length > 0)
                        {
                            string message =
                                $"{string.Concat(personIdAddress.FirstName, " ", personIdAddress.Surname).ToUpper()} NSSA No. {personIdAddress.SSNNumber.ToUpper()}'s  employment with employer {SSRNumber} has been terminated from {Convert.ToDateTime(EndDate).ToShortDateString()}."
                                + "Visit selfservice@nssa.org.zw to view more details.";
                            SendSmsRequestDto sendSmsRequestDto = new()
                            {
                                BusinessPartnerNumber = 0,
                                DestinationMobileNumber = mobileNumber,
                                MessageProcess = "Employee Termination",
                                MessageSource = "Portal",
                                BatchNumber = mobileNumber + DateTime.Now.ToString("ddMMyyyyHHmmss"),
                                SmsMessage = message,
                                Username = currentUser
                            };
                            await _sendSmsService.SendSms(sendSmsRequestDto);
                        }
                    }

                    return Ok(statusResponse.Message);
                }

                return Ok("There is a conflict of employments.");
            }

            return Ok(
                $"Record not saved. Employee start date cannot be less than the company commencement date of {currentEmployer.CommencementDate.ToShortDateString()}.");
        }

        public string NullToString(string value)
        {
            return value ?? string.Empty;
        }

        [HttpGet]
        public async Task<IActionResult> AddEmploymentAsync(string bpNumber)
        {
            ViewBag.NatureOfEmploymentSelectList = new SelectList(await _findSelectListService.GetEmploymentNatures(),
                "NatureOfEmploymentCode", "NatureOfEmploymentDescription");
            ViewBag.StatusOfEmploymentSelectList = new SelectList(await _findSelectListService.GetEmploymentStatuses(),
                "StatusOfEmploymentCode", "StatusOfEmploymentDescription");
            ViewBag.MinistrySelectList = new SelectList(await _findSelectListService.GetMinistries(),
                "GovernmentMinistryCode", "GovernmentMinistryDescription");
            ViewBag.CurrencySelectList = new SelectList(await _findSelectListService.GetActiveAndInactiveCurrencies(),
                "CurrencyName", "CurrencyName");
            ViewBag.businessPartnerNumber = bpNumber;
            return PartialView("_AddEmployment");
        }

        /*
         * string empStartDate,
            string empEndDate, string empCurrency, string empStartSalary, string empWorksNumber, string empWorkStation,
            string empOccupation, string empNatureOfEmp, string empStatusEmp,
            string empMinistry, string personBP
         */

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEmploymentsAsync(AddEmploymentRequestDto addEmploymentRequestDto)
        {
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result?.Email;
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;

            _logService.LoadUser(currentUser, ssrNumber);

            long employerBusinessPartnerNumber;

            CurrentEmployer currentEmployer = await _findEmployerServices.GetCurrentEmployerDetails(ssrNumber);

            if (currentEmployer is not null)
            {
                addEmploymentRequestDto.CurrentUser = currentUser;
                addEmploymentRequestDto.TradeName = currentEmployer.TradeName;
                employerBusinessPartnerNumber = currentEmployer.BusinessPartnerNumber;
                addEmploymentRequestDto.EmployerBusinessPartnerNumber = employerBusinessPartnerNumber;
            }
            else
            {
                throw new NullReferenceException($"Employer with the given SSR number {ssrNumber} does not exist.");
            }

            DateTime? endDate = addEmploymentRequestDto.EndDate ?? new DateTime(9999, 12, 31);
            addEmploymentRequestDto.EndDate = endDate;

            bool hasConflictingEmployments =  await _findEmploymentsService.HasOpenEmploymentAsync(
                    new HasOpenEmploymentRequestDto
                    {
                        EndDate = endDate,
                        EmploymentSequence = 0,
                        StartDate = addEmploymentRequestDto.StartDate,
                        EmployerBusinessPartnerNumber = employerBusinessPartnerNumber,
                        EmployeeBusinessPartnerNumber = addEmploymentRequestDto.EmployeeBusinessPartnerNumber
                    });

            if (addEmploymentRequestDto.StartDate > currentEmployer.CommencementDate)
            {
                /*
                 * empStartDate,
                        endDates, empCurrency, empStartSalary, empWorksNumber,
                        empWorkStation, empOccupation, empNatureOfEmp, empStatusEmp, empMinistry, personBP, employerBusinessPartnerNumber,
                        currentUser, currentEmployer.TradeName
                 */
                if (hasConflictingEmployments == false)
                {
                    StatusResponse statusResponse =
                        await _saveEmployeeService.AddEmploymentAsync(addEmploymentRequestDto);
                    ViewBag.Result = statusResponse.Message;
                    return View("CurrentEmployees");
                }

                ViewBag.Result = "There is a conflict in employment start dates.";
                return View("CurrentEmployees");
            }

            ViewBag.Result = "Record not saved. Employee start date cannot be less than the company commencement " +
                             $"date of {currentEmployer.CommencementDate.ToShortDateString()}";
            
            return View("CurrentEmployees");
        }

        [NonAction]
        private static byte[] BitmapToBytesCode(Bitmap image)
        {
            using (MemoryStream stream = new())
            {
                image.Save(stream, ImageFormat.Png);
                return stream.ToArray();
            }
        }

        [HttpGet]
        public IActionResult EmploymentStatement(string BPNumber)
        {
            List<PersonEmployment> emplmnt = new();
            List<PersonEmployment> filteredEmployments = new();
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
            _logService.LoadUser(currentUser, ssrNumber);

            PersonIDNumber personIdNumbers = _appDbContext.personIDNumbers.FromSqlRaw
                    ("EXEC [REG].[uspGetPersonsAndIDs] @BusinessPartnerNumber = {0}", BPNumber)
                .ToList().FirstOrDefault();

            PersonAddress personAddrs = _appDbContext.personAddresses.FromSqlRaw
                    ("EXEC [REG].[uspGetAddress] @BusinessPartnerNumber = {0}", BPNumber)
                .ToList().FirstOrDefault();

            emplmnt = _appDbContext.personEmployments.FromSqlRaw
                    ("EXEC [REG].[uspGetEmployment] @BusinessPartnerNumber = {0}", BPNumber)
                .ToList();
            filteredEmployments = emplmnt.Where(p => p.SSRNumber == ssrNumber).ToList();


            if (personIdNumbers != null)
            {
                string fullname = personIdNumbers.Surname + " " + personIdNumbers.FirstName;
                string dob = personIdNumbers.BirthDate.ToString("dd/MM/yyyy");
                string ssn = personIdNumbers.SSNNumber;
                string idno = personIdNumbers.IDNumber;
                long bpn = personIdNumbers.BPNumber;
                string Addr1 = personAddrs.Address1;
                string Addr2 = personAddrs.Address2;
                string Addr3 = personAddrs.Address3;
                string Addr4 = personAddrs.Address4;
                string country = personAddrs.Country;
                string town = personAddrs.Town;
                string Addr = string.Concat(Addr1, ", ", Addr2, ", ", Addr3, ", ", Addr4, ", ", town, ", ", country);
                string generated = DateTime.Now.ToString("dddd, dd MMMM yyyy");

                string callbackUrl = "http://10.10.15.150" +
                                     Url.Action("Employees", "VerifyEmploymentHistory", new { BPNumber });

                QRCodeGenerator _qrCode = new();
                QRCodeData _qrCodeData = _qrCode.CreateQrCode(callbackUrl, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new(_qrCodeData);
                Bitmap qrCodeImage = qrCode.GetGraphic(20);

                string imgurl = string.Format("data:image/png;base64,{0}",
                    Convert.ToBase64String(BitmapToBytesCode(qrCodeImage)));

                GlobalSettings globalSettings = new()
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 20, Bottom = 20 },
                    DocumentTitle = "Employment History Statement PDF"
                };

                ObjectSettings objectSettings = new()
                {
                    PagesCount = true,
                    HtmlContent = GetHTMLString(fullname, dob, ssn, idno, bpn, Addr, filteredEmployments, imgurl,
                        generated),
                    WebSettings =
                    {
                        DefaultEncoding = "utf-8",
                        UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "ReportCSS",
                            "EmployerBillEstimate.css")
                    },
                    HeaderSettings =
                        { FontName = "Courier New", FontSize = 9, Right = "Page [page] of [toPage]", Line = false },
                    FooterSettings =
                        { FontName = "BroadWay", FontSize = 12, Line = false, Left = "A Life Long Promise." }
                };

                HtmlToPdfDocument pdf = new()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                //Serilog.Log.Information($"Employment statement => Generated Employment statemenr with details : {callbackUrl}.");
                byte[] file = _converter.Convert(pdf);
                return File(file, "application/pdf");
            }

            //Serilog.Log.Error($"Employment statement => Failed to generate employment certificate.");
            return View("EmploymentHist");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateEmployeeAsync(string id)
        {
            PersonIDAddress prsn = new();
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            _logService.LoadUser(currentUser, _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);
            PersonIDAddress ps = await _findEmployeeService.GetPersonIDAddressAsync(id);
            //Serilog.Log.Information($"Update Employee => Viewed details for employee with SSN : {id}.");
            if (ps != null)
            {
                prsn.SSNNumber = ps.SSNNumber;
                prsn.BusinessPartnerNumber = ps.BusinessPartnerNumber;
                prsn.FirstName = ps.FirstName;
                prsn.IDNumber = ps.IDNumber;
                prsn.Surname = ps.Surname;
                prsn.OtherName = ps.OtherName;
                prsn.BirthDate = ps.BirthDate;
                prsn.DriversLicenceNumber = ps.DriversLicenceNumber;
                prsn.PassportNumber = ps.PassportNumber;
                prsn.BirthCertificateNumber = ps.BirthCertificateNumber;
                prsn.Address1 = ps.Address1;
                prsn.Address2 = ps.Address2;
                prsn.Address3 = ps.Address3;
                prsn.Address4 = ps.Address4;
                prsn.PostalAddress1 = ps.PostalAddress1;
                prsn.PostalAddress2 = ps.PostalAddress2;
                prsn.PostalAddress3 = ps.PostalAddress3;
                prsn.PostalAddress4 = ps.PostalAddress4;
                prsn.MobilePhone = ps.MobilePhone;
                prsn.EmailAddress = ps.EmailAddress;
                prsn.TelephoneNumber = ps.TelephoneNumber;
                await LoadUpdateLookupListsAsync(ps);
            }
            else
            {
                return View("CurrentEmployees");
            }

            return View(prsn);
        }

        private async Task LoadUpdateLookupListsAsync(PersonIDAddress ps)
        {
            ViewBag.NationalitySelectList = new SelectList(await _findSelectListService.GetNationalities(),
                "NationalityCode", "NationalityDescription", ps.NationalityCode);
            ViewBag.TypeOfPersonSelectList = new SelectList(await _findSelectListService.GetPersonTypes(),
                "PersonTypeCode", "PersonTypeDescription", ps.TypeOfPerson);
            ViewBag.TitleSelectList = new SelectList(await _findSelectListService.GetTitles(), "TitleCode",
                "TitleDescription", ps.Title);
            ViewBag.SexSelectList =
                new SelectList(await _findSelectListService.GetGender(), "Code", "CodeDescription", ps.Sex);
            ViewBag.MaritalStatusSelectList = new SelectList(await _findSelectListService.GetMaritalStatuses(), "Code",
                "CodeDescription", ps.MaritalStatusCode);
            ViewBag.CitizenshipSelectList = new SelectList(await _findSelectListService.GetCitizenship(),
                "CitizenshipCode", "CitizenshipDescription", ps.CitizenshipCode);
            ViewBag.CountrySelectList = new SelectList(await _findSelectListService.GetCountries(), "Code",
                "Description", ps.CountryCode);
            ViewBag.TownSelectList = new SelectList(await _findSelectListService.GetCities(), "CityCode", "CityName",
                ps.TownCode);
            ViewBag.RegionSelectList = new SelectList(await _findSelectListService.GetRegions(), "code",
                "codeDescription", ps.RegionCode);
            ViewBag.pstCountrySelectList = new SelectList(await _findSelectListService.GetCountries(), "Code",
                "Description", ps.PostalCountryCode);
            ViewBag.pstTownSelectList = new SelectList(await _findSelectListService.GetCities(), "CityCode", "CityName",
                ps.PostalTownCode);
            ViewBag.pstRegionSelectList = new SelectList(await _findSelectListService.GetRegions(), "code",
                "codeDescription", ps.PostalRegionCode);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployeeAsync(PersonIDAddress model)
        {
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
            long EmployerBusinessNumber = 0;
            CurrentEmployer employerDetails = _findEmployerServices.GetCurrentEmployerDetails2(ssrNumber.ToUpper());
            if (employerDetails != null) EmployerBusinessNumber = employerDetails.BusinessPartnerNumber;
            else ModelState.AddModelError("", "Could not find employer details, ensure you have an active session.");
            _logService.LoadUser(currentUser, _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);
            if (ModelState.IsValid)
            {
                StatusResponse statusResponse =
                    await _saveEmployeeService.UpdateEmployeeAsync(model, currentUser, EmployerBusinessNumber);
                if (statusResponse.IsSuccessful)
                {
                    await LoadUpdateLookupListsAsync(model);
                    ViewBag.Result = "Record successfully updated!";
                    //Serilog.Log.Information($"Edit Employee => Record successfully updated with SSN : {model.SSNNumber}.");
                    return View(model);
                }

                ModelState.AddModelError("", statusResponse.Message);
                //Serilog.Log.Information($"Edit Employee => SSN : {model.SSNNumber}, Error - {statusResponse.Message}.");
                await LoadUpdateLookupListsAsync(model);
            }

            string messages = string.Join(", ", ModelState.Values
                .SelectMany(x => x.Errors)
                .Select(x => x.ErrorMessage));
            //Serilog.Log.Error($"Update Employee => {messages}.");
            await LoadUpdateLookupListsAsync(model);
            return View(model);
        }

        public static string GetHTMLString(string fullname, string dob, string ssn, string idno, long bpn, string Addr,
            List<PersonEmployment> emps, string img, string generated)
        {
            StringBuilder sb = new();

            sb.AppendFormat(@"<!DOCTYPE html>
                        <html xmlns='http://www.w3.org/1999/xhtml'>
                        <head>
                            <title> Employment History </title>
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
                            <span class='hcenter'><strong>Employment History</strong></span><br />
                            <span class='hcenter'><strong>Statement</strong></span><br />
                            </header>");

            sb.AppendFormat(@"<span class='span-normaltext'><strong>Member Name </strong><br>{0}</span><br>
                           {1}
                                </table><br><br>
                                <table align='center' border='0'  width='1100' style='border - collapse: collapse;'>
                                  <tr >
                                    <td><span class='span-normaltext'><strong>Member Details</strong></span>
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
                                  <tr bgcolor='#060' >
                                    <td></td>
    
                                  </tr>
  
                                </table>
                                <table align='center' border='0'  width='1100' style='border-collapse: collapse;'>
                                  <tr >
                                    <td><span class='span-normaltext'><strong>Date of Birth :</strong></span></td>
                                    <td><span class='span-normaltext'>{2} </span></td>
                                    <td><span class='span-normaltext'><strong>Member NSSA Number:</strong></span></td>
                                    <td align='right'><span class='span-normaltext'>{3}</span></td>
                                  </tr><br><br>
                                  <tr>
                                    <td><span class='span-normaltext'><strong>Member BP No :</strong></span></td>
                                    <td><span class='span-normaltext'>{4}</td>
                                    <td><span class='span-normaltext'><strong>ID Number:</strong></span></td>
                                    <td align='right'><span class='span-normaltext'>{5}</span></td>
                                  </tr>
 
                                </table>
                                </p>
                                <br />
                                <table align='center' border='0'  width='1100' style='border - collapse: collapse;'>
                                  <tr >
                                    <td><span class='span-normaltext'><strong>Employment History Summary
                                    <td></td>
                                    <td></td>
                                 <td align='right'><span class='span-normaltext'></span></td>
                                  </tr>
                                  <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                 <td></td>
                                  </tr>
 
                                </table>
                                <table align='center' border='0'  width='1100' style='border-collapse: collapse;'>
                                  <tr bgcolor='#060'>
                                    <td></td>
                                  </tr>
  
                                </table>", fullname, Addr, dob, ssn, bpn, idno);

            sb.Append(@"
                     <table align='center' border='0.5'  width='1100'  cellpadding='5px' cellspacing='0' style='border-collapse: collapse;'>
                       <tr bgcolor='#e5fbe5'>
                           <td>
                               <span class='span-normaltext'><strong>Trade Name</strong></span>
                           </td>
                           <td>
                              <span class='span-normaltext'><strong>SSR Number</strong></span>
                           </td>
                           <td>
                              <span class='span-normaltext'><strong>Start Date</strong></span>
                           </td>
                           <td>
                             <span class='span-normaltext'><strong>End Date</strong></span>
                           </td>
                              <td align='right'>
                             <span class='span-normaltext'><strong>Employment Status</strong></span>
                           </td>
                    </tr>"
            );

            foreach (PersonEmployment item in emps)
                sb.AppendFormat(@"
                        <tr>
                            <td>
                                <span class='span-normaltext'>{0}</span>
                            </td>
                            <td>
                                <span class='span-normaltext'>{1}</span>
                            </td>
                            <td>
                                <span class='span-normaltext'>{2}</span>
                            </td>
                            <td align='right'>
                                <span class='span-normaltext'>{3}</span>
                            </td>
                             <td align='right'>
                                <span class='span-normaltext'>{4}</span>
                            </td>
                        </tr>", item.TradeName, item.SSRNumber, item.StartDate.ToString("dd/MM/yyyy"), item.EndDate,
                    item.EmploymentStatusDescriptiuon);

            sb.AppendFormat(@"</table>                    
                        </body>
                        </html>", img, generated);
            return sb.ToString();
        }

        [HttpGet]
        public async Task<IActionResult> TerminateEmploymentAsync(string EmpId)
        {
            ViewBag.NatureOfEmploymentSelectList = new SelectList(await _findSelectListService.GetEmploymentNatures(),
                "NatureOfEmploymentCode", "NatureOfEmploymentDescription");
            ViewBag.StatusOfEmploymentSelectList = new SelectList(await _findSelectListService.GetEmploymentStatuses(),
                "StatusOfEmploymentCode", "StatusOfEmploymentDescription");
            ViewBag.MinistrySelectList = new SelectList(await _findSelectListService.GetMinistries(),
                "GovernmentMinistryCode", "GovernmentMinistryDescription");
            Employment employment = await _findEmploymentsService.GetEmploymentByIdAsync(EmpId);
            return PartialView("_TerminateEmployment", employment);
        }

        [HttpPost]
        public async Task<IActionResult> TerminateEmploymentAsync(string StartDate, string EndDate, string PersonBP,
            string EmployerBP, string EmploymentSq)
        {
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            _logService.LoadUser(currentUser, _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);

            string SSRNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
            long BPN = 0;
            CurrentEmployer currentEmployer =
                await _findEmployerServices.GetCurrentEmployerDetails(_userManager.GetUserAsync(HttpContext.User).Result
                    .SSRNumber.ToUpper());
            if (currentEmployer is not null) BPN = currentEmployer.BusinessPartnerNumber;


            DateTime? endDates;
            if (EndDate == null || EndDate.Length < 1) endDates = new DateTime(9999, 12, 31);
            else endDates = Convert.ToDateTime(EndDate);

            UpdateEmploymentResultDto updateEmploymentResultDto = new();
            updateEmploymentResultDto.EmployeeBPN = PersonBP;

            DateTime startdate = Convert.ToDateTime(StartDate);
            int dateresult = DateTime.Compare(startdate, currentEmployer.CommencementDate);

            if (startdate >= currentEmployer.CommencementDate)
            {
                /*
                 * PersonBP,
                    BPN.ToString(), Convert.ToInt32(EmploymentSq), Convert.ToDateTime(StartDate), endDate
                 */
                bool conflictingEmployments = await _findEmploymentsService.HasOpenEmploymentAsync(new HasOpenEmploymentRequestDto
                {
                    EndDate = endDates,
                    StartDate = Convert.ToDateTime(StartDate),
                    EmploymentSequence = int.Parse(EmploymentSq),
                    EmployeeBusinessPartnerNumber = long.Parse(PersonBP),
                    EmployerBusinessPartnerNumber = BPN
                });
                
                if (conflictingEmployments == false)
                {
                    StatusResponse statusResponse = await _saveEmployeeService.TerminateEmploymentAsync(StartDate,
                        endDates, PersonBP, EmployerBP, EmploymentSq, currentUser);

                    if (statusResponse.IsSuccessful)
                    {
                        PersonIDAddress personIdAddress =
                            await _findEmployeeService.GetEmployeePhoneNumberAsync("BPN", PersonBP);
                        if (NullToString(personIdAddress.MobilePhone).Length > 0)
                        {
                            string message =
                                $"{string.Concat(personIdAddress.FirstName, " ", personIdAddress.Surname).ToUpper()} NSSA No. {personIdAddress.SSNNumber.ToUpper()}'s  employment with employer {SSRNumber} has been terminated from {Convert.ToDateTime(EndDate).ToShortDateString()}."
                                + "Visit selfservice@nssa.org.zw to view more details.";
                            SendSmsRequestDto sendSmsRequestDto = new()
                            {
                                BusinessPartnerNumber = 0,
                                DestinationMobileNumber = personIdAddress.MobilePhone,
                                MessageProcess = "Employee Termination",
                                MessageSource = "Portal",
                                BatchNumber = personIdAddress.MobilePhone + DateTime.Now.ToString("ddMMyyyyHHmmss"),
                                SmsMessage = message,
                                Username = currentUser
                            };
                            await _sendSmsService.SendSms(sendSmsRequestDto);
                        }
                    }

                    return Ok(statusResponse.Message);
                }

                return Ok("There is a conflict of employments.");
            }

            return Ok(
                $"Record not saved. Employee start date cannot be less than the company commencement date of {currentEmployer.CommencementDate.ToShortDateString()}.");
        }
    }
}