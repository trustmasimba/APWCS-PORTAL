using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Portal.Models;
using Microsoft.AspNetCore.Http;
using ExcelDataReader;
using System.Data;
using System.IO;
using Microsoft.AspNetCore.Identity;
using Portal.Areas.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Hosting;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Portal.Data;
using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.SS.Formula.Functions;
using System.Data.Common;
//using Serilog.Context;
using Portal.EventLog.Services;
using Portal.Contributions.Models;
using Portal.ManageEmployments.Models;

namespace Portal.Controllers
{
    [Authorize(Roles = "Administrator,User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class UploadP4Controller : Controller
    {
        //    private readonly AppDbContext _context;

        //    private readonly UserManager<ApplicationUser> _userManager;

        //    private readonly IConfiguration _configuration;

        //    private readonly IWebHostEnvironment _env;

        //    private readonly ILogService _logService;



        //    public UploadP4Controller(AppDbContext context, 
        //        UserManager<ApplicationUser> userManager, IWebHostEnvironment env,
        //        IConfiguration configuration,
        //        ILogService logService)
        //    {
        //        _context = context;
        //        _userManager = userManager;
        //        _configuration = configuration;
        //        _env = env;
        //        _logService = logService;
        //    }

        //    [HttpGet]
        //    public IActionResult Index()
        //    {

        //        return View();
        //    }

        //    [HttpGet]
        //    public IActionResult Declaration()
        //    {
        //        ViewData["ErrorReg"] = "";
        //        return View();
        //    }


        //    [HttpGet]
        //    public IActionResult ContributionCalculator()
        //    {
        //        return View();

        //    }

        //    [HttpPost]
        //    public IActionResult ShowCalculator(int dcperiod)
        //    {

        //        var SsrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber;
        //        var result = _context.Employers.FromSqlRaw<Employer>("EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}", SsrNumber)
        //              .ToList().FirstOrDefault();

        //        var resSelect = _context.P4Header.FromSqlRaw<P4Header>("EXEC P4Portal.uspGetContributionsHeader @Period = {0}, @SsrNumber = {1}", dcperiod, SsrNumber)
        //              .ToList().FirstOrDefault();

        //        if (resSelect == null)
        //        {
        //            ViewBag.ErrorMessage = "Records for the period do not exist. Please ensure you have saved contributions totals.";
        //            return View("NotFound");
        //        }

        //        decimal pobsRate = resSelect.ContributionPercentage;
        //        decimal pobsMaxInsEarn = resSelect.MaximumInsurableEarnings;

        //        SchemeRates p = new SchemeRates
        //        {
        //            SsrNumber = SsrNumber,
        //            IndustryCode = result.IndustryCode,
        //            WCIFRate = result.WCIFRate,
        //            PobsEERate = pobsRate / 2,
        //            PobsERRate = pobsRate / 2,
        //            PobsRate = pobsRate,
        //            MaximumInsurableEarnings = pobsMaxInsEarn
        //        };
        //        return PartialView("_Calculators", p);
        //    }



        //    public List<CurrentEmployee> employees = new List<CurrentEmployee>();

        //    [HttpPost]
        //    public async Task<JsonResult> Excel()
        //    {

        //        var SsrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber;
        //        string endDate = "31/12/9999";
        //        string cy = DateTime.Now.Year.ToString();
        //        string currentYear = cy.Substring(cy.Length - 2);
        //        string currentMonth = DateTime.Now.ToString("MM");
        //        string period = currentYear + currentMonth;

        //        string NPSInsurableEarnings = "0.00";
        //        string NPSContributions = "0.00";
        //        string BasicWCIF = "0.00";
        //        string ActualInsurableEarnings = "0.00";

        //        string sWebRootFolder = $"{_env.WebRootPath}\\UploadFiles\\";
        //        string sFileName = @"Template " + SsrNumber + "-" + DateTime.Now.ToString("ddMMyyyyHHmmss") + ".xlsx";
        //        //string sFileName = @"Template.xlsx";
        //        string URL = string.Format("{0}://{1}/{2}", Request.Scheme, Request.Host, sFileName);
        //        FileInfo file = new FileInfo($"{_env.WebRootPath}\\UploadFiles\\{sFileName}");
        //        var memory = new MemoryStream();
        //        using (var fs = new FileStream($"{_env.WebRootPath}\\UploadFiles\\{sFileName}", FileMode.Create, FileAccess.Write))
        //        {

        //            IWorkbook workbook;
        //            workbook = new XSSFWorkbook();
        //            ISheet excelSheet = workbook.CreateSheet("employee");
        //            IRow row = excelSheet.CreateRow(0);



        //            row.CreateCell(0).SetCellValue("SsrNumber");
        //            row.CreateCell(1).SetCellValue("WorksNumber");
        //            row.CreateCell(2).SetCellValue("SSNNumber");
        //            row.CreateCell(3).SetCellValue("NationalIDNumber");
        //            row.CreateCell(4).SetCellValue("Period");
        //            row.CreateCell(5).SetCellValue("BirthDate");
        //            row.CreateCell(6).SetCellValue("Surname");
        //            row.CreateCell(7).SetCellValue("Firstname");
        //            row.CreateCell(8).SetCellValue("StartDate");
        //            row.CreateCell(9).SetCellValue("EndDate");
        //            row.CreateCell(10).SetCellValue("NPSInsurableEarnings");
        //            row.CreateCell(11).SetCellValue("NPSContributions");
        //            row.CreateCell(12).SetCellValue("BasicWCIF");
        //            row.CreateCell(13).SetCellValue("ActualInsurableEarnings");

        //            employees = _context.CurrentEmployees.FromSqlRaw<CurrentEmployee>("EXEC P4Portal.uspGetActiveEmployeesBySSR @SsrNumber = {0}", SsrNumber)
        //                      .ToList();


        //            var currentRow = 0;

        //            foreach (var employee in employees)
        //            {
        //                currentRow += 1;
        //                row = excelSheet.CreateRow(currentRow);
        //                row.CreateCell(0).SetCellValue(SsrNumber);
        //                row.CreateCell(1).SetCellValue(employee.WorksNumber);
        //                row.CreateCell(2).SetCellValue(employee.SSNNumber);
        //                row.CreateCell(3).SetCellValue(employee.IdNumber);
        //                row.CreateCell(4).SetCellValue(period);
        //                row.CreateCell(5).SetCellValue(employee.BirthDate);
        //                row.CreateCell(6).SetCellValue(employee.Surname);
        //                row.CreateCell(7).SetCellValue(employee.Firstname);
        //                row.CreateCell(8).SetCellValue(employee.Fromdate);
        //                row.CreateCell(9).SetCellValue(endDate);
        //                row.CreateCell(10).SetCellValue(NPSInsurableEarnings);
        //                row.CreateCell(11).SetCellValue(NPSContributions);
        //                row.CreateCell(12).SetCellValue(BasicWCIF);
        //                row.CreateCell(13).SetCellValue(ActualInsurableEarnings);
        //            }

        //            workbook.Write(fs);
        //        }
        //        using (var stream = new FileStream($"{_env.WebRootPath}\\UploadFiles\\{sFileName}", FileMode.Open))
        //        {
        //            await stream.CopyToAsync(memory);
        //        }

        //        memory.Position = 0;
        //        return Json(new { fileName = sFileName, errorMessage = "" });
        //    }


        //    [HttpGet]

        //    public async Task<ActionResult> Download(string file)
        //    {
        //        string filePath = $"{_env.WebRootPath}\\UploadFiles\\{file}";
        //        string fileName = file;

        //        byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
        //        System.IO.File.Delete(filePath);
        //        return File(fileBytes, "application/vnd.ms-excel", fileName);
        //    }


        //    List<P4Header> p4Hrd = new List<P4Header>();

        //    [HttpPost]
        //    [ValidateAntiForgeryToken]
        //    public IActionResult CheckPeriod(string dcperiod)
        //    {
        //        int periodYear = Convert.ToInt32(dcperiod.Substring(0, 2));
        //        int selPeriod;
        //        if (periodYear >= 94)
        //        {
        //            selPeriod = Convert.ToInt32("19" + dcperiod);
        //        }
        //        else
        //        {
        //            selPeriod = Convert.ToInt32("20" + dcperiod);
        //        }

        //        var SsrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber;

        //        var result = _context.Employers.FromSqlRaw<Employer>("EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}", SsrNumber)
        //              .ToList().FirstOrDefault();
        //        int registrationperiod = Convert.ToInt32(result.CommencementDate.ToString("yyyyMM"));


        //        var p4Hrd = _context.P4Header.FromSqlRaw<P4Header>("EXEC P4Portal.uspGetContributionsHeader @Period = {0}, @SsrNumber = {1}", dcperiod, SsrNumber)
        //         .ToList().FirstOrDefault();
        //        P4Header x = new P4Header();
        //        x = p4Hrd;

        //        if (selPeriod < registrationperiod)
        //        {
        //            ViewData["ErrorReg"] = "The period selected is prior the company's registration date.";
        //            return PartialView("_DecBarPartial");
        //            //return View();
        //        }
        //        else
        //        {
        //            ViewData["ErrorReg"] = "";
        //            return PartialView("_DecBarPartial", x);
        //        }
        //    }

        //    public List<P4> p4 = new List<P4>();

        //    public List<P4Output> OutputP4 = new List<P4Output>();

        //    private DeclarationValidationResponse ValidateDeclaration(string ssrNumber,
        //                                                              int declaredNumberOfEmployees,
        //                                                              decimal DeclaredInsurableEarnings,
        //                                                              string Period)
        //    {
        //        using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
        //        cmd.CommandText = "[REG].[uspValidateContributionsDeclaration]";
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.VarChar, 9) { Value = ssrNumber });
        //        cmd.Parameters.Add(new SqlParameter("@DeclaredNumberOfEmployees", SqlDbType.Int) { Value = declaredNumberOfEmployees });
        //        cmd.Parameters.Add(new SqlParameter("@DeclaredInsurableEarnings", SqlDbType.Decimal) { Value = DeclaredInsurableEarnings });
        //        cmd.Parameters.Add(new SqlParameter("@Period", SqlDbType.VarChar, 4) { Value = Period });
        //        cmd.Parameters.Add(new SqlParameter("@ErrorList", SqlDbType.NVarChar, 400) { Direction = ParameterDirection.Output });
        //        cmd.Parameters.Add(new SqlParameter("@HasErrors", SqlDbType.VarChar, 1) { Direction = ParameterDirection.Output });
        //        if (cmd.Connection.State != ConnectionState.Open)
        //        {
        //            cmd.Connection.Open();
        //        }
        //        cmd.ExecuteNonQuery();
        //        DeclarationValidationResponse response = new DeclarationValidationResponse();
        //        response.HasErrors = Convert.ToString(cmd.Parameters["@HasErrors"].Value);
        //        response.ErrorList = Convert.ToString(cmd.Parameters["@ErrorList"].Value);
        //        return response;
        //    }


        //    public async Task<IActionResult> Preview(int dcperiod, int dcyear, int dcmonth, int npsEmp,
        //                                            int apwcsEmp, decimal npsAmnt,
        //                                        decimal apwcsAmnt, IFormFile file, bool hasHdr)
        //    {
        //        _logService.LoadUser(_userManager.GetUserAsync(HttpContext.User).Result.Email, _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber);
        //        IDNumber idValidation = new();
        //        string SsrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber.ToUpper();
        //        Employer employerDetails = new Employer();
        //        employerDetails = _context.Employers.FromSqlRaw<Employer>("EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}", SsrNumber)
        //              .ToList().FirstOrDefault();

        //        DateTime registrationDate;
        //        if(employerDetails != null)
        //        {
        //            registrationDate = employerDetails.CommencementDate;
        //        }
        //        else
        //        {
        //            registrationDate = DateTime.Now;       
        //        }

        //        string usernm = _userManager.GetUserAsync(HttpContext.User).Result.UserName;
        //        SqlConnection conn = null;
        //        string strConString = _configuration.GetConnectionString("NPDbContextConnection");
        //        conn = new SqlConnection(strConString);

        //        DeclarationValidationResponse declarationValidationResponse = ValidateDeclaration(SsrNumber, npsEmp, npsAmnt, Convert.ToString(dcperiod));
        //        if(declarationValidationResponse.HasErrors.Equals("Y") == true)
        //        {
        //            Serilog.Log.Error($"Declaration => {declarationValidationResponse.ErrorList}. For SSR: {SsrNumber} and Period {dcperiod}");
        //            ViewBag.ErrorMessage = declarationValidationResponse.ErrorList;
        //            return View("NotFound");
        //        }

        //        string strSQlInsert = "[REG].[uspInsertContributionsHeader] @Period = " + dcperiod + ", @SsrNumber = '" + SsrNumber + "', " +
        //                                           " @InspectionYear = '" + dcyear + "', " +
        //                                            " @InspectionMonth = '" + dcmonth + "', " +
        //                                            " @NumberOfEmployeesApwcs = " + apwcsEmp + ", " +
        //                                            " @NumberOfEmployeesPobs = " + npsEmp + ", " +
        //                                            " @TotalInsurableEarningsPobs = " + npsAmnt + ", " +
        //                                            " @TotalInsurableEarningsAPWCS = " + apwcsAmnt + ", " +
        //                                            " @Comments = N'', " +
        //                                            " @UserName = '" + usernm + "', " +
        //                                            " @UserId = '" + 1 + "', " +
        //                                            " @RowsAffected = '', " +
        //                                            " @ErrorNumber = '', " +
        //                                            " @ErrorMessage = '' ";
        //        if(dcperiod != 0) { 
        //        Serilog.Log.Information($"Declaration => Declared for period {dcperiod}, POBS employees : {npsEmp}, POBS amount {npsAmnt}, APWCS amount:{apwcsAmnt}, APWCS employees : {apwcsEmp}, SSR : {SsrNumber} ");
        //        var resuiltInsrt = await _context.Database.ExecuteSqlRawAsync(strSQlInsert);
        //        }
        //        var resSelect = _context.P4Header.FromSqlRaw<P4Header>("EXEC P4Portal.uspGetContributionsHeader @Period = {0}, @SsrNumber = {1}", dcperiod, SsrNumber)
        //              .ToList().FirstOrDefault();
        //        if (resSelect == null)
        //        {
        //            ViewBag.ErrorMessage = "Records for the period do not exist. Please ensure you have saved contributions totals.";
        //            return View("NotFound");
        //        }
        //        Int64 EmmpCount = 0;
        //        decimal POBSTOT = 0;
        //        decimal APWCTOT = 0;

        //        string strsqlchk = "SELECT Period , SsrNumber, Count(SSNnumber) EmpCount " +
        //              " ,SUM(NPSInsurableEarnings) As NPSInsurableEarningsTOT , Sum(NPSContributions) As NPSContributionsTOT " +
        //              " , Sum(BasicWCIF) As BasicWCIFTOT , SUM(ActualInsurableEarnings) as ActualInsurableEarningsTOT " +
        //              " FROM[NPD].[REG].[tblContributions] where Period = '" + dcperiod + "' and SsrNumber = '" + SsrNumber + "'  " +
        //              " Group by Period, SsrNumber ";

        //        var reschk = _context.CheckP4UploadTOTS.FromSqlRaw<CheckP4UploadTOT>(strsqlchk)
        //             .ToList().FirstOrDefault();
        //        if (reschk == null)
        //        {
        //            EmmpCount = 0;
        //            POBSTOT = 0;
        //            APWCTOT = 0;
        //        }
        //        else
        //        {
        //            EmmpCount = reschk.EmpCount;
        //            POBSTOT = reschk.NPSInsurableEarningsTOT;
        //            APWCTOT = reschk.BasicWCIFTOT;
        //        }

        //        string valPeriod = resSelect.Period;
        //        int pobsEmp = resSelect.NumberOfEmployeesPobs;
        //        int wcifEmp = resSelect.NumberOfEmployeesApwcs;
        //        decimal pobsAmount = resSelect.TotalInsurableEarningsPobs;
        //        decimal wcifAmount = resSelect.TotalInsurableEarningsAPWCS;
        //        decimal pobsRate = resSelect.ContributionPercentage;
        //        decimal pobsMaxInsEarn = resSelect.MaximumInsurableEarnings;

        //        try
        //        {

        //            string sourcedoc = DateTime.Now.ToString("ddMMyyyyHHmmss") + "-" + file.FileName;
        //            string batchNo = SsrNumber + "-" + DateTime.Now.ToString("ddMMyyyyHHmmss");
        //            //var p4 = new List<P4>();
        //            string fileidentity = $"{_env.WebRootPath}\\UploadFiles\\{sourcedoc}";
        //            //var fileName = file.FileName;

        //            using (FileStream fileStream = System.IO.File.Create(fileidentity))
        //            {
        //                await file.CopyToAsync(fileStream);
        //                await fileStream.FlushAsync();
        //                ViewData["filepath"] = fileidentity;

        //            }

        //            string Extension = Path.GetExtension(fileidentity);

        //            int ThisPeriod;
        //            decimal ThisNPSInsurableEarnings = 0;
        //            decimal ThisNPSContributions = 0;
        //            decimal ThisBasicWCIF = 0;
        //            decimal ThisActualInsurableEarnings;
        //            string ThisSSRNumber;
        //            DateTime ThisStartDate;
        //            DateTime ThisEndDate;
        //            DateTime ThisDOB;


        //            int upPOBSempCount = 0;
        //            int upAPWCSempCount = 0;
        //            decimal upPOBSempAmount = 0;
        //            decimal upAPWCSempAmount = 0;
        //            int TotalRecords = 0;
        //            int TotalSuccess = 0;
        //            int TotalErrors = 0;

        //            bool IsHeader = hasHdr;

        //            bool success;
        //            bool successDOB;
        //            bool successStartdate;

        //            if (Extension.Equals(".xls") | Extension.Equals(".xlsx"))
        //            {

        //                // For .net core, the next line requires NuGet package, 
        //                // System.Text.Encoding.CodePages            
        //                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        //                using (var stream = System.IO.File.Open(fileidentity, FileMode.Open, FileAccess.Read))
        //                {
        //                    using var reader = ExcelReaderFactory.CreateReader(stream);
        //                    var conf = new ExcelDataSetConfiguration
        //                    {
        //                        ConfigureDataTable = _ => new ExcelDataTableConfiguration
        //                        {
        //                        }
        //                    };

        //                    var dataSet = reader.AsDataSet(conf);
        //                    var dataTable = dataSet.Tables[0];

        //                    int columnCount = dataTable.Columns.Count;

        //                    if(columnCount != 14)
        //                    {
        //                        ViewBag.ErrorMessage = "The contributions file supplied is not in the correct format, Please refer to help document for directions on how to upload P4 forms";
        //                        return View("NotFound");
        //                    }

        //                    while (reader.Read()) //Each ROW
        //                    {
        //                        if (IsHeader == false)
        //                        {
        //                            string isOk = "True";
        //                            string errors = "";
        //                            //string dbHasErrors;
        //                            string thisValidationType = "SSN";
        //                            ThisNPSContributions = 0;
        //                            ThisBasicWCIF = 0;
        //                            var p = new P4();
        //                            if (Convert.ToString(reader.GetValue(0)).Trim().Equals("") == false && Convert.ToString(reader.GetValue(4)).Trim().Equals("") == false)
        //                            {
        //                                try
        //                                {
        //                                    ThisSSRNumber = Convert.ToString(reader.GetValue(0)).Trim().ToUpper();
        //                                    if (ThisSSRNumber.Equals(SsrNumber))
        //                                    {
        //                                        p.SsrNumber = ThisSSRNumber;
        //                                    }
        //                                    else
        //                                    {
        //                                        p.SsrNumber = ThisSSRNumber;
        //                                        errors += "*Invalid SSR, The SSR of employees you are uploading and your SSR must match. ";
        //                                        isOk = "False";
        //                                    }

        //                                    p.WorksNumber = Convert.ToString(reader.GetValue(1));
        //                                    p.SSNNumber = Convert.ToString(reader.GetValue(2));
        //                                    if (p.SSNNumber.Equals(""))
        //                                    {
        //                                        thisValidationType = "NID";
        //                                    }
        //                                    success = idValidation.IsValidIdNumber(Convert.ToString(reader.GetValue(3)).Replace(" ", ""));
        //                                    if (success)
        //                                    {
        //                                        p.NationalIDNumber = idValidation.FormatId(Convert.ToString(reader.GetValue(3)).Replace(" ", ""));
        //                                    }
        //                                    else
        //                                    {
        //                                        p.NationalIDNumber = Convert.ToString(reader.GetValue(3));
        //                                        errors += "*National Identity number is not in the correct format.";
        //                                        isOk = "False";
        //                                    }
        //                                    success = Int32.TryParse(Convert.ToString(reader.GetValue(4)), out ThisPeriod);
        //                                    if (success)
        //                                    {

        //                                        if (ThisPeriod == dcperiod)
        //                                        {
        //                                            p.Period = ThisPeriod.ToString();
        //                                        }
        //                                        else
        //                                        {
        //                                            p.Period = reader.GetValue(4).ToString();
        //                                            errors += "*This period mismatch, The period for this record is different from the declare upload period.";
        //                                            isOk = "False";
        //                                        }
        //                                    }
        //                                    else
        //                                    {
        //                                        p.Period = Convert.ToString(reader.GetValue(4));
        //                                        errors += "*Failed conversion of period value. ";
        //                                        isOk = "False";
        //                                    }
        //                                    //p.BirthDate = Convert.ToString(reader.GetValue(5));
        //                                    successDOB = DateTime.TryParse(Convert.ToString(reader.GetValue(5)).Replace(".", "/").Replace("-", "/"), out ThisDOB);
        //                                    if (successDOB)
        //                                    {
        //                                        p.BirthDate = ThisDOB.ToString("dd/MM/yyyy");
        //                                        //int age = DateTime.Now.Year - ThisDOB.Year;
        //                                        //if (age < 16 || age > 65)
        //                                        //{
        //                                        //    errors += "*The employee age is " + age + ", the pensionable age must be between 16 and 65. ";
        //                                        //    isOk = "False";
        //                                        //}
        //                                    }
        //                                    else
        //                                    {
        //                                        p.BirthDate = Convert.ToString(reader.GetValue(5));
        //                                        errors += "*Failed conversion of Birth Date to Date format.";
        //                                        isOk = "False";
        //                                    }
        //                                    p.Surname = Convert.ToString(reader.GetValue(6));
        //                                    p.FirstName = Convert.ToString(reader.GetValue(7));

        //                                    successStartdate = DateTime.TryParse(Convert.ToString(reader.GetValue(8)).Replace(".", "/").Replace("-", "/"), out ThisStartDate);
        //                                    if (successStartdate)
        //                                    {
        //                                        p.StartDate = ThisStartDate.ToString("dd/MM/yyyy");
        //                                        int registrationOnStart = (ThisStartDate - registrationDate).Days;
        //                                        if (registrationOnStart < 0)
        //                                        {
        //                                            errors += "*Employee Start Date cannot be less than company Registration date.";
        //                                            isOk = "False";
        //                                        }

        //                                    }
        //                                    else
        //                                    {
        //                                        p.StartDate = Convert.ToString(reader.GetValue(8));
        //                                        errors += "*Failed conversion of Start Date to Date format.";
        //                                        isOk = "False";
        //                                    }


        //                                    if (successDOB == true && successStartdate == true)
        //                                    {
        //                                        var workingAge = ThisStartDate.Year - ThisDOB.Year;
        //                                        if (workingAge < 16)
        //                                        {
        //                                            errors += "*The minimum employment age is 16 years. ";
        //                                            isOk = "False";
        //                                        }
        //                                        if (workingAge < 0)
        //                                        {
        //                                            errors += "*Start date should not be less than date of birth. ";
        //                                            isOk = "False";
        //                                        }


        //                                    }


        //                                    success = DateTime.TryParse(Convert.ToString(reader.GetValue(9)).Replace(".", "/").Replace("-", "/"), out ThisEndDate);
        //                                    if (success)
        //                                    {
        //                                        p.EndDate = ThisEndDate.ToString("dd/MM/yyyy");
        //                                    }
        //                                    else
        //                                    {
        //                                        p.EndDate = Convert.ToString(reader.GetValue(9));
        //                                        errors += "*Failed conversion of End Date to Date format. ";
        //                                        isOk = "False";
        //                                    }
        //                                    //p.EndDate = Convert.ToString(reader.GetValue(9));
        //                                    success = decimal.TryParse(Convert.ToString(reader.GetValue(10)), out ThisNPSInsurableEarnings);
        //                                    if (success)
        //                                    {
        //                                        if (ThisNPSInsurableEarnings > pobsMaxInsEarn)
        //                                        {
        //                                            p.NPSInsurableEarnings = ThisNPSInsurableEarnings.ToString();
        //                                            errors += "*The POBS Insurable Earnings of " + ThisNPSInsurableEarnings + "  exceeds the maximum value expected of " + pobsMaxInsEarn + ". ";
        //                                            isOk = "False";
        //                                        }
        //                                        else
        //                                        {
        //                                            p.NPSInsurableEarnings = ThisNPSInsurableEarnings.ToString();
        //                                            p.ActualContribution = ((pobsRate/100) * ThisNPSInsurableEarnings).ToString();   
        //                                        }
        //                                    }
        //                                    else
        //                                    {
        //                                        p.NPSInsurableEarnings = Convert.ToString(reader.GetValue(10));
        //                                        errors += "*Failed conversion of NPS Insurable Earnings value. ";
        //                                        isOk = "False";
        //                                    }


        //                                    success = decimal.TryParse(Convert.ToString(reader.GetValue(11)), out ThisNPSContributions);
        //                                    if (success)
        //                                    {
        //                                        decimal actualPobsContribution = Math.Round(((pobsRate / 100) * ThisNPSInsurableEarnings), 2);
        //                                        if (Math.Round(ThisNPSContributions, 2) != actualPobsContribution)
        //                                        {
        //                                            p.NPSContributions = Math.Round(ThisNPSContributions, 2).ToString();
        //                                            errors += "*The POBS Contribution of " + Math.Round(ThisNPSContributions, 2) + "  is not equal to the value expected of " + actualPobsContribution + ". ";
        //                                            isOk = "False";
        //                                        }
        //                                        else
        //                                        {
        //                                            p.NPSContributions = Math.Round(ThisNPSContributions, 2).ToString();
        //                                            p.ActualContribution = ((pobsRate / 100) * ThisNPSInsurableEarnings).ToString();
        //                                        }
        //                                        //p.NPSContributions = ThisNPSContributions.ToString();
        //                                        p.NPSContributionVariance = (Math.Round(((pobsRate / 100) * ThisNPSInsurableEarnings), 2) - ThisNPSContributions).ToString();
        //                                    }
        //                                    else
        //                                    {
        //                                        p.NPSContributions = Convert.ToString(reader.GetValue(11));
        //                                        errors += "*Failed conversion of NPS Contributions value. ";
        //                                        isOk = "False";
        //                                    }

        //                                    success = decimal.TryParse(Convert.ToString(reader.GetValue(12)), out ThisBasicWCIF);
        //                                    if (success)
        //                                    {
        //                                        p.BasicWCIF = Math.Round(ThisBasicWCIF).ToString();
        //                                    }
        //                                    else
        //                                    {
        //                                        p.BasicWCIF = Convert.ToString(reader.GetValue(12));
        //                                        errors += "*Failed conversion of Basic WCIF value. ";
        //                                        isOk = "False";
        //                                    }

        //                                    //if (ThisNPSInsurableEarnings > ThisBasicWCIF)
        //                                    //{
        //                                    //    errors += "* POBS Insurable earning must not exceed APWCS earnings. ";
        //                                    //    isOk = "False";
        //                                    //}

        //                                    success = decimal.TryParse(Convert.ToString(reader.GetValue(13)), out ThisActualInsurableEarnings);
        //                                    if (success)
        //                                    {
        //                                        p.ActualInsurableEarnings = Math.Round(ThisActualInsurableEarnings).ToString();
        //                                    }
        //                                    else
        //                                    {
        //                                        p.ActualInsurableEarnings = Convert.ToString(reader.GetValue(13));
        //                                        errors += "*Failed conversion of Actual Insurable Earnings value. ";
        //                                        isOk = "False";
        //                                    }


        //                                    try
        //                                    {

        //                                        if (conn.State == ConnectionState.Open)
        //                                        { conn.Close(); }

        //                                        conn.Open();
        //                                        SqlCommand P4Command = new SqlCommand();
        //                                        P4Command.Connection = conn;
        //                                        P4Command.CommandTimeout = 900000;
        //                                        P4Command.CommandType = CommandType.StoredProcedure;
        //                                        P4Command.CommandText = "[P4Portal].[uspValidateP4]";
        //                                        P4Command.Parameters.Add("@SSN", SqlDbType.VarChar, 9).Value = p.SSNNumber;

        //                                        P4Command.Parameters.Add(@"ValidationType", SqlDbType.VarChar, 3).Value = thisValidationType;
        //                                        P4Command.Parameters.Add(@"SsrNumber", SqlDbType.VarChar, 9).Value = SsrNumber;
        //                                        P4Command.Parameters.Add(@"StartDate", SqlDbType.DateTime).Value = Convert.ToDateTime(p.StartDate);
        //                                        P4Command.Parameters.Add(@"IDNumber", SqlDbType.VarChar, 20).Value = p.NationalIDNumber;
        //                                        P4Command.Parameters.Add(@"PersonBP", SqlDbType.BigInt).Direction = ParameterDirection.Output;
        //                                        P4Command.Parameters.Add(@"InsurableEarnings", SqlDbType.Decimal).Value = p.NPSInsurableEarnings;
        //                                        P4Command.Parameters.Add(@"Period", SqlDbType.VarChar, 4).Value = p.Period;
        //                                        P4Command.Parameters.Add(@"SystemSSN", SqlDbType.VarChar, 9).Direction = ParameterDirection.Output;
        //                                        P4Command.Parameters.Add(@"HasErrors", SqlDbType.VarChar, 1).Direction = ParameterDirection.Output;
        //                                        P4Command.Parameters.Add(@"ErrorList", SqlDbType.VarChar, 400).Direction = ParameterDirection.Output;

        //                                        P4Command.ExecuteNonQuery();
        //                                        string HasErrors = Convert.ToString(P4Command.Parameters[@"HasErrors"].Value);
        //                                        string BPNumber = Convert.ToString(P4Command.Parameters[@"PersonBP"].Value);
        //                                        string SystemSSN = Convert.ToString(P4Command.Parameters[@"SystemSSN"].Value);
        //                                        string ErrorMessage = Convert.ToString(P4Command.Parameters[@"ErrorList"].Value);
        //                                        if (HasErrors.Equals("Y"))
        //                                        {
        //                                            errors = errors + " " + ErrorMessage;
        //                                            isOk = "False";
        //                                        }
        //                                        else
        //                                        {
        //                                            errors = errors + " " + ErrorMessage;
        //                                            p.PersonBP = BPNumber;
        //                                            //p.SystemSSN = SystemSSN;
        //                                            p.SSNNumber = SystemSSN;
        //                                            //isOk = "True";
        //                                        }

        //                                    }
        //                                    catch (Exception ex)
        //                                    {
        //                                        errors = errors + " " + Convert.ToString(ex.Message);
        //                                        isOk = "False";
        //                                    }

        //                                }
        //                                catch (Exception ex3)
        //                                {
        //                                    errors = errors + " " + Convert.ToString(ex3.Message);
        //                                    isOk = "False";
        //                                }

        //                                p.IsOK = isOk;
        //                                if (isOk.Equals("True"))
        //                                {
        //                                    p.ErrMsg = "";
        //                                    TotalSuccess += 1;
        //                                    upPOBSempCount += 1;
        //                                    upAPWCSempCount += 1;
        //                                    upPOBSempAmount += ThisNPSInsurableEarnings;
        //                                    upAPWCSempAmount += ThisBasicWCIF;
        //                                }
        //                                else
        //                                {
        //                                    p.ErrMsg = errors;
        //                                    TotalErrors += 1;
        //                                }
        //                                p.BatchNo = batchNo;
        //                                p.SourceDoc = sourcedoc;

        //                                p4.Add(p);

        //                                TotalRecords += 1;
        //                            }
        //                        }

        //                        IsHeader = false;

        //                    }



        //                }
        //            }
        //            else if (Extension.Equals(".csv"))
        //            {
        //                using (var streamReader = System.IO.File.OpenText(fileidentity))
        //                {
        //                    if(streamReader.ReadLine().Split(new[] { ',' }).Count() != 14)
        //                    {
        //                        ViewBag.ErrorMessage = "The contributions file supplied is not in the correct format, Please refer to help document for directions on how to upload P4 forms";
        //                        return View("NotFound");
        //                    }
        //                    while (!streamReader.EndOfStream)
        //                    {
        //                        if (IsHeader == false)
        //                        {

        //                            var line = streamReader.ReadLine();
        //                            var data = line.Split(new[] { ',' });
        //                            int columnCount = line.Split(new[] { ',' }).Count();
        //                            if(columnCount != 14)
        //                            {

        //                            }
        //                            //var person = new Person() { Name = data[0], Email = data[1], Phone = data[2] };
        //                            string isOk = "True";
        //                            string errors = "";
        //                            //string dbHasErrors;
        //                            string thisValidationType = "SSN";

        //                            var p = new P4();

        //                            if (data[0].Trim().Equals("") == false && data[4].Trim().Equals("") == false)
        //                            {
        //                                try
        //                                {
        //                                    ThisSSRNumber = Convert.ToString(data[0]).ToUpper();

        //                                    if (ThisSSRNumber.Equals(SsrNumber))
        //                                    {
        //                                        p.SsrNumber = ThisSSRNumber;
        //                                    }
        //                                    else
        //                                    {
        //                                        p.SsrNumber = ThisSSRNumber;
        //                                        errors += "*Invalid SSR, The SSR of employees you are uploading and your SSR must match. ";
        //                                        isOk = "False";
        //                                    }
        //                                    p.WorksNumber = Convert.ToString(data[1]);
        //                                    p.SSNNumber = Convert.ToString(data[2]);
        //                                    if (p.SSNNumber.Equals(""))
        //                                    {
        //                                        thisValidationType = "NID";
        //                                    }
        //                                    success = idValidation.IsValidIdNumber(Convert.ToString(data[3]).Replace(" ", ""));
        //                                    if (success)
        //                                    {
        //                                        p.NationalIDNumber = idValidation.FormatId(Convert.ToString(data[3]).Replace(" ", ""));
        //                                    }
        //                                    else
        //                                    {
        //                                        p.NationalIDNumber = Convert.ToString(data[3]);
        //                                        errors += "*National Identity number is not in the correct format.";
        //                                        isOk = "False";
        //                                    }
        //                                    success = Int32.TryParse(Convert.ToString(data[4]), out ThisPeriod);
        //                                    if (success)
        //                                    {
        //                                        //p.Period = ThisPeriod.ToString();
        //                                        if (ThisPeriod == dcperiod)
        //                                        {
        //                                            p.Period = ThisPeriod.ToString();
        //                                        }
        //                                        else
        //                                        {
        //                                            p.Period = data[4].ToString();
        //                                            errors += "*This period mismatch, The period for this record is different from the declare upload period.";
        //                                            isOk = "False";
        //                                        }
        //                                    }
        //                                    else
        //                                    {
        //                                        p.Period = Convert.ToString(data[4]);
        //                                        errors += "*Failed conversion of period value. ";
        //                                        isOk = "False";
        //                                    }
        //                                    //p.BirthDate = Convert.ToString(data[5]);

        //                                    successDOB = DateTime.TryParse(Convert.ToString(data[5]).Replace(".", "/").Replace("-", "/"), out ThisDOB);
        //                                    if (successDOB)
        //                                    {
        //                                        p.BirthDate = ThisDOB.ToString("dd/MM/yyyy");
        //                                        //int age = DateTime.Now.Year - ThisDOB.Year;
        //                                        //if (age < 16 || age > 65)
        //                                        //{
        //                                        //    errors += "*The employee age is " + age + ", the pensionable age must be between 16 and 65. ";
        //                                        //    isOk = "False";
        //                                        //}
        //                                    }
        //                                    else
        //                                    {
        //                                        p.BirthDate = Convert.ToString(data[5]);
        //                                        errors += "*Failed conversion of Start Date to Date format. ";
        //                                        isOk = "False";
        //                                    }

        //                                    p.Surname = Convert.ToString(data[6]);
        //                                    p.FirstName = Convert.ToString(data[7]);
        //                                    //p.StartDate = Convert.ToString(reader.GetValue(8));
        //                                    successStartdate = DateTime.TryParse(Convert.ToString(data[8]).Replace(".", "/").Replace("-", "/"), out ThisStartDate);
        //                                    if (successStartdate)
        //                                    {
        //                                        p.StartDate = ThisStartDate.ToString("dd/MM/yyyy");
        //                                        int registrationOnStart = (ThisStartDate - registrationDate).Days;
        //                                        if (registrationOnStart < 0)
        //                                        {
        //                                            errors += "*Employee Start Date cannot be less than company Registration date.";
        //                                            isOk = "False";
        //                                        }
        //                                    }
        //                                    else
        //                                    {
        //                                        p.StartDate = Convert.ToString(data[8]);
        //                                        errors += "*Failed conversion of Start Date to Date format. ";
        //                                        isOk = "False";
        //                                    }
        //                                    if (successDOB == true && successStartdate == true)
        //                                    {
        //                                        var workingAge = ThisStartDate.Year - ThisDOB.Year;
        //                                        if (workingAge < 16)
        //                                        {
        //                                            errors += "*The minimum employment age is 16 years. ";
        //                                            isOk = "False";
        //                                        }
        //                                        if (workingAge < 0)
        //                                        {
        //                                            errors += "*Start date should not be less than date of birth. ";
        //                                            isOk = "False";
        //                                        }
        //                                    }

        //                                    success = DateTime.TryParse(Convert.ToString(data[9]).Replace(".", "/").Replace("-", "/"), out ThisEndDate);
        //                                    if (success)
        //                                    {
        //                                        p.EndDate = ThisEndDate.ToString("dd/MM/yyyy");
        //                                    }
        //                                    else
        //                                    {
        //                                        p.EndDate = Convert.ToString(data[9]);
        //                                        errors += "*Failed conversion of End Date to Date format. ";
        //                                        isOk = "False";
        //                                    }
        //                                    //p.EndDate = Convert.ToString(data[9]);
        //                                    success = decimal.TryParse(Convert.ToString(data[10]), out ThisNPSInsurableEarnings);
        //                                    if (success)
        //                                    {
        //                                        if (ThisNPSInsurableEarnings > pobsMaxInsEarn)
        //                                        {
        //                                            p.NPSInsurableEarnings = ThisNPSInsurableEarnings.ToString();
        //                                            errors += "*The POBS Insurable Earnings of " + ThisNPSInsurableEarnings + "  exceeds the maximum value expected of " + pobsMaxInsEarn + ". ";
        //                                            isOk = "False";
        //                                        }
        //                                        else
        //                                        {
        //                                            p.NPSInsurableEarnings = ThisNPSInsurableEarnings.ToString();
        //                                            p.ActualContribution = ((pobsRate / 100) * ThisNPSInsurableEarnings).ToString();
        //                                            //MidMonth= new DateTime(year, Period, 1)
        //                                            //int age = DateTime.Now.Year - ThisDOB.Year;
        //                                            //if (age < 16 || age > 65)
        //                                            //{
        //                                            //    errors += "*The employee age is " + age + ", the pensionable age must be between 16 and 65. ";
        //                                            //    isOk = "False";
        //                                            //}
        //                                        }
        //                                    }
        //                                    else
        //                                    {
        //                                        p.NPSInsurableEarnings = Convert.ToString(data[10]);
        //                                        errors += "*Failed conversion of NPS Insurable Earnings value. ";
        //                                        isOk = "False";
        //                                    }


        //                                    success = decimal.TryParse(Convert.ToString(data[11]), out ThisNPSContributions);
        //                                    if (success)
        //                                    {
        //                                        decimal actualPobsContribution = Math.Round(((pobsRate / 100) * ThisNPSInsurableEarnings), 2);
        //                                        if (Math.Round(ThisNPSContributions, 2) != actualPobsContribution)
        //                                        {
        //                                            p.NPSContributions = Math.Round(ThisNPSContributions, 2).ToString();
        //                                            errors += "*The POBS Contribution of " + Math.Round(ThisNPSContributions, 2) + "  is not equal to the value expected of " + actualPobsContribution + ". ";
        //                                            isOk = "False";
        //                                        }
        //                                        else
        //                                        {
        //                                            p.NPSContributions = Math.Round(ThisNPSContributions, 2).ToString();
        //                                            p.ActualContribution = ((pobsRate / 100) * ThisNPSInsurableEarnings).ToString();
        //                                        }
        //                                        //p.NPSContributions = ThisNPSContributions.ToString();
        //                                        p.NPSContributionVariance = (Math.Round(((pobsRate / 100) * ThisNPSInsurableEarnings), 2) - ThisNPSContributions).ToString();
        //                                    }
        //                                    else
        //                                    {
        //                                        p.NPSContributions = Convert.ToString(data[11]);
        //                                        errors += "*Failed conversion of NPS Contributions value. ";
        //                                        isOk = "False";
        //                                    }
        //                                    success = decimal.TryParse(Convert.ToString(data[12]), out ThisBasicWCIF);
        //                                    if (success)
        //                                    {
        //                                        p.BasicWCIF = Math.Round(ThisBasicWCIF).ToString();
        //                                    }
        //                                    else
        //                                    {
        //                                        p.BasicWCIF = Convert.ToString(data[12]);
        //                                        errors += "*Failed conversion of Basic WCIF value. ";
        //                                        isOk = "False";
        //                                    }

        //                                    //if (ThisNPSInsurableEarnings > ThisBasicWCIF)
        //                                    //{
        //                                    //    errors += "*POBS Insurable earning must not exceed APWCS earnings. ";
        //                                    //    isOk = "False";
        //                                    //}

        //                                    success = decimal.TryParse(Convert.ToString(data[13]), out ThisActualInsurableEarnings);
        //                                    if (success)
        //                                    {
        //                                        p.ActualInsurableEarnings = Math.Round(ThisActualInsurableEarnings).ToString();
        //                                    }
        //                                    else
        //                                    {
        //                                        p.ActualInsurableEarnings = Convert.ToString(data[13]);
        //                                        errors += "*Failed conversion of Actual Insurable Earnings value. ";
        //                                        isOk = "False";
        //                                    }
        //                                    try
        //                                    {

        //                                        if (conn.State == ConnectionState.Open)
        //                                        { conn.Close(); }

        //                                        conn.Open();
        //                                        SqlCommand P4Command = new SqlCommand();
        //                                        P4Command.Connection = conn;
        //                                        P4Command.CommandTimeout = 900000;
        //                                        P4Command.CommandType = CommandType.StoredProcedure;
        //                                        P4Command.CommandText = "[P4Portal].[uspValidateP4]";
        //                                        P4Command.Parameters.Add("@SSN", SqlDbType.VarChar, 9).Value = p.SSNNumber;

        //                                        P4Command.Parameters.Add(@"ValidationType", SqlDbType.VarChar, 3).Value = thisValidationType;
        //                                        P4Command.Parameters.Add(@"SsrNumber", SqlDbType.VarChar, 9).Value = SsrNumber;
        //                                        P4Command.Parameters.Add(@"StartDate", SqlDbType.DateTime).Value = Convert.ToDateTime(p.StartDate);
        //                                        P4Command.Parameters.Add(@"IDNumber", SqlDbType.VarChar, 20).Value = p.NationalIDNumber;
        //                                        P4Command.Parameters.Add(@"PersonBP", SqlDbType.BigInt).Direction = ParameterDirection.Output;
        //                                        P4Command.Parameters.Add(@"InsurableEarnings", SqlDbType.Decimal).Value = p.NPSInsurableEarnings;
        //                                        P4Command.Parameters.Add(@"Period", SqlDbType.VarChar, 4).Value = p.Period;
        //                                        P4Command.Parameters.Add(@"SystemSSN", SqlDbType.VarChar, 9).Direction = ParameterDirection.Output;
        //                                        P4Command.Parameters.Add(@"HasErrors", SqlDbType.VarChar, 1).Direction = ParameterDirection.Output;
        //                                        P4Command.Parameters.Add(@"ErrorList", SqlDbType.VarChar, 400).Direction = ParameterDirection.Output;

        //                                        P4Command.ExecuteNonQuery();
        //                                        string HasErrors = Convert.ToString(P4Command.Parameters[@"HasErrors"].Value);
        //                                        string BPNumber = Convert.ToString(P4Command.Parameters[@"PersonBP"].Value);
        //                                        string SystemSSN = Convert.ToString(P4Command.Parameters[@"SystemSSN"].Value);
        //                                        string ErrorMessage = Convert.ToString(P4Command.Parameters[@"ErrorList"].Value);
        //                                        if (HasErrors.Equals("Y"))
        //                                        {
        //                                            errors = errors + " " + ErrorMessage;
        //                                            isOk = "False";
        //                                        }
        //                                        else
        //                                        {
        //                                            errors = errors + " " + ErrorMessage;
        //                                            p.PersonBP = BPNumber;
        //                                           // p.SystemSSN = SystemSSN;
        //                                            p.SSNNumber = SystemSSN;
        //                                            //isOk = "True";
        //                                        }

        //                                    }
        //                                    catch (Exception ex)
        //                                    {
        //                                        errors = errors + " " + Convert.ToString(ex.Message);
        //                                        isOk = "False";
        //                                    }

        //                                }
        //                                catch (Exception ex3)
        //                                {
        //                                    errors = errors + " " + Convert.ToString(ex3.Message);
        //                                    isOk = "False";
        //                                }
        //                                p.IsOK = isOk;
        //                                if (isOk.Equals("True"))
        //                                {
        //                                    p.ErrMsg = "";
        //                                    TotalSuccess += 1;
        //                                    upPOBSempCount += 1;
        //                                    upAPWCSempCount += 1;
        //                                    upPOBSempAmount += ThisNPSInsurableEarnings;
        //                                    upAPWCSempAmount += ThisBasicWCIF;

        //                                }
        //                                else
        //                                {
        //                                    p.ErrMsg = errors;
        //                                    TotalErrors += 1;
        //                                }

        //                                p.BatchNo = batchNo;
        //                                p.SourceDoc = sourcedoc;

        //                                p4.Add(p);
        //                                TotalRecords += 1;


        //                            }

        //                        }

        //                        IsHeader = false;
        //                    }
        //                }
        //            }
        //            else
        //            {

        //                ViewBag.ErrorMessage = "Ivalid file format, Recommend formats are .csv/.xls/.xlsx. Please refer to help document for directions on how to upload P4 forms";
        //                return View("NotFound");
        //                //return View();
        //            }

        //            ViewData["LOCK"] = "FALSE";
        //            //var percSuccess = TotalSuccess / TotalRecords;
        //            decimal percSuccess = (decimal)TotalSuccess / TotalRecords * 100;
        //            //var percSuccess1 = $"{(decimal)TotalSuccess / TotalRecords:P}";
        //            ViewData["POBSEE"] = upPOBSempCount;
        //            ViewData["APWCSEE"] = upAPWCSempCount;
        //            ViewData["POBSAMOUNT"] = upPOBSempAmount;
        //            ViewData["APWCSAMOUNT"] = upAPWCSempAmount;
        //            ViewData["TOTALSUCCESS"] = TotalSuccess;
        //            ViewData["TOTALERRORS"] = TotalErrors;
        //            ViewData["TOTALREC"] = TotalRecords;
        //            ViewData["BATCHNO"] = batchNo;

        //            ViewData["Percentage"] = (int)percSuccess + "%";
        //            if (percSuccess < 100)
        //            {
        //                ViewData["LOCK"] = "TRUE";
        //                ViewData["ERROR"] = @"The file contains " + TotalErrors + " records with errors, hover on the 'False' text for a particular record to view the errors. Please correct the red flagged records and try agian!!. ";
        //            }
        //            else
        //            {
        //                ViewData["ERROR"] = "";
        //            }

        //            if (upPOBSempCount + EmmpCount > pobsEmp && pobsEmp >= wcifEmp)
        //            {
        //                ViewData["LOCK"] = "TRUE";
        //                ViewData["ERRORPOBSCOUNT"] = $"Number of employees already submitted ({EmmpCount}) and the current count of ({upPOBSempCount}) for POBS exceeds the declared number.";

        //            }
        //            else
        //            {
        //                ViewData["ERRORPOBSCOUNT"] = "";
        //            }

        //            if (upAPWCSempCount + EmmpCount > wcifEmp && pobsEmp <= wcifEmp)
        //            {
        //                ViewData["LOCK"] = "TRUE";
        //                ViewData["ERRORAPWCSCOUNT"] = $"Number of employees already submitted ({EmmpCount}) and the current count of ({upAPWCSempCount}) for APWCS exceeds the declared number.";

        //            }
        //            else
        //            {
        //                ViewData["ERRORAPWCSCOUNT"] = "";
        //            }

        //            if (Math.Round(upPOBSempAmount + POBSTOT, 2) > Math.Round(pobsAmount, 2))
        //            {
        //                ViewData["LOCK"] = "TRUE";
        //                ViewData["ERRORPOBSAMNT"] = $"Amount for POBS already submitted ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", POBSTOT)}) and the current amount of ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", upPOBSempAmount)})  exceeds the declared amount of ({ string.Format("{0:#,##0.00;(#,##0.00);0.00}", Math.Round(pobsAmount, 2))}).";
        //            }
        //            else
        //            {
        //                ViewData["ERRORPOBSAMNT"] = "";
        //            }

        //            if (Math.Round(upAPWCSempAmount + APWCTOT, 2) > Math.Round(wcifAmount, 2))
        //            {
        //                ViewData["LOCK"] = "TRUE";
        //                ViewData["ERRORAPWCSAMNT"] = $"Amount for APWCS already submitted ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", APWCTOT)}) and the current amount of ({string.Format("{0:#,##0.00;(#,##0.00);0.00}", upAPWCSempAmount)}) exceeds the declared amount ({ string.Format("{0:#,##0.00;(#,##0.00);0.00}", Math.Round(wcifAmount, 2))}).";
        //            }
        //            else
        //            {
        //                ViewData["ERRORAPWCSAMNT"] = "";
        //            }



        //            return View("Index", p4);

        //        }
        //        catch
        //        {
        //            ViewBag.ErrorMessage = "An error has occurred, Please refer to help document for directions on how to upload P4 forms";
        //            return View("NotFound");
        //        }
        //    }




        //    [HttpPost]
        //    [ValidateAntiForgeryToken]
        //    public async Task<IActionResult> SaveRecords([FromBody] List<P4> p4data)
        //    {
        //        var UserName = _userManager.GetUserAsync(HttpContext.User).Result.UserName;
        //        int totalRecords = p4data.Count;
        //        int totalSuccess = 0;
        //        int totalFailure = 0;
        //        string batchNum = "";
        //        var SsrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber;


        //        for (int i = 0; i < p4data.Count; i++)
        //        {
        //            var p = new P4Output();
        //            if (i == 0)
        //            {
        //                if (AttachFile(p4data[i].SourceDoc, p4data[i].BatchNo, "", "", UserName) == false)
        //                {
        //                    break;
        //                }
        //            }
        //            else batchNum = p4data[i].BatchNo;

        //            string errors = "";
        //            bool success = false;
        //            if(p4data[i].IsOK.Equals("True")) 
        //            {
        //                try
        //                {
        //                     var sql = "Set dateformat dmy; " +
        //                    " DECLARE @return_value int, @ContributionsCount int, " +
        //                    " @RowsAffected int, @ErrorNumber bigint, @ErrorMessage nvarchar(200) " +
        //                    " EXEC[REG].[uspInsertContributions] " +
        //                    " @BatchNUmber = '"+ p4data[i].BatchNo +"', " +
        //                    " @BusinessPartnerNumber = " + Convert.ToInt64(p4data[i].PersonBP)+ ", " +
        //                    " @SSNNumber = '" + p4data[i].SSNNumber + "', " +
        //                    " @Period = '" + p4data[i].Period + "', @SsrNumber = '" + p4data[i].SsrNumber + "', " +
        //                    " @WorksNumber = '" + p4data[i].WorksNumber + "', @NationalIDNumber = '"+ p4data[i].NationalIDNumber +"', " +
        //                    " @ContributionsCount = @ContributionsCount OUTPUT,	@StartDate = '" + p4data[i].StartDate + "', " +
        //                    " @EndDate = '"+ p4data[i].EndDate +"', @NPSInsurableEarnings = '"+ p4data[i].NPSInsurableEarnings +"', " +
        //                    " @NPSContributions = '" + p4data[i].NPSContributions + "', @BasicWCIF = '"+ p4data[i].BasicWCIF +"', " +
        //                    " @CessationReason = '', @ActualInsurableEarnings = '" + p4data[i].ActualInsurableEarnings +"', " +
        //                    " @InsurableEarningsVariance = 0.00, @ActualContribution = '"+ p4data[i].ActualContribution + "', " +
        //                    " @NPSContributionVariance = '" + p4data[i].NPSContributionVariance + "', @UserName = '" + UserName +"', " +
        //                    " @UserId = 0, @RowsAffected = @RowsAffected OUTPUT, " +
        //                    " @ErrorNumber = @ErrorNumber OUTPUT, @ErrorMessage = @ErrorMessage OUTPUT " +
        //                    " SELECT  @ContributionsCount as N'ContributionsCount', @RowsAffected as N'RowsAffected', " +
        //                    " @ErrorNumber as N'ErrorNumber', @ErrorMessage as N'ErrorMessage' ";

        //                    var result = _context.UploadResults.FromSqlRaw<UploadResult>(sql)
        //                                    .ToList().FirstOrDefault();
        //                    if (result.RowsAffected > 0)
        //                    {
        //                        success = true;
        //                    }
        //                    else
        //                    {
        //                        success = false;
        //                        errors = errors + " * " + result.ErrorMessage;
        //                }
        //            }
        //                catch (Exception ex)
        //            {
        //                errors = errors + " " + Convert.ToString(ex.Message);
        //                success = false;
        //            }
        //        }
        //            p.SsrNumber = p4data[i].SsrNumber;
        //            p.SSNNumber = p4data[i].SSNNumber;
        //            p.PersonBP = p4data[i].PersonBP;
        //            p.WorksNumber = p4data[i].WorksNumber;
        //            p.NationalIDNumber = p4data[i].NationalIDNumber;
        //            p.Period = p4data[i].Period;
        //            p.BirthDate = p4data[i].BirthDate;
        //            p.Surname = p4data[i].Surname;
        //            p.FirstName = p4data[i].FirstName;
        //            p.StartDate = p4data[i].StartDate;
        //            p.EndDate = p4data[i].EndDate;
        //            p.NPSInsurableEarnings = p4data[i].NPSInsurableEarnings;
        //            p.NPSContributions = p4data[i].NPSContributions;
        //            p.BasicWCIF = p4data[i].NPSContributions;
        //            p.ActualInsurableEarnings = p4data[i].ActualInsurableEarnings;
        //            if (success == true) {
        //            p.IsOK = "True";
        //                totalSuccess += 1;
        //                p.ErrMsg = p4data[i].ErrMsg;
        //            }
        //            else
        //            {
        //                p.IsOK = "False";
        //                totalFailure += 1;
        //                p.ErrMsg = p4data[i].ErrMsg + " * " + errors;
        //            }

        //            p.BatchNo = p4data[i].BatchNo;
        //            p.SourceDoc = p4data[i].SourceDoc;

        //            OutputP4.Add(p);
        //        }

        //        decimal percSuccess = (decimal)totalSuccess / totalRecords * 100;

        //        ViewData["Percentage"] = (int)percSuccess + "%";
        //        ViewData["TOTALUPSUCCESS"] = totalSuccess;
        //        ViewData["TOTALUPERRORS"] = totalFailure;
        //        ViewData["TOTALUPREC"] = totalRecords;
        //        ViewData["UPBATCHNO"] = batchNum;
        //        ViewData["sPercentage"] = (int)percSuccess + "%";

        //        if (totalFailure > 0)
        //        {
        //            ViewData["ERRMSG"] = "Failed to upload : " + totalFailure + " record(s). Please correct the error(s) in a new file and try again";
        //        }
        //        else 
        //        {
        //            ViewData["ERRMSG"] = "";
        //        }

        //         return PartialView("_Results", OutputP4);
        //    }

        //    public Boolean AttachFile (string FileName, string batchNo, string officeCode, string regionCode, string usename)
        //    {
        //        SqlConnection conn = null;
        //        string strConString = _configuration.GetConnectionString("NPDbContextConnection");
        //        string fileidentity = $"{_env.WebRootPath}\\UploadFiles\\{FileName}";
        //        string Extension = Path.GetExtension(fileidentity);
        //        string filenm = FileName.Replace(Extension, "");

        //        long RowsAffected = 0;
        //        conn = new SqlConnection(strConString);
        //        conn.Open();

        //        SqlCommand Command = new SqlCommand();
        //        Command.Connection = conn;
        //        Command.CommandTimeout = 900000;
        //        Command.CommandType = CommandType.StoredProcedure;
        //        try
        //        {
        //            Command.CommandText = "[Registry].[uspInsertP4Document]";
        //            //Find Person Details 
        //            Command.Parameters.Add("@FileID", SqlDbType.BigInt).Direction = ParameterDirection.Output; ;
        //            Command.Parameters.Add("@BatchNumber", SqlDbType.VarChar, 80).Value = batchNo;  
        //            Command.Parameters.Add("@FileName", SqlDbType.VarChar, 200).Value = FileName;
        //            Command.Parameters.Add("@FileContent", SqlDbType.VarBinary).Value = System.IO.File.ReadAllBytes(Path.GetFullPath(fileidentity)); 
        //            Command.Parameters.Add("@FileExtension", SqlDbType.VarChar, 6).Value = Path.GetExtension(FileName);         
        //            Command.Parameters.Add("@RegionCode", SqlDbType.VarChar, 3).Value = regionCode;
        //            Command.Parameters.Add("@OfficeCode", SqlDbType.VarChar, 5).Value = officeCode;
        //            Command.Parameters.Add("@UserName", SqlDbType.VarChar, 60).Value = usename;
        //            Command.Parameters.Add("@RowsAffected", SqlDbType.BigInt).Direction = ParameterDirection.Output;
        //            Command.Parameters.Add("@ErrorNumber", SqlDbType.BigInt).Direction = ParameterDirection.Output;
        //            Command.Parameters.Add("@ErrorMessage", SqlDbType.VarChar, 200).Direction = ParameterDirection.Output;
        //            Command.ExecuteNonQuery();
        //            RowsAffected = Convert.ToInt64(Command.Parameters["@RowsAffected"].Value);
        //            if (RowsAffected <= 0)
        //            {
        //                //throw new ApplicationException(Convert.ToString(Command.Parameters["@ErrorMessage"].Value));
        //                return false;
        //            }
        //            else
        //            {
        //                return true;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            return false;
        //        }
        //    }




    }
}
    