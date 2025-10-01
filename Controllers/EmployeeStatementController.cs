using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Portal.AppClasses;
using Portal.Areas.Identity.Data;
using Portal.ManageEmployments.Models;
using Portal.Models;
using Portal.SelectLists.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [Authorize(Roles = "Administrator,User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class EmployeeStatementController : Controller
    {
        private readonly AppDbContext _appDbContext;
        private IConverter _converter;
        private readonly UserManager<ApplicationUser> _userManager;
        private IHttpContextAccessor _accessor;
        // private readonly IConfiguration _configuration;
        private readonly ApplicationSettings _applicationSettings;
        
        public EmployeeStatementController(
            IConverter converter, 
            AppDbContext appDbContext,
            IConfiguration configuration, 
            IHttpContextAccessor accessor,
            UserManager<ApplicationUser> userManager, 
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _accessor = accessor;
            _converter = converter;
            _userManager = userManager;
            _appDbContext = appDbContext;
            _applicationSettings = applicationSettingsOptions.Value;
        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public IActionResult GetEmployeeP5Contributions(string SSNNumber, string txtStatementYear)
        {
            List<EmployeeStatementResponse> empcontributions = new List<EmployeeStatementResponse>();
            DateTime membershipDate = DateTime.Now;
            PersonIDAddress employee = new PersonIDAddress();
            CodeDescription lk = new CodeDescription(_appDbContext, _accessor);
            string SSR = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;

            bool isToDisplay = true;
            string fullName = string.Empty;
            DateTime birthDate = DateTime.Now;
            string gender = string.Empty;
            string idNumber = string.Empty;

            string Addr1 = string.Empty;
            string Addr2 = string.Empty;
            string Addr3 = string.Empty;
            string Addr4 = string.Empty;
            string City = string.Empty;
            string Country = string.Empty;

            DateTime MembershipDate = DateTime.Now;
            employee = GetEmployeeDetails(SSNNumber);
            if (employee != null)
            {
                fullName = employee.FirstName + " " + employee.Surname;
                idNumber = employee.IDNumber;
                birthDate = employee.BirthDate;
                if (employee.Sex.Equals("M"))
                {
                    gender = "Male";
                }
                else if (employee.Sex.Equals("F"))
                {
                    gender = "Female";
                }
                else gender = "";

                Addr1 = employee.Address1;
                Addr2 = employee.Address2;
                Addr3 = employee.Address3;
                Addr4 = employee.Address4;
                City = lk.GetLoopDescription("City", employee.TownCode.ToString());
                Country = lk.GetLoopDescription("Country", employee.CountryCode.ToString());
            }
            else
            {
                isToDisplay = false;
            }

            string sql = "EXEC REG.uspGetContributionsByEmployeeSSN  '" + SSNNumber + "' ,' " + txtStatementYear + "'";
            var empcont = _appDbContext.EmployeeStatementResponses.FromSqlRaw<EmployeeStatementResponse>(sql)
                .ToList().FirstOrDefault();
            if (empcont == null)
            {
                isToDisplay = false;
            }
            else {
                MembershipDate = empcont.MembershipDate;
            }
            empcontributions = _appDbContext.EmployeeStatementResponses.FromSqlRaw<EmployeeStatementResponse>(sql)
                  .ToList();

            if (empcontributions == null) isToDisplay = false;

            if (isToDisplay == true)
            {
                var globalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 1, Bottom = 20 },
                    DocumentTitle = "Employee Contribution Statement"
                    //DocumentTitle = "PDF Report",
                    //Out = @"D:\PDFCreator\Employee_Report.pdf"
                };

                var objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = GetHTMLString(empcontributions, fullName, birthDate, gender, idNumber, txtStatementYear, SSNNumber, SSR, MembershipDate, Addr1, Addr2, Addr3, Addr4, City, Country),
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "ReportCSS", "EmployeeStatement.css") },
                    HeaderSettings = { FontName = "Courier New", FontSize = 9, Right = ".", Line = false },
                    FooterSettings = { FontName = "BroadWay", FontSize = 12, Line = false, Left = "A Life Long Promise." }
                };

                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                var file = _converter.Convert(pdf);
                return File(file, "application/pdf");
            }
            else
            {
                return View("EmployeeStatement", empcontributions);
            }

        }

        Employer employer = new Employer();
        List<ActiveEmp> employees = new List<ActiveEmp>();
        EmployeeDetailsDto personDetail = new EmployeeDetailsDto();
        public IActionResult GetEmployeeContributions(string txtStatementYear)
        {
            Entities entities = new Entities(_appDbContext, _accessor);
            string SSR = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
            employer = entities.EmployerDetails(SSR);
            long BPN = 0;
            if (employer != null) BPN = employer.BusinessPartnerNumber;

            employees = GetEmployeeList(BPN);


            DateTime membershipDate = DateTime.Now;
            PersonIDAddress employee = new PersonIDAddress();

            // string driveLetter = _configuration["DriveLetter"];
            string driveLetter = _applicationSettings.DriveLetter;
            string statementFolderName = string.Concat(SSR, "_", txtStatementYear, "_", DateTime.Now.ToString("ddMMyyyyHHmmss"));
            string statementFolder = driveLetter + @":\Statements\" + statementFolderName;


            foreach (ActiveEmp emp in employees)
            {
                try
                {
                    if (Directory.Exists(statementFolder) == false) Directory.CreateDirectory(statementFolder);
                    
                    personDetail = GetEmployeeDetail(emp.SSNNumber, txtStatementYear);

                    List<EmployeeStatementResponse> employeeStatementResponses = GetContributions(emp.SSNNumber, txtStatementYear);

                        var globalSettings = new GlobalSettings
                        {
                            ColorMode = ColorMode.Color,
                            Orientation = Orientation.Portrait,
                            PaperSize = PaperKind.A4,
                            Margins = new MarginSettings { Top = 1, Bottom = 20 },
                            DocumentTitle = string.Concat(emp.SSNNumber, "_", txtStatementYear),
                            Out = statementFolder + @"\" + string.Concat(emp.SSNNumber, "_", txtStatementYear, ".pdf")
                        };

                        var objectSettings = new ObjectSettings
                        {
                            PagesCount = true,
                            HtmlContent = GetHTMLString(employeeStatementResponses, personDetail.Fullname, personDetail.DateOfBirth, personDetail.Gender, personDetail.IdNumber, txtStatementYear, personDetail.SsnNumber, personDetail.SsrNumber, personDetail.MembershipDate, personDetail.AddressOne, personDetail.AddressTwo, personDetail.AddressThree, "", personDetail.City, personDetail.Country),
                            WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "ReportCSS", "EmployeeStatement.css") },
                            HeaderSettings = { FontName = "Courier New", FontSize = 9, Right = ".", Line = false },
                            FooterSettings = { FontName = "BroadWay", FontSize = 12, Line = false, Left = "A Life Long Promise." }
                        };

                        var pdf = new HtmlToPdfDocument()
                        {
                            GlobalSettings = globalSettings,
                            Objects = { objectSettings }
                        };

                        _converter.Convert(pdf);
                }
                catch (Exception ex)
                {
                    string hj = ex.Message;
                }
            }
            string startPath = statementFolder;
            if (System.IO.Directory.Exists(driveLetter + @":\Archives") == false) System.IO.Directory.CreateDirectory(driveLetter + @":\Archives");
            string zipPath = driveLetter + @":\Archives\" + string.Concat(statementFolderName, ".zip");

            ZipFile.CreateFromDirectory(startPath, zipPath);

            Directory.Delete(statementFolder, true);

            byte[] fileBytes = System.IO.File.ReadAllBytes(zipPath);


            return File(fileBytes, "application/force-download", string.Concat(statementFolderName, ".zip"));

            // return View("Index");
        }



        public List<ActiveEmp> GetEmployeeList(long BPN)
        {
            return employees = _appDbContext.
                
                ActiveEmp.FromSqlRaw<ActiveEmp>("EXEC [REG].[uspGetEmployeeListing] @EmployerBP = {0}", BPN)
                            .ToList();
        }

        public EmployeeDetailsDto GetEmployeeDetail(string SSN, string StatementYear)
        {
            EmployeeDetailsDto empDetails = new EmployeeDetailsDto();

            PersonIDAddress person = new PersonIDAddress();
            CodeDescription lk = new CodeDescription(_appDbContext, _accessor);
            empDetails.SsnNumber = SSN;
            empDetails.StatementYear = StatementYear;
            try
            {
                string strSql = "DECLARE @BusinessPartnerNumber bigint, " +
                                " @GUID nvarchar(200),  @Title nvarchar(5), " +
                                " @FirstName nvarchar(100), @Surname nvarchar(100), " +
                                " @OtherName nvarchar(100), @Fullnames nvarchar(300), " +
                                " @Suffix nvarchar(5), @Sex nvarchar(1), " +
                                " @BirthDate datetime, @DeathDate datetime, " +
                                " @MaritalStatusCode nvarchar(1), @NationalityCode smallint, " +
                                " @CitizenshipCode smallint, @TypeOfPerson smallint, " +
                                " @BirthDateComment nvarchar(100),  @CreationSourcePerson nvarchar(4), " +
                                " @UserNamePerson nvarchar(20), @UserIdPerson bigint,  " +
                                " @CreationDatePerson datetime,  @DateLastChangedPerson datetime,  " +
                                " @LastChangedByPerson nvarchar(20), @Address1 nvarchar(100),  " +
                                " @Address2 nvarchar(100), @Address3 nvarchar(100),  " +
                                " @Address4 nvarchar(100), @TownCode smallint,  " +
                                " @RegionCode nvarchar(10), @CountryCode nvarchar(3),  " +
                                " @PostalAddress1 nvarchar(100), @PostalAddress2 nvarchar(100), " +
                                " @PostalAddress3 nvarchar(100), @PostalAddress4 nvarchar(100), " +
                                " @PostalTownCode smallint, @ZoneCode nvarchar(10),  " +
                                " @PostalRegionCode nvarchar(10), @PostalCountryCode nvarchar(3), " +
                                " @MobilePhone nvarchar(20), @TelephoneNumber nvarchar(20), " +
                                " @EmailAddress nvarchar(100), @Website nvarchar(100), " +
                                " @AddressValidFromDate datetime, @AddressValidToDate datetime, " +
                                " @CreationSourceAddress nvarchar(4), @UserNameAddress nvarchar(20), " +
                                " @UserIdAddress bigint, @CreationDateAddress datetime, " +
                                " @DateLastChangedAddress datetime, @LastChangedByAddress nvarchar(20), " +
                                " @IDType nvarchar(6), @IDNumber nvarchar(25), " +
                                " @BirthCertificateNumber nvarchar(25), @PassportNumber nvarchar(25), " +
                                " @DriversLicenceNumber nvarchar(25), @CreationSourceIDs nvarchar(4), " +
                                " @UserNameIDs nvarchar(20), @UserIdIDs bigint, " +
                                " @CreationDateIDs datetime, @DateLastChangedIDs datetime, " +
                                " @LastChangedByIDs nvarchar(20), @IDsValidFromDate datetime, " +
                                " @IDsValidToDate datetime, @RowsAffected int, " +
                                " @ErrorNumber bigint, @ErrorMessage nvarchar(200) " +

                                " EXEC[P4Portal].[uspFindPersonIDsAddressesBySSR] @SSNNumber = '" + SSN + "', " +
                                " @BusinessPartnerNumber = @BusinessPartnerNumber OUTPUT,  " +
                                " @GUID = @GUID OUTPUT, @Title = @Title OUTPUT, " +
                                " @FirstName = @FirstName OUTPUT, @Surname = @Surname OUTPUT, " +
                                " @OtherName = @OtherName OUTPUT, @Fullnames = @Fullnames OUTPUT, " +
                                " @Suffix = @Suffix OUTPUT, @Sex = @Sex OUTPUT, " +
                                " @BirthDate = @BirthDate OUTPUT, @DeathDate = @DeathDate OUTPUT, " +
                                " @MaritalStatusCode = @MaritalStatusCode OUTPUT, @NationalityCode = @NationalityCode OUTPUT, " +
                                " @CitizenshipCode = @CitizenshipCode OUTPUT, @TypeOfPerson = @TypeOfPerson OUTPUT, " +
                                " @BirthDateComment = @BirthDateComment OUTPUT, @CreationSourcePerson = @CreationSourcePerson OUTPUT,  " +
                                " @UserNamePerson = @UserNamePerson OUTPUT,  @UserIdPerson = @UserIdPerson OUTPUT, " +
                                " @CreationDatePerson = @CreationDatePerson OUTPUT, @DateLastChangedPerson = @DateLastChangedPerson OUTPUT, " +
                                " @LastChangedByPerson = @LastChangedByPerson OUTPUT, @Address1 = @Address1 OUTPUT, " +
                                " @Address2 = @Address2 OUTPUT, @Address3 = @Address3 OUTPUT, " +
                                " @Address4 = @Address4 OUTPUT, @TownCode = @TownCode OUTPUT, " +
                                " @RegionCode = @RegionCode OUTPUT, @CountryCode = @CountryCode OUTPUT, " +
                                " @PostalAddress1 = @PostalAddress1 OUTPUT, @PostalAddress2 = @PostalAddress2 OUTPUT, " +
                                " @PostalAddress3 = @PostalAddress3 OUTPUT, @PostalAddress4 = @PostalAddress4 OUTPUT, " +
                                " @PostalTownCode = @PostalTownCode OUTPUT, @ZoneCode = @ZoneCode OUTPUT, " +
                                " @PostalRegionCode = @PostalRegionCode OUTPUT, @PostalCountryCode = @PostalCountryCode OUTPUT, " +
                                " @MobilePhone = @MobilePhone OUTPUT, @TelephoneNumber = @TelephoneNumber OUTPUT, " +
                                " @EmailAddress = @EmailAddress OUTPUT, @Website = @Website OUTPUT, " +
                                " @AddressValidFromDate = @AddressValidFromDate OUTPUT, @AddressValidToDate = @AddressValidToDate OUTPUT, " +
                                " @CreationSourceAddress = @CreationSourceAddress OUTPUT, @UserNameAddress = @UserNameAddress OUTPUT, " +
                                " @UserIdAddress = @UserIdAddress OUTPUT, @CreationDateAddress = @CreationDateAddress OUTPUT, " +
                                " @DateLastChangedAddress = @DateLastChangedAddress OUTPUT, @LastChangedByAddress = @LastChangedByAddress OUTPUT, " +
                                " @IDType = @IDType OUTPUT, @IDNumber = @IDNumber OUTPUT, " +
                                " @BirthCertificateNumber = @BirthCertificateNumber OUTPUT, @PassportNumber = @PassportNumber OUTPUT, " +
                                " @DriversLicenceNumber = @DriversLicenceNumber OUTPUT, @CreationSourceIDs = @CreationSourceIDs OUTPUT,  " +
                                " @UserNameIDs = @UserNameIDs OUTPUT, @UserIdIDs = @UserIdIDs OUTPUT, " +
                                " @CreationDateIDs = @CreationDateIDs OUTPUT, @DateLastChangedIDs = @DateLastChangedIDs OUTPUT, " +
                                " @LastChangedByIDs = @LastChangedByIDs OUTPUT, @IDsValidFromDate = @IDsValidFromDate OUTPUT, " +
                                " @IDsValidToDate = @IDsValidToDate OUTPUT, @RowsAffected = @RowsAffected OUTPUT, " +
                                " @ErrorNumber = @ErrorNumber OUTPUT, @ErrorMessage = @ErrorMessage OUTPUT ";

                person = _appDbContext.PersonIDAdrresses.FromSqlRaw<PersonIDAddress>(strSql)
                 .ToList().FirstOrDefault();
                if (person != null)
                {
                    empDetails.Fullname = string.Concat(person.FirstName, " ", person.Surname);
                    empDetails.IdNumber = person.IDNumber;
                    empDetails.StatementYear = StatementYear;
                    empDetails.DateOfBirth = person.BirthDate;
                    if (person.Sex.Equals("M"))
                    {
                        empDetails.Gender = "Male";
                    }
                    else if (person.Sex.Equals("F"))
                    {
                        empDetails.Gender = "Female";
                    }
                    else empDetails.Gender = string.Empty;

                    empDetails.AddressOne = person.Address1;
                    empDetails.AddressTwo = person.Address2;
                    empDetails.AddressThree = person.Address3;
                    empDetails.City = lk.GetLoopDescription("City", person.TownCode.ToString());
                    empDetails.Country = lk.GetLoopDescription("Country", person.CountryCode.ToString());
                }
                else
                {
                    empDetails.Fullname = string.Empty;
                    empDetails.IdNumber = string.Empty;
                    empDetails.DateOfBirth = new DateTime(1900, 01, 01);
                    empDetails.Gender = string.Empty;
                    empDetails.AddressOne = string.Empty;
                    empDetails.AddressTwo = string.Empty;
                    empDetails.AddressThree = string.Empty;
                    empDetails.City = string.Empty;
                    empDetails.Country = string.Empty;
                }
            }
            catch (Exception ex)
            {
                empDetails.Fullname = string.Empty;
                empDetails.IdNumber = string.Empty;
                empDetails.DateOfBirth = new DateTime(1900, 01, 01); ;
                empDetails.Gender = string.Empty;
                empDetails.AddressOne = string.Empty;
                empDetails.AddressTwo = string.Empty;
                empDetails.AddressThree = string.Empty;
                empDetails.City = string.Empty;
                empDetails.Country = string.Empty;
            }

            try
            {
                var empcont = _appDbContext.EmployeeStatementResponses.FromSqlRaw<EmployeeStatementResponse>("EXEC REG.uspGetContributionsByEmployeeSSN  {0}, {1}", SSN, StatementYear)
                                .ToList().FirstOrDefault();
                if (empcont == null)
                {
                    empDetails.MembershipDate = new DateTime(1900, 01, 01);
                    empDetails.SsrNumber = string.Empty;
                }
                else
                {
                    empDetails.MembershipDate = empcont.MembershipDate;
                    empDetails.SsrNumber = empcont.CurrentEmployer;
                }
            }
            catch (Exception ex)
            {
                empDetails.MembershipDate = new DateTime(1900, 01, 01);
                empDetails.SsrNumber = string.Empty;
            }

            return empDetails;
        }
        public PersonIDAddress GetEmployeeDetails(string SSN)
        {

            string strSql = "DECLARE @BusinessPartnerNumber bigint, " +
                            " @GUID nvarchar(200),  @Title nvarchar(5), " +
                            " @FirstName nvarchar(100), @Surname nvarchar(100), " +
                            " @OtherName nvarchar(100), @Fullnames nvarchar(300), " +
                            " @Suffix nvarchar(5), @Sex nvarchar(1), " +
                            " @BirthDate datetime, @DeathDate datetime, " +
                            " @MaritalStatusCode nvarchar(1), @NationalityCode smallint, " +
                            " @CitizenshipCode smallint, @TypeOfPerson smallint, " +
                            " @BirthDateComment nvarchar(100),  @CreationSourcePerson nvarchar(4), " +
                            " @UserNamePerson nvarchar(20), @UserIdPerson bigint,  " +
                            " @CreationDatePerson datetime,  @DateLastChangedPerson datetime,  " +
                            " @LastChangedByPerson nvarchar(20), @Address1 nvarchar(100),  " +
                            " @Address2 nvarchar(100), @Address3 nvarchar(100),  " +
                            " @Address4 nvarchar(100), @TownCode smallint,  " +
                            " @RegionCode nvarchar(10), @CountryCode nvarchar(3),  " +
                            " @PostalAddress1 nvarchar(100), @PostalAddress2 nvarchar(100), " +
                            " @PostalAddress3 nvarchar(100), @PostalAddress4 nvarchar(100), " +
                            " @PostalTownCode smallint, @ZoneCode nvarchar(10),  " +
                            " @PostalRegionCode nvarchar(10), @PostalCountryCode nvarchar(3), " +
                            " @MobilePhone nvarchar(20), @TelephoneNumber nvarchar(20), " +
                            " @EmailAddress nvarchar(100), @Website nvarchar(100), " +
                            " @AddressValidFromDate datetime, @AddressValidToDate datetime, " +
                            " @CreationSourceAddress nvarchar(4), @UserNameAddress nvarchar(20), " +
                            " @UserIdAddress bigint, @CreationDateAddress datetime, " +
                            " @DateLastChangedAddress datetime, @LastChangedByAddress nvarchar(20), " +
                            " @IDType nvarchar(6), @IDNumber nvarchar(25), " +
                            " @BirthCertificateNumber nvarchar(25), @PassportNumber nvarchar(25), " +
                            " @DriversLicenceNumber nvarchar(25), @CreationSourceIDs nvarchar(4), " +
                            " @UserNameIDs nvarchar(20), @UserIdIDs bigint, " +
                            " @CreationDateIDs datetime, @DateLastChangedIDs datetime, " +
                            " @LastChangedByIDs nvarchar(20), @IDsValidFromDate datetime, " +
                            " @IDsValidToDate datetime, @RowsAffected int, " +
                            " @ErrorNumber bigint, @ErrorMessage nvarchar(200) " +
                            " EXEC[P4Portal].[uspFindPersonIDsAddressesBySSR] @SSNNumber = '" + SSN + "', " +
                            " @BusinessPartnerNumber = @BusinessPartnerNumber OUTPUT,  " +
                            " @GUID = @GUID OUTPUT, @Title = @Title OUTPUT, " +
                            " @FirstName = @FirstName OUTPUT, @Surname = @Surname OUTPUT, " +
                            " @OtherName = @OtherName OUTPUT, @Fullnames = @Fullnames OUTPUT, " +
                            " @Suffix = @Suffix OUTPUT, @Sex = @Sex OUTPUT, " +
                            " @BirthDate = @BirthDate OUTPUT, @DeathDate = @DeathDate OUTPUT, " +
                            " @MaritalStatusCode = @MaritalStatusCode OUTPUT, @NationalityCode = @NationalityCode OUTPUT, " +
                            " @CitizenshipCode = @CitizenshipCode OUTPUT, @TypeOfPerson = @TypeOfPerson OUTPUT, " +
                            " @BirthDateComment = @BirthDateComment OUTPUT, @CreationSourcePerson = @CreationSourcePerson OUTPUT,  " +
                            " @UserNamePerson = @UserNamePerson OUTPUT,  @UserIdPerson = @UserIdPerson OUTPUT, " +
                            " @CreationDatePerson = @CreationDatePerson OUTPUT, @DateLastChangedPerson = @DateLastChangedPerson OUTPUT, " +
                            " @LastChangedByPerson = @LastChangedByPerson OUTPUT, @Address1 = @Address1 OUTPUT, " +
                            " @Address2 = @Address2 OUTPUT, @Address3 = @Address3 OUTPUT, " +
                            " @Address4 = @Address4 OUTPUT, @TownCode = @TownCode OUTPUT, " +
                            " @RegionCode = @RegionCode OUTPUT, @CountryCode = @CountryCode OUTPUT, " +
                            " @PostalAddress1 = @PostalAddress1 OUTPUT, @PostalAddress2 = @PostalAddress2 OUTPUT, " +
                            " @PostalAddress3 = @PostalAddress3 OUTPUT, @PostalAddress4 = @PostalAddress4 OUTPUT, " +
                            " @PostalTownCode = @PostalTownCode OUTPUT, @ZoneCode = @ZoneCode OUTPUT, " +
                            " @PostalRegionCode = @PostalRegionCode OUTPUT, @PostalCountryCode = @PostalCountryCode OUTPUT, " +
                            " @MobilePhone = @MobilePhone OUTPUT, @TelephoneNumber = @TelephoneNumber OUTPUT, " +
                            " @EmailAddress = @EmailAddress OUTPUT, @Website = @Website OUTPUT, " +
                            " @AddressValidFromDate = @AddressValidFromDate OUTPUT, @AddressValidToDate = @AddressValidToDate OUTPUT, " +
                            " @CreationSourceAddress = @CreationSourceAddress OUTPUT, @UserNameAddress = @UserNameAddress OUTPUT, " +
                            " @UserIdAddress = @UserIdAddress OUTPUT, @CreationDateAddress = @CreationDateAddress OUTPUT, " +
                            " @DateLastChangedAddress = @DateLastChangedAddress OUTPUT, @LastChangedByAddress = @LastChangedByAddress OUTPUT, " +
                            " @IDType = @IDType OUTPUT, @IDNumber = @IDNumber OUTPUT, " +
                            " @BirthCertificateNumber = @BirthCertificateNumber OUTPUT, @PassportNumber = @PassportNumber OUTPUT, " +
                            " @DriversLicenceNumber = @DriversLicenceNumber OUTPUT, @CreationSourceIDs = @CreationSourceIDs OUTPUT,  " +
                            " @UserNameIDs = @UserNameIDs OUTPUT, @UserIdIDs = @UserIdIDs OUTPUT, " +
                            " @CreationDateIDs = @CreationDateIDs OUTPUT, @DateLastChangedIDs = @DateLastChangedIDs OUTPUT, " +
                            " @LastChangedByIDs = @LastChangedByIDs OUTPUT, @IDsValidFromDate = @IDsValidFromDate OUTPUT, " +
                            " @IDsValidToDate = @IDsValidToDate OUTPUT, @RowsAffected = @RowsAffected OUTPUT, " +
                            " @ErrorNumber = @ErrorNumber OUTPUT, @ErrorMessage = @ErrorMessage OUTPUT ";

            return _appDbContext.PersonIDAdrresses.FromSqlRaw<PersonIDAddress>(strSql)
            .ToList().FirstOrDefault();
        }


        public List<EmployeeStatementResponse> GetContributions(string SSN, string StatementYear)
        {
            List<EmployeeStatementResponse> resp = new List<EmployeeStatementResponse>();
            try { 
            resp = _appDbContext.EmployeeStatementResponses.FromSqlRaw<EmployeeStatementResponse>("EXEC REG.uspGetContributionsByEmployeeSSN  {0}, {1}", SSN, StatementYear)
                         .ToList();
            }catch(Exception ex)
            {
                /// do nothing
            }
            return resp;
        }


        [HttpPost]
        public IActionResult GetPersonAddrAndID(string Criteria, string Value)
        {
            Boolean validOutcome = false;
            ViewData["ALL"] = string.Empty;
            if (Criteria == "ALL")
            {
                validOutcome = true;
                ViewData["Error"] = "";
                ViewData["ALL"] = "ALL";
                return PartialView("_PersonalDetails");
            }

            string searchValue = Value.Replace(" ", "");
            IEnumerable<Employment> empl = new List<Employment>();
            var SSRNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
            var result = _appDbContext.Employers.FromSqlRaw<Employer>("EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}", SSRNumber)
                  .ToList().FirstOrDefault();
            long BPN = result.BusinessPartnerNumber;

            var EmpStatusList = _appDbContext.EmploymentStatuses.FromSqlRaw<EmploymentStatus>("Select * from [REG].[tblStatusOfEmployment]").ToList();
            var EmpNatureList = _appDbContext.EmploymentNatures.FromSqlRaw<EmploymentNature>("Select * from [REG].[tblNatureOfEmployment]").ToList();
            var ministryList = _appDbContext.Ministries.FromSqlRaw<Ministry>("Select * from [REG].[tblGovernmentMinistry]").ToList();

            ViewBag.NatureOfEmploymentSelectList = new SelectList(EmpNatureList, "NatureOfEmploymentCode", "NatureOfEmploymentDescription");
            ViewBag.StatusOfEmploymentSelectList = new SelectList(EmpStatusList, "StatusOfEmploymentCode", "StatusOfEmploymentDescription");
            ViewBag.MinistrySelectList = new SelectList(ministryList, "GovernmentMinistryCode", "GovernmentMinistryDescription");

            ViewData["Error"] = "In valid search value.";
           
            string sql = "SELECT REG.tblPersons.SSNNumber, REG.tblPersons.BusinessPartnerNumber, REG.tblPersons.FirstName + ' ' + REG.tblPersons.Surname + ' ' + REG.tblPersons.OtherName As FullName, REG.tblPersons.BirthDate, " +
                " REG.tblAddress.Address1 + ' ' + REG.tblAddress.Address2 + ' ' + REG.tblAddress.Address3 + ' ' + REG.tblAddress.Address4 + ' ' + REG.tblCity.CityName + ' ' + REG.tblCountry.COUNTRY_NAME As Address, " +
                " REG.tblPersonIDs.IDNumber, REG.tblPersonIDs.IDType, REG.tblGender.CodeDescription AS Gender FROM  REG.tblPersons LEFT OUTER JOIN " +
                 " REG.tblAddress ON REG.tblPersons.BusinessPartnerNumber = REG.tblAddress.BusinessPartnerNumber LEFT OUTER JOIN " +
                 " REG.tblGender ON REG.tblPersons.Sex = REG.tblGender.Code LEFT OUTER JOIN " +
                 " REG.tblCity ON REG.tblAddress.TownCode = REG.tblCity.CityCode LEFT OUTER JOIN " +
                 " REG.tblCountry ON REG.tblAddress.CountryCode = REG.tblCountry.COUNTRY_ACODE LEFT OUTER JOIN " +
                 " REG.tblPersonIDs ON REG.tblPersons.BusinessPartnerNumber = REG.tblPersonIDs.BusinessPartnerNumber ";
            IdNumber id = new IdNumber();
            //Regex validBPN = new Regex(@"^\d{9}$");
            //Regex validSSN = new Regex(@"^\d{7}\s{1}$");

            Regex validBPN = new Regex(@"^\d{9}$");
            Regex validSSN = new Regex(@"^([0-9]{7})([A-Z-a-z]{1})$");

            if (Criteria == "SSN" && validSSN.IsMatch(searchValue) == true)
            {
                sql += " Where REG.tblPersons.SSNNumber = '" + searchValue + "'";
                validOutcome = true;
                ViewData["Error"] = "";
            }
            if (Criteria == "SSN" && validSSN.IsMatch(searchValue) == false)
            {
                ViewData["Error"] = "Invalid Social Security Number format.";
            }
            if (Criteria == "BPN" && validBPN.IsMatch(searchValue) == true)
            {
                sql += " Where REG.tblPersons.BusinessPartnerNumber = '" + searchValue + "'";
                validOutcome = true;
                ViewData["Error"] = "";
            }
            if (Criteria == "BPN" && validBPN.IsMatch(searchValue) == false)
            {
                ViewData["Error"] = "Invalid Businees Partner Number format.";
            }
            if (Criteria.Equals("NID") == true && id.IsValidIdNumber(searchValue) == true)
            {
                sql = sql + " Where REG.tblPersonIDs.IDType = 'NID' And REG.tblPersonIDs.IDNumber = '" + id.FormatedIdNumber(searchValue) + "'";
                validOutcome = true;
                ViewData["Error"] = "";
            }

            if (Criteria.Equals("NID") == true && id.IsValidIdNumber(searchValue) == false)
            {
                ViewData["Error"] = "Invalid Identity Number format.";
            }

            if (Criteria.Equals("OID") == true && searchValue.Length > 5)
            {
                sql = sql + " Where REG.tblPersonIDs.IDType <> 'NID' And REG.tblPersonIDs.IDNumber = '" + searchValue + "'";
                validOutcome = true;
                ViewData["Error"] = "";
            }

            if (validOutcome == true)
            {
                var naid = _appDbContext.NameAndIDNumber.FromSqlRaw<NameAndIDNumbers>(sql)
                 .ToList().FirstOrDefault();
                if (naid == null)
                {
                    ViewData["Error"] = "No records";
                    return PartialView("_PersonalDetails");
                }
                else
                {
                    ViewData["BPN"] = naid.BusinessPartnerNumber;
                    ViewData["SSN"] = naid.SSNNumber;
                    ViewData["NID"] = naid.IDNumber;
                    ViewData["FULLNAME"] = naid.FullName;
                    ViewData["GENDER"] = naid.Gender;
                   // List<Employment> employment = new List<Employment>();
                   var employment = _appDbContext.Employments.FromSqlRaw<Employment>("[P4Portal].[uspGetEmployment] @BusinessPartnerNumber = {0}, " +
                      " @EmployerBusinessPartnerNumber = {1}", naid.BusinessPartnerNumber, BPN).ToList();

                    if (employment.Count < 1)
                    {
                        ViewData["Error"] = "No existing employment with selected individual, access denied.";
                        return PartialView("_PersonalDetails");
                    }
                    else
                    {
                        return PartialView("_PersonalDetails");
                    }
                }
            }
            else
            {
                return PartialView("_PersonalDetails");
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

        public static string GetHTMLString(List<EmployeeStatementResponse> esr, string fullname, DateTime dob, string gender, string idnumber, string year, string ssn, string ssr, DateTime MembershipDate, string addr1, string addr2, string addr3, string addr4, string city, string country)
        {
            var sb = new StringBuilder();


            StringBuilder personAddress = new StringBuilder();
            if (addr1.Length != 0)
            {
                personAddress.AppendFormat(@"<br /><span class='span-normaltext'>{0}</span>", addr1.Trim().ToUpper());
            }
            if (addr2.Length != 0)
            {
                personAddress.AppendFormat(@"<br /><span class='span-normaltext'>{0}</span>", addr2.Trim().ToUpper());
            }
            if (addr3.Length != 0)
            {
                personAddress.AppendFormat(@"<br /><span class='span-normaltext'>{0}</span>", addr3.Trim().ToUpper());
            }


            if (city.Length != 0)
            {
                personAddress.AppendFormat(@"<br /><span class='span-normaltext'>{0}</span>", city.Trim().ToUpper());
            }
            //if (country.Length != 0)
            //{
            //    personAddress.AppendFormat(@"<br /><span class='span-normaltext'>{0}</span>", country.Trim().ToUpper());
            //}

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
                            <span class='hcenter'><strong>Employee Contributions</strong></span><br />
                            <span class='hcenter'><strong>Statement</strong></span><br />
                            </header>");

            sb.AppendFormat(@"<span class='span-normaltext'><strong>Contributor Name </strong>:{0}</span>
                           {8}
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
  <tr bgcolor='#03787C' >
    <td></td>
    
  </tr>
  
</table>
<table align='center' border='0'  width='1100' style='border-collapse: collapse;'>
  <tr >
    <td><span class='span-normaltext'><strong>SSN # :</strong></span></td>
    <td><span class='span-normaltext'>{1} </span></td>
    <td><span class='span-normaltext'><strong>Date of Birth:</strong></span></td>
    <td align='right'><span class='span-normaltext'>{2}</span></td>
  </tr><br><br>
  <tr>
    <td><span class='span-normaltext'><strong>ID Number :</strong></span></td>
    <td><span class='span-normaltext'>{3}</font></td>
    <td><span class='span-normaltext'><strong>Gender :</strong></span></td>
    <td align='right'><span class='span-normaltext'>{4}</span></td>
  </tr>
  <tr>
    <td><span class='span-normaltext'><strong>Last Employed By :</strong></span></td>
    <td><span class='span-normaltext'>{5}</font></td>
    <td><span class='span-normaltext'><strong>Membership Date :</strong></span></td>
    <td align='right'><span class='span-normaltext'>{6}</span></td>
  </tr>
</table>
</p>
<br />
<table align='center' border='0'  width='1100' style='border - collapse: collapse;'>
  <tr >
    <td><span class='span-normaltext'><strong>Account summary</strong></span></td>
    <td></td>
    <td></td>
 <td align='right'><span class='span-normaltext'><strong>Year:{7}</strong></span></td>
  </tr>
  <tr>
    <td></td>
    <td></td>
    <td></td>
 <td></td>
  </tr>
 
</table>
<table align='center' border='0'  width='1100' style='border-collapse: collapse;'>
  <tr bgcolor='#03787C'>
    <td></td>
  </tr>
  
</table>", fullname, ssn, dob.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture), idnumber, gender, ssr, MembershipDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture), year, personAddress);

            sb.Append(@"
                <table align='center' border='0.5'  width='1100'  cellpadding='5px' cellspacing='0' style='border-collapse: collapse;'>
                       <tr bgcolor='#d0f6f7'>
                           <td>
                               <span class='span-normaltext'><strong>Period</strong></span>
                           </td>
                           <td>
                              <span class='span-normaltext'><strong>SSR Number</strong></span>
                           </td>
                           <td>
                              <span class='span-normaltext'><strong>Employer Name</strong></span>
                           </td>
                           <td align='right'>
                             <span class='span-normaltext'><strong>Contributions(ZWL$)</strong></span>
                           </td>
                    </tr>"
            );
                decimal totalContributions = 0;
                foreach (var trans in esr)
                {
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
                        </tr>", CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(Convert.ToInt32(trans.EmploymentPeriod.Substring(trans.EmploymentPeriod.Length - 2))) + "-" + trans.EmploymentPeriod.Remove(4), trans.SSRNumber, trans.TradeName, trans.Contributions);
                    totalContributions += trans.Contributions;
                }

            sb.AppendFormat(@"
               <br><br>
                      <tr>
                          <td>
                              <span class='span-normaltext'><strong>Contribution Balance</strong></span></td>
                          <td></td>
                          <td></td>
                         <td align='right'>
                             <span class='span-normaltext'><strong>{0}</strong></span></td>
                     </tr>
               </table>", totalContributions
            );

            sb.AppendFormat(@"</table> <p class='span-normaltext'><strong>Note:</strong></p>

                        <li class='span-normaltext'><i>The maximum number of months for which contributions can be paid is 12 months in one year.</i></li>
                        <li class='span-normaltext'><i>Membership date refers to the date of first joining the NSSA Scheme.</i></li>

                        <p class='span-normaltext'>Log onto the NSSA self-service portal, <font color='#0000FF'>https://selfservice.nssa.org.zw</font> to:</p>
                        <p class='span-normaltext'>
                        <ol>

                        <i>
                        <li class='span-normaltext'>Check the maximum monthly contribution rate</li>
                        <li class='span-normaltext'>Access your contribution statement</li>
                        <li class='span-normaltext'>Verify and update your details</li>
                        </i>
                        </ol>
                            </p>

                        <p class='span-normaltext'>For more information on NSSA services and benefits visit our website: <font color='#0000FF'> www.nssa.org.zw</font>. or contact us on the following: Telephone Number: +2638677000455 or Email: <font color='#0000FF'>info@nssa.org.zw</font></p>


                        </body>
                        </html>");

            return sb.ToString();


            return sb.ToString();
        }

       



    }
}
