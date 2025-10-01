using Microsoft.EntityFrameworkCore;
using Portal.EmployerDetails.Models;
using Portal.EmployerDetails.Services.Find;
using Portal.EmployerInspection.Dtos;
using Portal.EmployerInspection.Models;
using Portal.EventLog.Services;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.EmployerInspection.Services.Find
{
    public class GetInspectionSheetService : IGetInspectionSheetService
    {
        private readonly AppDbContext _context;
        private readonly IFindEmployerServices _findEmployerServices;
        

        public GetInspectionSheetService(AppDbContext context,
                                         IFindEmployerServices findEmployerServices)
        {
            _context = context;
            _findEmployerServices = findEmployerServices;
        }

        public async Task<StatusResponse> GenerateReport(string ssrNumber,
                                                         InspectionRequest inspectionSheetRequestDto,
                                                         string employerRepresentative)
        {
            StatusResponse response = new();
            try
            {
                CurrentEmployer currentEmployer = await _findEmployerServices.GetCurrentEmployerDetails(ssrNumber);
                if (currentEmployer == null)
                {
                    response.IsSuccessful = false;
                    response.Message = "Employer not found";
                }
                else
                {
                    List<Inspection> inspections = await _context.Inspections.FromSqlRaw<Inspection>(
                                                   $"set dateformat dmy; EXEC [P4Portal].[uspGetSummaryOfDeclarationsAndPayments] @SsrNumber = '{ssrNumber}', " +
                                                   $" @FromDate = '{inspectionSheetRequestDto.StartDate.ToString()}', " +
                                                   $" @ToDate = '{inspectionSheetRequestDto.EndDate.ToString()}'").ToListAsync();
                    if (inspections == null)
                    {
                        response.IsSuccessful = false;
                        response.Message = "No inspection found";
                        //Serilog.Log.Information($"Employer Inspection => {response.Message}");
                    }
                    else
                    {
                        //Serilog.Log.Information($"Employer Inspection => Generated html inspection sheet report.");
                        response.IsSuccessful = true;
                        response.Message = GetHTMLString(currentEmployer, inspections, inspectionSheetRequestDto, employerRepresentative);
                    }
                }
            }
            catch(Exception exception)
            {
                //Serilog.Log.Error($"Employer Inspection => {exception.Message}");
                response.IsSuccessful = true;
                response.Message = "An error occurred while generation Inspection Sheet Report.";
            }
            return response;
        }

        public static string GetHTMLString(CurrentEmployer currentEmployer, 
                                           List<Inspection> Transactions,
                                           InspectionRequest inspectionSheetRequestDto,
                                           string employerRepresentative)
        {
            var sb = new StringBuilder();
            string startPeriod = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(inspectionSheetRequestDto.StartDate.Month) + "-" + inspectionSheetRequestDto.StartDate.Year.ToString();
            string endPeriod = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(inspectionSheetRequestDto.EndDate.Month) + "-" + inspectionSheetRequestDto.EndDate.Year.ToString();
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
                                 <span><strong>Period Range: </strong>{3} - {4}</span><br />                                                                             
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
                                         industryCode, currentEmployer.TelephoneNumber, currentEmployer.AccountNumber, string.Concat(currentEmployer.WCIFRate,"%"),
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
            bool isFirstRow = false;/// true;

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

                //if (isFirstRow == true) period = "<strong>Bal b/d<strong>";
                //else
                    period = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(Int32.Parse(trans.Month)) + "-" + trans.Year.ToString().Substring(trans.Year.ToString().Length - 2);

                //if (isFirstRow == true) POBSNumofworkers = "";
                //else 
                    POBSNumofworkers = trans.POBSNumofworkers.ToString();

                //if (isFirstRow == true) APWCSNumofworkers = "";
                //else
                    APWCSNumofworkers = trans.APWCSNumofworkers.ToString();

                //value = 0;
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
                    if (isFirstRow == true) POBSSurcharge = "";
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
                    if (isFirstRow == true) APWCSPenalty = "";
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
                    if (isFirstRow == true) POBSAmtPaid = "";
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
