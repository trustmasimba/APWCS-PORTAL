using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Mvc;
using Portal.Convertors;
using Portal.EmployerDetails.Models;
using Portal.EmployerDetails.Services.Find;
using Portal.Staff.EmployerContributions.Dtos;
using Portal.Staff.EmployerInspections.Dtos;
using Portal.Staff.EmployerInspections.Services.Find;
using Portal.Staff.EmployerInspections.Services.Save;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Staff.EmployerInspections.Controllers
{
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class EmployerInspectionsController : Controller
    {

        private readonly IPeriodToDateConvertor _periodToDateConvertor;
        private readonly IFindEmployerInspectionsService _findEmployerInspectionsService;
        private readonly IFindEmployerServices _findEmployerServices;
        private readonly IConverter _converter;
        private readonly ISaveApprovalDecisionService _saveApprovalDecisionService;
        public EmployerInspectionsController(IPeriodToDateConvertor periodToDateConvertor,
            IFindEmployerInspectionsService findEmployerInspectionsService,
            IFindEmployerServices findEmployerServices, 
            IConverter converter,
            ISaveApprovalDecisionService saveApprovalDecisionService)
        {
            _periodToDateConvertor = periodToDateConvertor;
            _findEmployerInspectionsService = findEmployerInspectionsService;
            _findEmployerServices = findEmployerServices;
            _converter = converter;
            _saveApprovalDecisionService = saveApprovalDecisionService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Approve(GetInspectionsViewModel getInspectionsViewModel)
        {
            try
            {
                DateTime StartDate = _periodToDateConvertor.ConvertToDate(getInspectionsViewModel.PeriodStart, "start");
                DateTime EndDate = _periodToDateConvertor.ConvertToDate(getInspectionsViewModel.PeriodEnd, "end");

                CurrentEmployer employer = await _findEmployerServices.GetCurrentEmployerDetails(getInspectionsViewModel.SsrNumber);

                if (StartDate == new DateTime(1900, 12, 31))
                    ModelState.AddModelError("PeriodStart", "Invalid Starting period.");
                if (EndDate == new DateTime(1900, 12, 31))
                    ModelState.AddModelError("PeriodEnd", "Invalid Ending period.");
                if (StartDate > EndDate)
                    ModelState.AddModelError("PeriodStart", "Starting period cannot be greater than Ending period.");
                if (employer is null) ModelState.AddModelError("", "Employer details not found.");

                if (ModelState.IsValid)
                {
                    GetInspectionSheetRequestDto reportRequestDto = new()
                    {
                        SsrNumber = getInspectionsViewModel.SsrNumber,
                        FromDate = StartDate,
                        ToDate = EndDate,
                        CommencementDate = employer.CommencementDate,
                        BatchNumber = NullToString(getInspectionsViewModel.BatchNumber)
                    };

                    InspectionsResponseDto inspections = await _findEmployerInspectionsService.GetInspectionsAsync(reportRequestDto);

                    if (inspections.IsValid == true)
                    {

                        ApproveOrDeclineInspectionReportRequestDto approvalRequest = new()
                        {
                            BatchNumber = NullToString(getInspectionsViewModel.BatchNumber),
                            BusinessPartnerNumber = getInspectionsViewModel.BusinessPartnerNumber,
                            DeclineReason = "",
                            IsApprove = "Y",
                            BatchReferenceNumber = 0
                           
                        };
                        bool isSaved = await _saveApprovalDecisionService.SaveApprovalDecisionAsync(approvalRequest);
                        if (isSaved == true)
                        {
                            ViewBag.Result = "Inspections approval successful";
                            return View("Index", getInspectionsViewModel);
                        } 
                        else
                            return View("Index", getInspectionsViewModel);
                    }
                    else
                    {
                        string[] errors = inspections.Errors.Split('*');

                        foreach (string error in errors)
                        {
                            ModelState.AddModelError("", error);
                        }
                        return View("Index", getInspectionsViewModel);
                    }
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "No records to show");
            }
            return View("Index", getInspectionsViewModel);
        }

        public async Task<IActionResult> NotApprove([FromBody] GetInspectionsViewModel getInspectionsViewModel)
        {
            try
            {
                DateTime StartDate = _periodToDateConvertor.ConvertToDate(getInspectionsViewModel.PeriodStart, "start");
                DateTime EndDate = _periodToDateConvertor.ConvertToDate(getInspectionsViewModel.PeriodEnd, "end");

                CurrentEmployer employer = await _findEmployerServices.GetCurrentEmployerDetails(getInspectionsViewModel.SsrNumber);

                if (StartDate == new DateTime(1900, 12, 31))
                    ModelState.AddModelError("PeriodStart", "Invalid Starting period.");
                if (EndDate == new DateTime(1900, 12, 31))
                    ModelState.AddModelError("PeriodEnd", "Invalid Ending period.");
                if (StartDate > EndDate)
                    ModelState.AddModelError("PeriodStart", "Starting period cannot be greater than Ending period.");
                if (employer is null) ModelState.AddModelError("", "Employer details not found.");

                if (ModelState.IsValid)
                {
                    GetInspectionSheetRequestDto reportRequestDto = new()
                    {
                        SsrNumber = getInspectionsViewModel.SsrNumber,
                        FromDate = StartDate,
                        ToDate = EndDate,
                        CommencementDate = employer.CommencementDate,
                        BatchNumber = NullToString(getInspectionsViewModel.BatchNumber)
                    };

                    InspectionsResponseDto inspections = await _findEmployerInspectionsService.GetInspectionsAsync(reportRequestDto);

                    if (inspections.IsValid == true)
                    {

                        ApproveOrDeclineInspectionReportRequestDto approvalRequest = new()
                        {
                            BatchNumber = NullToString(getInspectionsViewModel.BatchNumber),
                            BusinessPartnerNumber = getInspectionsViewModel.BusinessPartnerNumber,
                            DeclineReason = "",
                            IsApprove = "Y",
                            BatchReferenceNumber = 0

                        };
                        bool isSaved = await _saveApprovalDecisionService.SaveApprovalDecisionAsync(approvalRequest);
                        if (isSaved == true)
                        {
                            ViewBag.Result = "Inspections disapproval successful";
                            return View("Index", getInspectionsViewModel);
                        }
                        else
                            return View("Index", getInspectionsViewModel);
                    }
                    else
                    {
                        string[] errors = inspections.Errors.Split('*');

                        foreach (string error in errors)
                        {
                            ModelState.AddModelError("", error);
                        }
                        return View("Index", getInspectionsViewModel);
                    }
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "No records to show");
            }
            return View("Index", getInspectionsViewModel);
        }

        public async Task<IActionResult> SendForApproval([FromBody] GetInspectionsViewModel getInspectionsViewModel)
        {
            return View("Index", getInspectionsViewModel);
        }


        public async Task<IActionResult> GetInspectionSheet(GetInspectionsViewModel getInspectionsViewModel)
        {
          
            try
            {
                DateTime StartDate = _periodToDateConvertor.ConvertToDate(getInspectionsViewModel.PeriodStart, "start");
                DateTime EndDate = _periodToDateConvertor.ConvertToDate(getInspectionsViewModel.PeriodEnd, "end");

                CurrentEmployer employer = await _findEmployerServices.GetCurrentEmployerDetails(getInspectionsViewModel.SsrNumber);

                if (StartDate == new DateTime(1900, 12, 31))
                    ModelState.AddModelError("PeriodStart", "Invalid Starting period.");
                if (EndDate == new DateTime(1900, 12, 31))
                    ModelState.AddModelError("PeriodEnd", "Invalid Ending period.");
                if (StartDate > EndDate)
                    ModelState.AddModelError("PeriodStart", "Starting period cannot be greater than Ending period.");
                if (employer is null) ModelState.AddModelError("", "Employer details not found.");

                if (ModelState.IsValid)
                {
                    GetInspectionSheetRequestDto reportRequestDto = new()
                    {
                        SsrNumber = getInspectionsViewModel.SsrNumber,
                        FromDate = StartDate,
                        ToDate = EndDate,
                        CommencementDate = employer.CommencementDate,
                        BatchNumber = NullToString(getInspectionsViewModel.BatchNumber)
                    };

                    InspectionsResponseDto inspections = await _findEmployerInspectionsService.GetInspectionsAsync(reportRequestDto);

                    if (inspections.IsValid == true)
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
                            HtmlContent = GetHTMLString(employer, inspections.Inspections, reportRequestDto),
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
                    else
                    {
                        string[] errors = inspections.Errors.Split('*');

                        foreach (string error in errors)
                        {
                            ModelState.AddModelError("", error);
                        }
                        return View("Index", getInspectionsViewModel);
                    }
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "No records to show");
            }
            return View("Index", getInspectionsViewModel);
        }


        static string NullToString(object Value)
        {
            return Value == null ? "" : Value.ToString();
        }

        public static string GetHTMLString(CurrentEmployer currentEmployer,
                                           List<InspectionSheetDto> Transactions,
                                           GetInspectionSheetRequestDto inspectionSheetRequestDto)
        {
            var sb = new StringBuilder();
            string startPeriod = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(inspectionSheetRequestDto.FromDate.Month) + "-" + inspectionSheetRequestDto.FromDate.Year.ToString();
            string endPeriod = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(inspectionSheetRequestDto.ToDate.Month) + "-" + inspectionSheetRequestDto.ToDate.Year.ToString();
            string[] indstryCodeAndNameArray = currentEmployer.IndustryCode.Split("-");
            string industryCode = indstryCodeAndNameArray[0];
            string shadeCSS = "";

            //"style='background-color:black'";
            sb.AppendFormat(@"<!DOCTYPE html>
                        <html xmlns='http://www.w3.org/1999/xhtml'>
                        <head>
                            <title> Statement </title>
                        </head>
                        <body>
                            <div class='leftbox'>
                            </div>
                             <div class='middlebox'>
                                    <IMG src='https://selfservice.nssa.org.zw//img/newlogo.PNG' alt='NSSA logo' height = '81' width = '170'>
                                    <p><strong>SUMMARY OF DECLARATIONS AND PAYMENTS</strong></p>
                                </div>
                            <div class='rightbox'>
                                 <span><strong>NSSA (HEAD OFFICE)</strong></span><br />
                                 <span><strong>P O Box CY 1387</strong></span><br />                                                       
                                 <span><strong>CAUSEWAY</strong></span><br />                                                             
                                 <span><strong>HARARE</strong></span><br />                                                                             
                                 <span><strong>Tel: 04 706523-5/799030</strong></span><br />
                            </div>

                          
                           <div class='oneoffour'>
                                 <span><strong>Name of employer: </strong>{0}</span><br />
                                 <span><strong>Physical address : </strong>{1}</span><br />                                                       
                                 <span><strong></strong>{2}</span><br />                                                             
                                 <span><strong>Period Range: </strong>{3} To {4}</span><br />                                                                             
                            </div>
                            
                            <div class='twooffour'>
                                 <span><strong>SSR No: </strong>{5}</span><br />                      
                                 <span><strong>Bank: </strong>{7}</span><br /> 
                                  <span><strong>Email: </strong>{6}</span><br /> 
                            </div>

                            <div class='threeoffour'>
                                 <span><strong>Industry Code: </strong>{8}</span><br />
                                 <span><strong>Tel No: </strong>{9}</span><br />                                                       
                                 <span><strong>Account No: </strong>{10}</span><br />                                                             

                            </div>

                             <div class='fouroffour'>
                                 <span><strong>APWCS Rate: </strong>{11}</span><br />
                                 <span><strong></strong></span><br />                                                       
                                 <span><strong>Branch: </strong>{12}</span><br />                                                             
                            </div>                            
                            
                            <table>
                              <tr>
                                <th style='width: 5%;'>Period</th>
                                <th>No. of Emp. POBS</th>
                                <th>No. of Emp. APWCS</th>
                                <th>Insurable Earnings (POBS)</th>
                                <th>POBS Contribution</th>
                                <th>POBS Surcharge</th>
                                <th>Insurable Earnings (APWCS)</th>
                                <th>APWCS Premiums</th>
                                <th>APWCS Penalty</th>
                                <th>Total for the month</th>
                                <th>POBS Amount Paid</th>
                                <th>AWPCS Amount Paid</th>
                                <th>Total Payment</th>
                                <th>POBS Variance</th>
                                <th>APWCS Variance</th>
                              </tr>", currentEmployer.TradeName.Length <= 43 ? currentEmployer.TradeName : currentEmployer.TradeName.Substring(0, 42), currentEmployer.Address1, string.Concat(currentEmployer.Address2, ", ", currentEmployer.CityName.ToUpper()),
                                         startPeriod, endPeriod, currentEmployer.SSRNumber, currentEmployer.EmailAddress.Length <= 24 ? currentEmployer.EmailAddress : currentEmployer.EmailAddress.Substring(0, 23), currentEmployer.BankName,
                                         industryCode, currentEmployer.TelephoneNumber, currentEmployer.AccountNumber, string.Concat(currentEmployer.WCIFRate, "%"),
                                         currentEmployer.BranchCode.Replace(";", "").Replace(",", ""));

            decimal POBSContributionTOT = 0;
            decimal POBSSurchargeTOT = 0;
            decimal APWCSPremiumsTOT = 0;
            decimal APWCSPenaltyTOT = 0;
            decimal TotalForMonthTOT = 0;
            decimal POBSAmtPaidTOT = 0;
            decimal APWCSAmtPaidTOT = 0;
            decimal TotalPaymentTOT = 0;
            decimal POBSVarianceTOT = 0;
            decimal APWCSVarianceTOT = 0;
            bool isFirstRow = true;

            foreach (var trans in Transactions)
            {
                string period = "";
                decimal value = 0;
                //decimal runningbalance = 0;
                string POBSNumofworkers = "";
                string APWCSNumofworkers = "";
                string InsurableEarningPOBS = "";
                string InsurableEarningAPWCS = "";
                string POBSContribution = "";
                string POBSSurcharge = "";
                string APWCSPremiums = "";
                string APWCSPenalty = "";
                string TotalForMonth = "";
                string POBSAmtPaid = "";
                string APWCSAmtPaid = "";
                string TotalPayment = "";
                string POBSVariance = "";
                string APWCSVariance = "";
                // decimal TotalVariance = 0;

                if (isFirstRow == true) period = "<strong>Bal b/d<strong>";
                else
                    period = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(Int32.Parse(trans.Month)) + "-" + trans.Year.ToString().Substring(trans.Year.ToString().Length - 2);

                //if (isFirstRow == true) POBSNumofworkers = "";
                //else 
                POBSNumofworkers = trans.NumberOfEmployeesPobs.ToString();

                //if (isFirstRow == true) APWCSNumofworkers = "";
                //else
                APWCSNumofworkers = trans.NumberOfEmployeesPobs.ToString();

                //value = 0;
                if (decimal.TryParse(Convert.ToString(trans.PobsContribution), out value))
                {
                    POBSContribution = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    POBSContributionTOT += value;

                }
                else
                {
                    POBSContribution = "";
                    POBSContributionTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.PobsSurcharge), out value))
                {
                    POBSSurcharge = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    if (isFirstRow == true) POBSSurcharge = "";
                    POBSSurchargeTOT += value;

                }
                else
                {
                    POBSSurcharge = "";
                    POBSSurchargeTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.ApwcsPremiums), out value))
                {
                    APWCSPremiums = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    APWCSPremiumsTOT += value;

                }
                else
                {
                    APWCSPremiums = "";
                    APWCSPremiumsTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.ApwcsPenalty), out value))
                {
                    APWCSPenalty = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    if (isFirstRow == true) APWCSPenalty = "";
                    APWCSPenaltyTOT += value;

                }
                else
                {
                    APWCSPenalty = "";
                    APWCSPenaltyTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.TotalForTheMonth), out value))
                {
                    TotalForMonth = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    APWCSPenaltyTOT += value;
                }
                else
                {
                    TotalForMonth = "";
                    TotalForMonthTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.PobsAmountPaid), out value))
                {
                    POBSAmtPaid = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    if (isFirstRow == true) POBSAmtPaid = "";
                    POBSAmtPaidTOT += value;

                }
                else
                {
                    POBSAmtPaid = "";
                    POBSAmtPaidTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.ApwcsAmountPaid), out value))
                {
                    APWCSAmtPaid = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    if (isFirstRow == true) APWCSAmtPaid = "";
                    APWCSAmtPaidTOT += value;

                }
                else
                {
                    APWCSAmtPaid = "";
                    APWCSAmtPaidTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.TotalPaid), out value))
                {
                    TotalPayment = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    if (isFirstRow == true) TotalPayment = "";
                    TotalPaymentTOT += value;
                }
                else
                {
                    TotalPayment = "";
                    TotalPaymentTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.PobsVariance), out value))
                {
                    POBSVariance = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    POBSVarianceTOT += value;

                }
                else
                {
                    POBSVariance = "";
                    POBSVarianceTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.ApwcsVariance), out value))
                {
                    APWCSVariance = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    APWCSVarianceTOT += value;

                }
                else
                {
                    APWCSVariance = "";
                    APWCSVarianceTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.TotalInsurableEarningsApwcs), out value))
                {
                    InsurableEarningAPWCS = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                }
                else
                {
                    InsurableEarningAPWCS = "";
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.TotalInsurableEarningsPobs), out value))
                {
                    InsurableEarningPOBS = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);

                }
                else
                {
                    InsurableEarningPOBS = "";
                    //APWCSVarianceTOT += APWCSVariance;
                }
                value = 0;

                sb.AppendFormat(@"<tr>
                                <th><span class='normal'>{0}</span></th>
                                <th><span class='normal'>{1}</span></th>
                                <th><span class='normal'>{2}</span></th>
                                <th {15}><span class='normal'>{3}</span></th>
                                <th><span class='normal'>{4}</span></th>
                                <th><span class='normal'>{5}</span></th>
                                <th {15}><span class='normal'>{6}</span></th>
                                <th><span class='normal'>{7}</span></th>
                                <th><span class='normal'>{8}</span></th>
                                <th><span class='normal'>{9}</span></th>
                                <th><span class='normal'>{10}</span></th>
                                <th><span class='normal'>{11}</span></th>
                                <th><span class='normal'>{12}</span></th>
                                <th><span class='normal'>{13}</span></th>
                                <th><span class='normal'>{14}</span></th>
                              </tr>", period,
                                POBSNumofworkers,
                                APWCSNumofworkers,
                                InsurableEarningPOBS,
                                POBSContribution,
                                POBSSurcharge,
                                InsurableEarningAPWCS,
                                APWCSPremiums,
                                APWCSPenalty,
                                TotalForMonth,
                                POBSAmtPaid,
                                APWCSAmtPaid,
                                TotalPayment,
                                POBSVariance, APWCSVariance, shadeCSS
                  );
                shadeCSS = "";
                isFirstRow = false;
            }


            sb.Append(@" </table>
                           <br />
                       </body>
                       </html>");
            return sb.ToString();
        }

    }

}
