using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portal.Areas.Identity.Data;
using Portal.EmployerInspection.Models;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [Authorize(Roles = "Administrator,User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class InspectionController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private IConverter _converter;

        List<Inspection> Insp = new List<Inspection>();
        public InspectionController(AppDbContext context,
            UserManager<ApplicationUser> userManager, IConverter converter)
        {
            _context = context;
            _userManager = userManager;
            _converter = converter;
        }
        public IActionResult Index()
        {


            return View();
        }

        [HttpPost]
        public IActionResult InspectionSheet(AccountInputModel inspct)
        {
            if (ModelState.IsValid)
            {
                if(inspct.StartDate > inspct.EndDate)
                {
                    ModelState.AddModelError("", "Start Date should greater than End Date.");
                    return View("Index");
                }

                var SSRNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;

                string sql = "set dateformat dmy; EXEC [P4Portal].[uspGetInspectionSheet] @SsrNumber = '"+ SSRNumber + "', " +
                         " @FromDate = '" + inspct.StartDate.ToString("dd/MM/yyyy") + "', @ToDate = '" + inspct.EndDate.ToString("dd/MM/yyyy") + "'";

                var resultBPN = _context.Employers.FromSqlRaw<Employer>("EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}", SSRNumber)
                  .ToList().FirstOrDefault();
                long BPN = resultBPN.BusinessPartnerNumber;
                string fullName = _userManager.GetUserAsync(HttpContext.User).Result.FirstName + " " + _userManager.GetUserAsync(HttpContext.User).Result.LastName;

                string[] indstryCodeAndNameArray = resultBPN.IndustryCode.Split("-");
                string industryCode = indstryCodeAndNameArray[0];

                //Insp = _context.Inspections.FromSqlRaw<Inspection>("EXEC Bill.uspGetInspectionSheetDetails  @balancestartdate = 20200101, @startdate = 20200101, @EmployerBP = 400006045, @InspectionNumber = 63076").ToList();

                Insp = _context.Inspections.FromSqlRaw<Inspection>(sql).ToList();
                if (Insp.Count > 0)
                {

                    var globalSettings = new GlobalSettings
                    {
                        ColorMode = ColorMode.Color,
                        Orientation = Orientation.Landscape,
                        PaperSize = PaperKind.A4,
                        Margins = new MarginSettings { Top = 10, Bottom = 10, Right = 10, Left = 10 },
                        DocumentTitle = "Compliance Inspection Sheet  PDF"
                    };

                    var objectSettings = new ObjectSettings
                    {
                        PagesCount = true,
                        HtmlContent = GetHTMLString(Insp, resultBPN.TradeName, resultBPN.Address1, resultBPN.Address2, inspct.StartDate.ToString("dd/MM/yyyy"), inspct.EndDate.ToString("dd/MM/yyyy"), SSRNumber, resultBPN.EmailAddress,
                       resultBPN.BankName, industryCode, resultBPN.TelephoneNumber, resultBPN.AccountNumber, resultBPN.WCIFRate, resultBPN.BranchCode, fullName),
                        WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "ReportCSS", "statementRpt.css") },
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
                    ModelState.AddModelError("", "No records to show");
                    return View("Index");
                }
            }
            return View("Index");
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

        public static string GetHTMLString(List<Inspection> Transactions, string company, string addr1, string addr2, string pfrom, string pto, string ssr,
                                          string email, string bank, string icCode, string telno, string AccNo, string ApwcsRate, string branch, string employerRep)
        {
            var sb = new StringBuilder();

            string shadeCSS = "style='background-color:black'";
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
                                    <p><strong>COMPLIANCE INSPECTION SHEET</strong></p>
                                </div>
                            <div class='rightbox'>
                                 <span><strong>NSSA (HEAD OFFICE)</strong></span><br />
                                 <span><strong>P O Box CY 1387</strong></span><br />                                                       
                                 <span><strong>CAUSEWAY</strong></span><br />                                                             
                                 <span><strong>HARARE</strong></span><br />                                                                             
                                 <span><strong>Tel: 04 706523-5/799030</strong></span><br />
                            </div>

                           <span style='color: red'>1. THIS INSPECTION SHEET SERVES AS BOTH AN <u><strong>ACKNOWLEDGEMENT OF DEBT AND FINAL DEMAND</strong></u> FOR UNPAID CONTRIBUTIONS & PREMIUMS.</span> <br />
                           <span style='color: red'>2.  FAILURE TO PAY BY DUE DATE WILL RESULT IN <u><strong>LEGAL ACTION</strong></u> INCLUDING <u><strong>GARNISHEE</strong></u> BEING EFFECTED WITHOUT FURTHER COMMUNICATION.</span><br />
                           <span style='color: red'> 3.  <strong>ALL RECORDED INFORMATION HEREUNDER IS STRICTLY CONFIDENTIAL.</strong></span><br /><br />
                            
                           <div class='oneoffour'>
                                 <span><strong>NAME OF EMPLOYER: {0} </strong></span><br />
                                 <span><strong>ADDRESS  : {1}</strong></span><br />                                                       
                                 <span><strong>{2}</strong></span><br />                                                             
                                 <span><strong>INSPECTION PERIOD FROM: {3}  TO  {4}</strong></span><br />                                                                             
                            </div>
                            
                            <div class='twooffour'>
                                 <span><strong>SSR NO: {5}</strong></span><br />
                                 <span><strong>EMAIL: {6}</strong></span><br />                                                       
                                 <span><strong>BANK: {7}</strong></span><br />                                                             
                            </div>

                            <div class='threeoffour'>
                                 <span><strong>IC CODE: {8}</strong></span><br />
                                 <span><strong>TEL .NO: {9}</strong></span><br />                                                       
                                 <span><strong>ACCOUNT NO.: {10}</strong></span><br />                                                             

                            </div>

                             <div class='fouroffour'>
                                 <span><strong>APWCS RATE: {11}</strong></span><br />
                                 <span><strong></strong></span><br />                                                       
                                 <span><strong>BRANCH: {12}</strong></span><br />                                                             
                            </div>                            
                            
                            <section class='items'>
                                    
                                <!-- your favorite templating/data-binding library would come in handy here to generate these rows dynamically !-->
                                <div class='row'>
                                    <div class='col-1-7 panel'>
                                        <strong>PERIOD</strong>
                                    </div>
                                    <div class='col-1-5-t panel'>
                                        <strong>NO. OF EMP. POBS</strong>
                                    </div>
                                    <div class='col-1-5-t panel'>
                                        <strong>NO. OF EMP. APWCS</strong>
                                    </div>
                                    <div class='col-1-5-t panel'>
                                        <strong>INSURABLE EARNINGS (POBS)</strong>
                                    </div>
                                    <div class='col-1-5-t panel'>
                                        <strong>POBS Contribution</strong>
                                    </div>
                                    <div class='col-1-5-t panel'>
                                        <strong>POBS Surcharge</strong>
                                    </div>
                                    <div class='col-1-5-t panel'>
                                        <strong>INSURABLE EARNINGS (APWCS)</strong>
                                    </div>
                                    <div class='col-1-5-t panel'>
                                        <strong>APWCS Premiums</strong>
                                    </div>
                                    <div class='col-1-5-t panel'>
                                        <strong>APWCS Penalty</strong>
                                    </div>
                                    <div class='col-1-5-t panel'>
                                        <strong>TOTAL FOR THE MONTH</strong>
                                    </div> 
                                    <div class='col-1-5-t panel'>
                                        <strong>POBS AMOUNT PAID</strong>
                                    </div>
                                    <div class='col-1-5-t panel'>
                                        <strong>AWPCS AMOUNT PAID</strong>
                                    </div>  
                                    <div class='col-1-5-t panel'>
                                        <strong>TOTAL PAYMENT</strong>
                                    </div> 
                                    <div class='col-1-5-t panel'>
                                        <strong>POBS VARIANCE</strong>
                                    </div>  
                                    <div class='col-1-5-t panel'>
                                        <strong>APWCS VARIANCE</strong>
                                    </div> 
                                </div>", company, addr1, addr2, pfrom, pto, ssr,
                                                            email, bank, icCode, telno, AccNo, ApwcsRate, branch);
      
            decimal POBSContributionTOT = 0;
            decimal POBSSurchargeTOT= 0;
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

                //if (!CheckNullOrEmpty(trans.Month) && !CheckNullOrEmpty(trans.Year))
                //{
                    if (isFirstRow == true) period = "Bal b/d";
                    else
                    period = string.Concat(trans.Month.ToString(), "/", trans.Year.ToString());
                    isFirstRow = false;
                //}
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.POBSContribution), out value))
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
                if (decimal.TryParse(Convert.ToString(trans.POBSSurcharge), out value))
                {
                    POBSSurcharge = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    POBSSurchargeTOT += value;

                }
                else
                {
                    POBSSurcharge = "";
                    POBSSurchargeTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.APWCSPremiums), out value))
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
                if (decimal.TryParse(Convert.ToString(trans.APWCSPenalty), out value))
                {
                    APWCSPenalty = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    APWCSPenaltyTOT += value;

                }
                else
                {
                    APWCSPenalty = "";
                    APWCSPenaltyTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.TotalForMonth), out value))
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
                if (decimal.TryParse(Convert.ToString(trans.POBSAmtPaid), out value))
                {
                    POBSAmtPaid = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                    POBSAmtPaidTOT += value;

                }
                else
                {
                    POBSAmtPaid = "";
                    POBSAmtPaidTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.APWCSAmtPaid), out value))
                {
                    APWCSAmtPaid = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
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
                    TotalPaymentTOT += value;
                }
                else
                {
                    TotalPayment = "";
                    TotalPaymentTOT += 0;
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.POBSVariance), out value))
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
                if (decimal.TryParse(Convert.ToString(trans.APWCSVariance), out value))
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
                if (decimal.TryParse(Convert.ToString(trans.InsurableEarningAPWCS), out value))
                {
                    InsurableEarningAPWCS = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                }
                else
                {
                    InsurableEarningAPWCS = "";
                }
                value = 0;
                if (decimal.TryParse(Convert.ToString(trans.InsurableEarningPOBS), out value))
                {
                    InsurableEarningPOBS = string.Format("{0:#,##0.00;(#,##0.00);0.00}", value);
                   
                }
                else
                {
                    InsurableEarningPOBS = "";
                    //APWCSVarianceTOT += APWCSVariance;
                }
                value = 0;

                sb.AppendFormat(@"<div class='row'>
                                    <div class='col-1-7'>
                                        {0}
                                    </div>
                                    <div class='col-1-5'>
                                        {1}
                                    </div>
                                    <div class='col-1-5'>
                                        {2}
                                    </div>
                                    <div class='col-1-5-r' {15}>
                                        {3}
                                    </div>
                                    <div class='col-1-5-r'>
                                        {4}
                                    </div>
                                    <div class='col-1-5-r'>
                                        {5}
                                    </div>
                                    <div class='col-1-5-r' {15}>
                                        {6}
                                    </div>
                                    <div class='col-1-5-r'>
                                        {7}
                                    </div>
                                    <div class='col-1-5-r'>
                                        {8}
                                    </div>
                                    <div class='col-1-5-r'>
                                        {9}
                                    </div>
                                    <div class='col-1-5-r'>
                                        {10}
                                    </div>
                                    <div class='col-1-5-r'>
                                        {11}
                                    </div>  
                                    <div class='col-1-5-r'>
                                        {12}
                                    </div>
                                    <div class='col-1-5-r'>
                                        {13}
                                    </div>  
                                    <div class='col-1-5-r'>
                                        {14}
                                    </div>
                                </div></tr>", period,
                                trans.POBSNumofworkers,
                                trans.APWCSNumofworkers,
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
                                POBSVariance, APWCSVariance, shadeCSS);
                shadeCSS = "";
            }
            sb.AppendFormat(@"
                             <div class='row'>
                                    <div class='col-1-5'>
                                         <strong>Totals</strong>
                                    </div>
                                    <div class='col-1-5'>
                                        
                                    </div>
                                    <div class='col-1-5'>
                                       
                                    </div>
                                    <div class='col-1-5' {12}>
                                        
                                    </div>
                                    <div class='col-1-5-r'>
                                        <strong>{0}</strong>
                                    </div>
                                    <div class='col-1-5-r'>
                                        <strong>{1}</strong>
                                    </div>
                                    <div class='col-1-5-r' {12}>
                                       
                                    </div>
                                    <div class='col-1-5-r'>
                                       <strong>{2}</strong>
                                    </div>
                                    <div class='col-1-5-r' >
                                       <strong>{3}</strong>
                                    </div>
                                    <div class='col-1-5-r'>
                                        <strong>{4}</strong>
                                    </div>
                                    <div class='col-1-5-r'>
                                        <strong>{5}</strong>
                                    </div>
                                    <div class='col-1-5-r'>
                                        <strong>{6}</strong>
                                    </div>  
                                    <div class='col-1-5-r'>
                                       <strong>{7}</strong>
                                    </div>
                                    <div class='col-1-5-r'>
                                       <strong>{8}</strong>
                                    </div>  
                                    <div class='col-1-5-r'>
                                       <strong>{9}</strong>
                                    </div>
                                </div>

                                <div class='row'>
                                    <div class='co-1-5'>
                                        
                                    </div>
                                    <div class='cor-1-5'>
                                        
                                    </div>
                                    <div class='cor-1-5'>
                                        
                                    </div>
                                    <div class='cor-1-5'>
                                        
                                    </div>
                                    <div class='cor-1-5'>
                                        
                                    </div>
                                    <div class='cor-1-5'>
                                        
                                    </div>
                                    <div class='cor-1-5'>
                                       
                                    </div>
                                    <div class='cor-1-5'>
                                       
                                    </div>
                                    <div class='cor-1-5'>
                                       
                                    </div>
                                    <div class='cor-1-5'>
                                        
                                    </div>
                                    <div class='cor-1-5'>
                                        
                                    </div>
                                    <div class='cor-1-5'>
                                        
                                    </div>  
                                    <div class='cor-1-20'>
                                        <u><strong>Total Due:</strong></u>
                                    </div>
                                    <div class='col-1-15' style='position: absolute; text-align: right;'>
                                        <strong>{10}</strong>
                                    </div> 
                                    
                                </div>

                       </section>
                           
                            <div class='oneoffour'>
                                 <span><strong>BALANCE PAYABLE BY</strong></span> <br /> <br />
                                 <span><strong>COMPLIANCE INSPECTOR'S NAME  : </strong></span> <br / > <br />                                                    
                                 <span><strong>EMPLOYER REPRESENTATIVE :  {11}</strong></span> <br />                                                                                                                                      
                            </div>
                             <div class='twooffour'>
                                 <span><strong></strong></span>
                                 <span><strong></strong></span>                                                      
                                 <span><strong></strong></span>                                                           
                            </div>                            
                            <div class='threeoffour'>
                                 <br /> <br />
                                 <span><strong>SIGNATURE :______________________</strong></span>  <br /><br />                                                
                                 <span><strong>SIGNATURE :______________________</strong></span>  <br />                                                         
                            </div>

                            <div class='fouroffour'>
                                 <br />
                                 <span><strong></strong></span> <br />
                                 <span><strong>DATE:__________________</strong></span> <br /><br />                                                 
                                 <span><strong>DATE:__________________</strong></span>   <br />                                                          
                            </div>
                            <span><strong></strong></span><br />
                            <span><strong></strong></span><br />
                            <span><strong></strong>.</span><br /><br />
                            <span><strong>COMMENTS_______________________________________________________________________________________________________________________________________________________________</strong> </span><br /><br />
                            <span><strong>____________________________________________________________________________________________________________________________________________________________________________</strong> </span><br /><br />
                            <span><strong>____________________________________________________________________________________________________________________________________________________________________________</strong> </span><br /><br />

                       </body>
                       </html>", string.Format("{0:#,##0.00;(#,##0.00);0.00}", POBSContributionTOT), string.Format("{0:#,##0.00;(#,##0.00);0.00}", POBSSurchargeTOT),
                       string.Format("{0:#,##0.00;(#,##0.00);0.00}", APWCSPremiumsTOT), string.Format("{0:#,##0.00;(#,##0.00);0.00}", TotalForMonthTOT),
                       string.Format("{0:#,##0.00;(#,##0.00);0.00}", APWCSPenaltyTOT), string.Format("{0:#,##0.00;(#,##0.00);0.00}", POBSAmtPaidTOT),
                       string.Format("{0:#,##0.00;(#,##0.00);0.00}", APWCSAmtPaidTOT), string.Format("{0:#,##0.00;(#,##0.00);0.00}", TotalPaymentTOT),
                       string.Format("{0:#,##0.00;(#,##0.00);0.00}", POBSVarianceTOT), string.Format("{0:#,##0.00;(#,##0.00);0.00}", APWCSVarianceTOT),
                       string.Format("{0:#,##0.00;(#,##0.00);0.00}", (POBSVarianceTOT + APWCSVarianceTOT)), employerRep, "style='background-color:black'");
            return sb.ToString();
        }

        public static bool CheckNullOrEmpty<T>(T value)
        {
            if (typeof(T) == typeof(string))
                return string.IsNullOrEmpty(value as string);

            return value == null || value.Equals(default(T));
        }

    }
}
