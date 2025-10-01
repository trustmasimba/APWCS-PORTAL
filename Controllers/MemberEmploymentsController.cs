using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Portal.AppClasses;
using Portal.Models;
using Portal.QRCodes.Services.Find;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class MemberEmploymentsController : Controller
    {

        private IConverter _converter;
        private IHttpContextAccessor _accessor;
        private readonly IGetQRCodeService _getQRCodeService;
        private readonly ApplicationSettings _applicationSettings;

        EmploymentResponseDto employmentResponse = new();
        SearchPersonRequestDto req = new();
        
        public MemberEmploymentsController(
            IConverter converter, 
            IHttpContextAccessor accessor, 
            IGetQRCodeService getQrCodeService, 
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _accessor = accessor;
            _converter = converter;
            _getQRCodeService = getQrCodeService;
            _applicationSettings = applicationSettingsOptions.Value;
        }    
        
        public async Task<IActionResult> IndexAsync()
        {
            try
            {
                // string ApiUrl = _applicationSettings["ApiUrl"];
                ViewData["error"] = "";
                var token = HttpContext.Session.GetString("access_token");
                if (token != null)
                {
                    var stream = token;
                    var handler = new JwtSecurityTokenHandler();
                    var jsonToken = handler.ReadToken(stream);
                    var tokenS = handler.ReadToken(stream) as JwtSecurityToken;
                    var ssnNumber = tokenS.Claims.First(claim => claim.Type == "ssnNumber").Value;

                     //ssnNumber = "5263453E";

                    string requestUrl = _applicationSettings.MemberApiUrl + "/api/v1/employments/" + ssnNumber;
                    using (var http = new HttpClient())
                    {
                        var response = await http.GetAsync(requestUrl);
                        var responseStr = await response.Content.ReadAsStringAsync();
                        employmentResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<EmploymentResponseDto>(responseStr);
                    }
                    if (employmentResponse.StatusCode == 200)
                    {
                        return View("Index", employmentResponse);
                    }
                    else
                    {
                        //ModelState.AddModelError(string.Empty, findpersonResponse.responseMessage);
                        return View("Index", employmentResponse);
                    }
                }
                else
                {
                    return View("Index", employmentResponse);
                }
            }
            catch (Exception)
            {
                return View("Index", employmentResponse);
            }

        }

              
        ////GetDescriptions getDescriptions = new GetDescriptions();
        //QrCodeGenerator qrCodeCreator = new QrCodeGenerator();
        public async Task<IActionResult> EmploymentStatementAsync()
        {
            // string ApiUrl = _applicationSettings["ApiUrl"];
            bool isOk = true;
            string imgurl = string.Empty;
            string callbackUrl = string.Empty;
             GetDescriptions getDescriptions = new GetDescriptions(_applicationSettings, _accessor);
            GetPersonResponseDto findpersonResponse = new GetPersonResponseDto();
            var token = HttpContext.Session.GetString("access_token");
            if (token != null)
            {
                var stream = token;
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(stream);
                var tokenS = handler.ReadToken(stream) as JwtSecurityToken;
                //var ssnNumber = tokenS.Claims.First(claim => claim.Type == "ssnNumber").Value;
                req.SsnNumber = tokenS.Claims.First(claim => claim.Type == "ssnNumber").Value;
                using (var http = new HttpClient())
                {
                    var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(req);
                    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                    var byteContent = new ByteArrayContent(buffer);
                    byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
                    var response = await http.PostAsync(_applicationSettings.MemberApiUrl + "/api/v1/persons/person", byteContent);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    findpersonResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<GetPersonResponseDto>(responseStr);
                }
                if (findpersonResponse.StatusCode == 200)
                {
                    
                }
                else
                {
                    isOk = false;
                }

                string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/employments/" + req.SsnNumber;
                using (var http = new HttpClient())
                {
                    var response = await http.GetAsync(requestUri);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    employmentResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<EmploymentResponseDto>(responseStr);
                }
                if (employmentResponse.StatusCode == 200)
                {
                    //List<Employmnt> emplnt = employmentResponse.Employments.ToList();
                }
                else
                {
                    isOk = false;
                }
            }
            else
            {
                isOk = false;
            }
            if (isOk == true)
            {

                string fullname = findpersonResponse.PersonDto.Surname + " " + findpersonResponse.PersonDto.FirstName;
                string dob = findpersonResponse.PersonDto.BirthDate.ToString("dd/MM/yyyy");
                string ssn = findpersonResponse.PersonDto.SsnNumber;
                string idno = findpersonResponse.PersonDto.IdNumber;
                Int64 bpn = findpersonResponse.PersonDto.BusinessPartnerNumber;
                string Addr1 = findpersonResponse.PersonDto.Address1;
                string Addr2 = findpersonResponse.PersonDto.Address2;
                string Addr3 = findpersonResponse.PersonDto.Address3;
                string Addr4 = findpersonResponse.PersonDto.Address4;
                string country = getDescriptions.GetDescription("Country", findpersonResponse.PersonDto.CountryCode);
                string town = getDescriptions.GetDescription("City", findpersonResponse.PersonDto.TownCode.ToString());
                string Addr = string.Concat(Addr1, ", ", Addr2, ", ", Addr3, ", ", Addr4, ", ", town, ", ", country);
                string generated = DateTime.Now.ToString("dddd, dd MMMM yyyy");

                List<Employmnt> emplnt = employmentResponse.Employments.ToList();

                //var callbackUrl = "http://10.10.15.150" + @Url.Action("Employees", "VerifyEmploymentHistory", new { BPNumber = BPNumber });

                //QRCodeGenerator _qrCode = new QRCodeGenerator();
                //QRCodeData _qrCodeData = _qrCode.CreateQrCode(callbackUrl, QRCodeGenerator.ECCLevel.Q);
                //QRCode qrCode = new QRCode(_qrCodeData);
                //Bitmap qrCodeImage = qrCode.GetGraphic(20);

                //string imgurl = String.Format("data:image/png;base64,{0}", Convert.ToBase64String(BitmapToBytesCode(qrCodeImage)));

                var globalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 20, Bottom = 20 },
                    DocumentTitle = "Employment History Statement PDF"
                };

                var objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = GetHTMLString(fullname, dob, ssn, idno, bpn, Addr, emplnt, "", generated),
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "ReportCSS", "EmployerBillEstimate.css") }
                    ,HeaderSettings = { FontName = "Courier New", FontSize = 9, Right = "Page [page] of [toPage]", Line = false },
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
               // Serilog.Log.Error($"Employment statement => Failed to generate employment certificate.");
                return View("EmploymentHist");
            }
        }


        public static string GetHTMLString(string fullname, string dob, string ssn, string idno, Int64 bpn, string Addr, List<Employmnt> emps, string img, string generated)
        {
            var sb = new StringBuilder();

            sb.AppendFormat(@"<!DOCTYPE html>
                        <html xmlns='http://www.w3.org/1999/xhtml'>
                        <head>
                            <title> Contributors Statement </title>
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

            foreach (var item in emps)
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
                             <td align='right'>
                                <span class='span-normaltext'>{4}</span>
                            </td>
                        </tr>", item.TradeName, item.SSRNumber, item.StartDate.ToString("dd/MM/yyyy"), item.EmploymentEndDate, item.EmploymentStatusDescription);

            }

            sb.AppendFormat(@"</table>                    
                        </body>
                        </html>", img, generated);
            return sb.ToString();
        }

    }
}
