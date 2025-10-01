using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class EmployeeContributionsController : Controller
    {
        private readonly IConverter _converter;
        private IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationSettings _applicationSettings;

        private AnnualContributionsResponseDto _annualContributionsResponseDto = new AnnualContributionsResponseDto();
        
        public EmployeeContributionsController(
            IConverter converter,  
            IHttpContextAccessor httpContextAccessor,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _converter = converter;
            _httpContextAccessor = httpContextAccessor;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetEmployeeContributionsAsync(AnnualContributionRequestDto annualContributionRequestDto)
        {
            if (ModelState.IsValid)
            {
                // string ApiUrl = _configuration["ApiUrl"];
               // req.period = period;
                var token = HttpContext.Session.GetString("access_token");
                if (token != null)
                {
                    var handler = new JwtSecurityTokenHandler();
                    var jsonToken = handler.ReadToken(token);
                    JwtSecurityToken jwtSecurityToken = handler.ReadToken(token) as JwtSecurityToken;
                    annualContributionRequestDto.ssnNumber = jwtSecurityToken?.Claims.First(claim => claim.Type == "ssnNumber").Value;
                }
                using (var http = new HttpClient())
                {
                    var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(annualContributionRequestDto);
                    var buffer = Encoding.UTF8.GetBytes(myContent);
                    var byteContent = new ByteArrayContent(buffer);
                    byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
                    var response = await http.PostAsync(_applicationSettings.MemberApiUrl + "/api/v1/annual-contributions", byteContent);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    _annualContributionsResponseDto = Newtonsoft.Json.JsonConvert.DeserializeObject<AnnualContributionsResponseDto>(responseStr);
                }
                if (_annualContributionsResponseDto.StatusCode == 200)
                {
                    GlobalSettings globalSettings = new GlobalSettings
                    {
                        ColorMode = ColorMode.Color,
                        Orientation = Orientation.Portrait,
                        PaperSize = PaperKind.A4,
                        Margins = new MarginSettings { Top = 1, Bottom = 20 },
                        DocumentTitle = "Employee Contribution Statement"
                    };

                    ObjectSettings objectSettings = new ObjectSettings
                    {
                        PagesCount = true,
                        HtmlContent = GetHTMLString(_annualContributionsResponseDto.AnnualContributionsDtos, _annualContributionsResponseDto.EmployeeDetailsDto.Fullname, _annualContributionsResponseDto.EmployeeDetailsDto.DateOfBirth, _annualContributionsResponseDto.EmployeeDetailsDto.Gender, _annualContributionsResponseDto.EmployeeDetailsDto.IdNumber, annualContributionRequestDto.period, _annualContributionsResponseDto.EmployeeDetailsDto.SsnNumber, _annualContributionsResponseDto.EmployeeDetailsDto.SsrNumber, _annualContributionsResponseDto.EmployeeDetailsDto.MembershipDate, _annualContributionsResponseDto.EmployeeDetailsDto.AddressOne, _annualContributionsResponseDto.EmployeeDetailsDto.AddressTwo, _annualContributionsResponseDto.EmployeeDetailsDto.AddressThree, "", _annualContributionsResponseDto.EmployeeDetailsDto.City, _annualContributionsResponseDto.EmployeeDetailsDto.Country),
                        WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "ReportCSS", "EmployeeStatement.css") },
                        HeaderSettings = { FontName = "Courier New", FontSize = 9, Right = ".", Line = false },
                        //FooterSettings = { FontName = "Courier New", FontSize = 9, Line = false, Left = "Generated on :" + DateTime.Now }
                        FooterSettings = { FontName = "BroadWay", FontSize = 12, Line = false, Left = "A Life Long Promise." }
                    };

                    HtmlToPdfDocument pdf = new HtmlToPdfDocument()
                    {
                        GlobalSettings = globalSettings,
                        Objects = { objectSettings }
                    };

                    byte[] file = _converter.Convert(pdf);
                    return File(file, "application/pdf");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "No records found, cannot generate statement.");
                    return View("Index", annualContributionRequestDto);
                }
            }
            else
            {
                return View("Index", annualContributionRequestDto);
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

        public static string GetHTMLString(IEnumerable<AnnualContributionDto> esr, string fullname, DateTime dob, string gender, string idnumber, string year, string ssn, string ssr, DateTime MembershipDate, string addr1, string addr2, string addr3, string addr4, string city, string country)
        {
            var sb = new StringBuilder();


            StringBuilder personAddress = new StringBuilder();
            if (addr1 != null && addr1.Length != 0)
            {
                personAddress.AppendFormat(@"<br /><span class='span-normaltext'>{0}</span>", addr1.Trim().ToUpper());
            }
            if (addr2 != null && addr2.Length != 0)
            {
                personAddress.AppendFormat(@"<br /><span class='span-normaltext'>{0}</span>", addr2.Trim().ToUpper());
            }
            if (addr3 != null && addr3.Length != 0)
            {
                personAddress.AppendFormat(@"<br /><span class='span-normaltext'>{0}</span>", addr3.Trim().ToUpper());
            }
            if (city != null && city.Length != 0)
            {
                personAddress.AppendFormat(@"<br /><span class='span-normaltext'>{0}</span>", city.Trim().ToUpper());
            }

            sb.AppendFormat(@"<!DOCTYPE html>
                        <html xmlns='http://www.w3.org/1999/xhtml'>
                        <head>
                            <title>Contributions Statement </title>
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
                        </tr>", CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(Convert.ToInt32(trans.EmploymentPeriod.Substring(trans.EmploymentPeriod.Length - 2))) + "-" + trans.EmploymentPeriod.Remove(4), trans.SsrNumber, trans.TradeName, trans.Contributions);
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
        }
    }
}
