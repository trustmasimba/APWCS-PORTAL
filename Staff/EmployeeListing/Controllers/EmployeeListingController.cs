using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.ManageEmployments.Dto;
using Portal.ManageEmployments.Models;
using Portal.Staff.EmployeeListing.Dtos;
using Portal.Staff.EmployeeListing.Services.Find;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Staff.EmployeeListing.Controllers
{
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class EmployeeListingController : Controller
    {
        private readonly IFindEmployeesService _findEmployeesService;
        private readonly IConverter _converter;
        private readonly IHttpContextAccessor _accessor;
        public EmployeeListingController(IFindEmployeesService findEmployeesService, IConverter converter, IHttpContextAccessor accessor)
        {
            _findEmployeesService = findEmployeesService;
            _converter = converter;
            _accessor = accessor;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> CurrentEmployeesAsync(GetActiveEmployeesViewModel getActiveEmployeesModel)
        {
            GetActiveEmployeesRequestDto getActiveEmployeesRequestDto = new()
            {
                SsrNumber = "",
                SortColumn = 0,
                SortDirection = "ASC",
                BusinessPartnerNumber = 0,
                Search = ""
            };

            if (getActiveEmployeesModel.BusinessPartnerNumber == 0 && getActiveEmployeesModel.SSRNumber is null)
                ModelState.AddModelError("", "SSR Number or Business Partner Number required.");
            if (getActiveEmployeesModel.SSRNumber is not null)
                getActiveEmployeesRequestDto.SsrNumber = getActiveEmployeesModel.SSRNumber;
            if (getActiveEmployeesModel.BusinessPartnerNumber > 0)
                getActiveEmployeesRequestDto.BusinessPartnerNumber = getActiveEmployeesModel.BusinessPartnerNumber;

            try
            {
                List<EmployeeDto> currentEmployeesDto = await _findEmployeesService.GetEmployeesAsync(getActiveEmployeesRequestDto);
                if (currentEmployeesDto.Count > 0)
                {
                    var globalSettings = new GlobalSettings
                    {
                        ColorMode = ColorMode.Color,
                        Orientation = Orientation.Portrait,
                        PaperSize = PaperKind.A4,
                        Margins = new MarginSettings { Top = 20, Bottom = 20 },
                        DocumentTitle = "NSSA Account Statement for " + getActiveEmployeesRequestDto.SsrNumber + " PDF"
                    };

                    var objectSettings = new ObjectSettings
                    {
                        PagesCount = true,
                        HtmlContent = GetHTMLString(currentEmployeesDto, getActiveEmployeesRequestDto.BusinessPartnerNumber, getActiveEmployeesRequestDto.SsrNumber),
                        WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\reportcss", "employeeListingReport.css") },
                        HeaderSettings = { FontName = "Courier New", FontSize = 9, Line = false },
                        FooterSettings = { FontName = "Courier New", FontSize = 9, Line = false, Left = "Generated on :" + DateTime.Now, Right = "Page [page] of [toPage]" }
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
                    ModelState.AddModelError("", "No records to show");
                    return View("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "No records to show");
                return View("Index");
                //Serilog.Log.Error($"Former Employees => Error - {ex.Message}");
            }
                    

        }


        [HttpPost]

        public async Task<ActionResult> CurrentEmployeeListingAsync([FromBody] GetActiveEmployeesViewModel getActiveEmployeesModel)
        {
            GetActiveEmployeesRequestDto getActiveEmployeesRequestDto = new()
            {
                SsrNumber = getActiveEmployeesModel.SSRNumber,
                SortColumn = 0,
                SortDirection = "ASC",
                BusinessPartnerNumber = getActiveEmployeesModel.BusinessPartnerNumber,
                Search = ""
            };

            List<EmployeeDto> currentEmployeesDto = new();
            try
            {
               currentEmployeesDto = await _findEmployeesService.GetEmployeesAsync(getActiveEmployeesRequestDto);
            }
            catch (Exception)
            {
                //ModelState.AddModelError("", "No records to show");
                //return View("Index")
            }
            return PartialView("_CurrentEmployeeListingPartial", currentEmployeesDto);

        }


        [HttpPost]
        //[HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult> GetPaginatedAsync(string SSRNumber, string BusinessPartnerNumber)
        {
            
            List<EmployeeDto> currentEmployeesDto = new();
            List <EmployeeDto> employees = new();
            int totalrows = 0;
            int totalrowsafterfiltering = 0;
            IFormCollection requestFormData = Request.Form;
            string searchValue = requestFormData["search[value]"].ToString();

            int skip = Convert.ToInt32(requestFormData["start"].ToString());
            int pageSize = Convert.ToInt32(requestFormData["length"].ToString());

            Microsoft.Extensions.Primitives.StringValues tempOrder = new[] { "" };
            if (requestFormData.TryGetValue("order[0][column]", out tempOrder))
            {
                string columnIndex = requestFormData["order[0][column]"].ToString();
                string sortDirection = requestFormData["order[0][dir]"].ToString();
                tempOrder = new[] { "" };

                if (requestFormData.TryGetValue($"columns[{columnIndex}][data]", out tempOrder))
                {
                    //var columName = requestFormData[$"columns[{columnIndex}][data]"].ToString();

                    if (pageSize > 0)
                    {
                        //var prop = getProperty(columnIndex);
                        try
                        {

                            GetActiveEmployeesRequestDto getActiveEmployeesRequestDto = new()
                            {
                                SsrNumber = SSRNumber,
                                SortColumn = Convert.ToInt32(columnIndex),
                                SortDirection = sortDirection,
                                BusinessPartnerNumber = Convert.ToInt64(BusinessPartnerNumber),
                                Search = searchValue
                            };

                            currentEmployeesDto = await _findEmployeesService.GetEmployeesAsync(getActiveEmployeesRequestDto);
                            if (currentEmployeesDto is not null && currentEmployeesDto.Any())
                            {
                                EmployeeDto employeeDto = currentEmployeesDto.FirstOrDefault();
                                totalrows = employeeDto.TotalCount;
                                totalrowsafterfiltering = currentEmployeesDto.Count;
                            }
                            employees = currentEmployeesDto.Skip(skip).Take(pageSize).ToList();

                            //Serilog.Log.Information($"Former Employees =>View employees with details: BPN - {employerBusinessPartnerNumber},  SortCol - {columnIndex}, SortDirection - {sortDirection}, serch value - {searchValue}");
                        }
                        catch (Exception ex)
                        {
                            //Serilog.Log.Error($"Former Employees => Error - {ex.Message}");
                        }
                    }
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

        public static string GetHTMLString(List<EmployeeDto> Transactions, long BPN, string SSR)
        {
            StringBuilder sb = new StringBuilder();
            
            sb.AppendFormat(@"<!DOCTYPE html>
                        <html xmlns='http://www.w3.org/1999/xhtml'>
                        <head>
                            <title> Statement </title>
                        </head>
                        <body>
                            
                           <IMG class='displayed' src='https://selfservice.nssa.org.zw//img/newlogo.PNG' alt='NSSA logo' height = '81' width = '170'>
                            <br />

                             <header class='hcenter'>
                                <span class='hcenter'><strong>Employee Listing</strong></span><br />
                             </header>

                            <div class='fromto from'>
                                <div class='panel'>SSR Number : <strong>{0}</strong></div>
                            </div>
                            <div class='fromto to'>
                                <div class='fromtocontent'>
                                    <span>BP Number : <strong>{1}</strong></span><br />
                                </div>
                            </div>

                            <section class='items'>
                                <div class='row'>
                                    <div class='col-2-15 panel'>
                                        <b><small>SSN Number</small></b>
                                    </div>
                                    <div class='col-2-20 panel'>
                                        <b><small>Surname</small></b>
                                    </div>
                                    <div class='col-2-30 panel'>
                                        <b><small>Firstname</small></b>
                                    </div>
                                    <div class='col-2-5 panel'>
                                        <b><small>Sex</small></b>
                                    </div>
                                    <div class='col-2-10 panel'>
                                        <b><small>Date of Birth</small></b>
                                    </div>
                                    <div class='col-2-20 panel'>
                                        <b><small>ID Number</small></b>
                                    </div>
                                    <div class='col-2-10 panel'>
                                        <b><small>Start Date</small></b>
                                    </div>
                                </div>", SSR, BPN);

            foreach (var trans in Transactions)
            {
                sb.AppendFormat(@"<div class='row'>
                                    <div class='col-1-15'>
                                        <small>{0}</small>
                                    </div>
                                    <div class='col-1-20'>
                                        <small>{1}</small>
                                    </div>
                                    <div class='col-1-30'>
                                        <small>{2}</small>
                                    </div>
                                    <div class='col-1-5'>
                                        <small>{3}</small>
                                    </div>
                                    <div class='col-1-10'>
                                        <small>{4}</small>
                                    </div>
                                    <div class='col-1-20'>
                                        <small>{5}</small>
                                    </div>
                                    <div class='col-1-10'>
                                        <small>{6}</small>
                                    </div>
                                </div></tr>", trans.SsnNumber, trans.Surname, trans.Firstname, trans.Sex, trans.BirthDate, trans.IdNumber, trans.FromDate );
                }
            int totalEmployees = Transactions.Count;
            sb.AppendFormat(@"<div class='row'>
                                    <div class='col-1-15'>
                                        <small><strong>{0}</strong></small>
                                    </div>
                                    <div class='col-1-20'>
                                        <small><strong>{1}</strong></small>
                                    </div>
                                    <div class='col-1-30'>
                                        <small>{2}</small>
                                    </div>
                                    <div class='col-1-5'>
                                        <small>{3}</small>
                                    </div>
                                    <div class='col-1-10'>
                                        <small>{4}</small>
                                    </div>
                                    <div class='col-1-20'>
                                        <small>{5}</small>
                                    </div>
                                    <div class='col-1-10'>
                                        <small>{6}</small>
                                    </div>
                                </div></tr>", "Total Number", totalEmployees, "", "", "", "", "");

            return sb.ToString();
        }

    }
}
