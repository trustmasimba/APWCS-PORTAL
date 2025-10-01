using AutoMapper;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Portal.Claims.Dtos;
using Portal.Claims.Services.Find;
using Portal.Helpers;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Controllers
{
    [SessionCheck]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ClaimsController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IConverter _converter;
        private IHttpContextAccessor _httpContextAccessor;
        private readonly IFindClaimsService _findClaimsService;
        private readonly ApplicationSettings _applicationSettings;

        private ClaimStatusHistoryResponseDto _claimStatusHistoryResponseDto = new ClaimStatusHistoryResponseDto();
        private FindPensionerPaymentResponseDto _findPensionerPaymentResponseDto = new FindPensionerPaymentResponseDto();
        private FindPensionerPaymentResponseDto _findPensionerPaymentStatementResponseDto = new FindPensionerPaymentResponseDto();
        
        public ClaimsController(
            IMapper mapper, 
            IConverter converter, 
            IFindClaimsService findClaimsService,
            IHttpContextAccessor httpContextAccessor, 
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _mapper = mapper;
            _converter = converter;
            _findClaimsService = findClaimsService;
            _httpContextAccessor = httpContextAccessor;
            _applicationSettings = applicationSettingsOptions.Value;
        }
        
        public async Task<IActionResult> IndexAsync()
        {
            IEnumerable<ClaimsResponseDto> claimsResponseDtos;
            try
            {
                // string requestUrl = _configuration["ApiUrl"] + "/api/v1/claims/get-claims";
                string requestUrl = _applicationSettings.MemberApiUrl + "/api/v1/claims/get-claims";
                string token = HttpContext.Session.GetString("access_token");
                if (token != null)
                {
                    string stream = token;
                    JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                    SecurityToken jsonToken = handler.ReadToken(stream);
                    JwtSecurityToken tokens = handler.ReadToken(stream) as JwtSecurityToken;
                    ClaimRequestDto claimRequest = new()
                    {
                        PrincipalMemberBPN = long.Parse(tokens.Claims.First(claim => claim.Type == "businessPartnerNumber").Value),
                        BeneficiaryBPN = long.Parse(tokens.Claims.First(claim => claim.Type == "businessPartnerNumber").Value)
                    };

                    using var http = new HttpClient();
                    string myContent = Newtonsoft.Json.JsonConvert.SerializeObject(claimRequest);
                    byte[] buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                    ByteArrayContent byteContent = new(buffer);
                    byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
                    HttpResponseMessage response = await http.PostAsync(requestUrl, byteContent);
                    string responseStr = await response.Content.ReadAsStringAsync();
                    FindClaimResponseDto apiResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<FindClaimResponseDto>(responseStr);

                    if (apiResponse.StatusCode == 200) claimsResponseDtos = apiResponse.ClaimResponseDtos;
                    else claimsResponseDtos = null;
                } else claimsResponseDtos = null;
            }
            catch (Exception)
            {
                claimsResponseDtos = null;
            }
            ViewBag.Claims = claimsResponseDtos;
            return View("Index");
        }

        [HttpGet]
        public async Task<IActionResult> GetPensionerPaymentsAsync(long beneficiaryBpNumber, int claimSequence, string claimTypeCode)
        {
            using (HttpClient httpClient = new HttpClient())
            {
                PensionerPaymentRequestDto pensionerPaymentRequestDto = new PensionerPaymentRequestDto
                {
                    BeneficiaryBusinessPartnerNumber = beneficiaryBpNumber,
                    ClaimSequence = claimSequence,
                    ClaimTypeCode = claimTypeCode,
                    ToDate = null,
                    FromDate = null
                };

                string serializedObject = JsonConvert.SerializeObject(pensionerPaymentRequestDto);
                Byte[] buffer = Encoding.UTF8.GetBytes(serializedObject);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");
                var response = await httpClient
                    .PostAsync(_applicationSettings.MemberApiUrl + "/api/v1/pensioner-payments", byteContent);
                var responseStr = await response.Content.ReadAsStringAsync();
                _findPensionerPaymentResponseDto = JsonConvert.DeserializeObject<FindPensionerPaymentResponseDto>(responseStr);
            }
            return View("PensioneerPayments", _findPensionerPaymentResponseDto);
        }

        [HttpGet]
        public IActionResult GetStatementFilter(long beneficiaryBp, string claimTypeCode, int claimSequence, string beneficiarySsNumber,
            string beneficiaryFirstName, string beneficiarySurname, long principalMemberBpNumber, string principalMemberSsNumber,
            string principalMemberFirstName, string principalMemberSurname, string schemeType, string totalRate, 
            string pensionAmount, string statusDescription, DateTime dateReceived, DateTime effectiveDate, DateTime startDate,
            DateTime endDate, string regionName, DateTime lastPaymentDate, DateTime dateCaptured,
            string capturedBy, string officeName, string payeeSequence)
        {
            ClaimStatementViewModel claimStatementViewModel = new ClaimStatementViewModel
            {
                BeneficiaryBPNumber = beneficiaryBp,
                ClaimSequence = claimSequence,
                ClaimTypeCode = claimTypeCode,
                BeneficiarySSNumber = beneficiarySsNumber,
                BeneficiaryFirstName = beneficiaryFirstName,
                BeneficiarySurame = beneficiarySurname,
                PrincipalMemberBPNumber = principalMemberBpNumber,
                PrincipalMemberSSNumber = principalMemberSsNumber,
                PrincipalMemberFirstName = principalMemberFirstName,
                PrincipalMemberSurname = principalMemberSurname,
                SchemeType = schemeType,
                TotalRate = decimal.Parse(totalRate),
                PensionAmount = decimal.Parse(pensionAmount),
                StatusDescription = statusDescription,
                DateReceived = dateReceived,
                EffectiveDate= effectiveDate,
                StartDate = startDate,
                EndDate = endDate,
                RegionName = regionName,
                LastPaymentDate = lastPaymentDate,
                DateCaptured = dateCaptured,
                CapturedBy  = capturedBy,
                OfficeName = officeName,
                PayeeSequence = int.Parse(payeeSequence),
                FromDate = new DateTime(DateTime.Now.Year, 1, 1),
                ToDate = DateTime.Today
            };
            return PartialView("_StatementFilterModal", claimStatementViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> GetClaimStatusHistoryAsync(long principalMemberBpNumber, int claimSequence, string claimTypeCode)
        {
            // string ApiUrl = _configuration["ApiUrl"];
            using (HttpClient http = new HttpClient())
            {
                ClaimStatusHistoryRequestDto claimStatusHistoryRequestDto = new ClaimStatusHistoryRequestDto
                {
                    ClaimSequence = claimSequence,
                    ClaimTypeCode = claimTypeCode,
                    contributorBp = principalMemberBpNumber
                };
                
                var myContent = JsonConvert.SerializeObject(claimStatusHistoryRequestDto);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");
                var response = await http.PostAsync(_applicationSettings.MemberApiUrl + "/api/v1/claims/get-claimstatushistory", byteContent);
                var responseStr = await response.Content.ReadAsStringAsync();
                _claimStatusHistoryResponseDto = Newtonsoft.Json.JsonConvert.DeserializeObject<ClaimStatusHistoryResponseDto>(responseStr);
            }
            if (_claimStatusHistoryResponseDto.StatusCode == 200)
            {
                return PartialView("_ClaimDetails", _claimStatusHistoryResponseDto);
            }
            else
            {
                return PartialView("_ClaimDetails", _claimStatusHistoryResponseDto);
            }
        }

        private async Task<ClaimStatusHistoryResponseDto> GetClaimHistory(long PrincipalMemberBPNumber, int ClaimSequence, string ClaimTypeCode)
        {
            try {
                // string ApiUrl = _configuration["ApiUrl"];
                using var http = new HttpClient();
                ClaimStatusHistoryRequestDto req = new()
                {

                    contributorBp = PrincipalMemberBPNumber,
                    ClaimSequence = ClaimSequence,
                    ClaimTypeCode = ClaimTypeCode,

                };

                var myContent = JsonConvert.SerializeObject(req);
                var buffer = Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");
                var response = await http.PostAsync(_applicationSettings.MemberApiUrl + "/api/v1/claims/get-claimstatushistory", byteContent);
                var responseStr = await response.Content.ReadAsStringAsync();
                _claimStatusHistoryResponseDto = JsonConvert.DeserializeObject<ClaimStatusHistoryResponseDto>(responseStr);
            }
            catch (Exception)
            {
            }
            return _claimStatusHistoryResponseDto;  
        }

        [HttpPost]
        public async Task<IActionResult> GetClaimStatusandPaymentsHistoryAsync(long principalMemberBpNumber, int claimSequence, string claimTypeCode, long beneficiaryBpNumber)
        {
            ClaimsAndPaymentsResponseDto claimsAndPaymentsResponseDto =  new()
            {
                ClaimStatusHistoryResponseObj = await GetClaimHistory(principalMemberBpNumber, claimSequence, claimTypeCode),
                FindPensionerPaymentResponseObj = await GetClaimPayments(beneficiaryBpNumber, claimSequence, claimTypeCode)
            };

            return PartialView("_ClaimDetails", claimsAndPaymentsResponseDto);
        }

        private async Task<FindPensionerPaymentResponseDto> GetClaimPayments(long beneficiaryBpNumber, int claimSequence, string claimTypeCode)
        {
            try
            {
                // string ApiUrl = _configuration["ApiUrl"];
                using HttpClient http = new HttpClient();
                PensionerPaymentRequestDto pensionerPaymentRequestDto = new PensionerPaymentRequestDto
                {
                    ToDate = null,
                    FromDate = null,
                    ClaimSequence = claimSequence,
                    ClaimTypeCode = claimTypeCode,
                    BeneficiaryBusinessPartnerNumber = beneficiaryBpNumber
                };
                var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(pensionerPaymentRequestDto);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
                var response = await http.PostAsync(_applicationSettings.MemberApiUrl + "/api/v1/pensioner-payments", byteContent);
                var responseStr = await response.Content.ReadAsStringAsync();
                _findPensionerPaymentResponseDto = Newtonsoft.Json.JsonConvert.DeserializeObject<FindPensionerPaymentResponseDto>(responseStr);
            }
            catch (Exception)
            {
            }
            return _findPensionerPaymentResponseDto;
        }


        [HttpGet]
        public async Task<IActionResult> GetLifeCertificateAsync()
        {
            LifeCertificateStatusResponse lifeCertificateStatusResponse = new LifeCertificateStatusResponse();
            try
            {

                // string ApiUrl = _configuration["ApiUrl"];
                ViewData["ErrorMessage"] = "";
                var token = HttpContext.Session.GetString("access_token");
                if (token != null)
                {
                    string stream = token;
                    JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                    SecurityToken jsonToken = handler.ReadToken(stream);
                    JwtSecurityToken tokens = handler.ReadToken(stream) as JwtSecurityToken;
                    var businessPertnerNumber = long.Parse(tokens.Claims.First(claim => claim.Type == "businessPartnerNumber").Value);
                    //var ssnNumber = tokenS.Claims.First(claim => claim.Type == "ssnNumber").Value;
                    ////var ssnNumber = "3449188D";

                    string requestUrl = _applicationSettings.MemberApiUrl + "/api/v1/lifecertificate/get-statuses/" + businessPertnerNumber;
                    using (var http = new HttpClient())
                    {
                        var response = await http.GetAsync(requestUrl);
                        var responseStr = await response.Content.ReadAsStringAsync();
                        lifeCertificateStatusResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<LifeCertificateStatusResponse>(responseStr);
                    }
                    if (lifeCertificateStatusResponse.StatusCode == 200)
                    {
                        return View("LifeCertificate", lifeCertificateStatusResponse);

                    }
                    else
                    {
                        return View("LifeCertificate", lifeCertificateStatusResponse);
                    }
                }
                else
                {
                    return View("LifeCertificate", lifeCertificateStatusResponse);
                }
            }
            catch (Exception)
            {
                return View("LifeCertificate", lifeCertificateStatusResponse);
            }
        }



        [HttpPost]
    public async Task<IActionResult> GetPensionerPaymentStatementAsync(ClaimStatementViewModel claimHdr)
    {
            PensionerPaymentRequestDto req = new PensionerPaymentRequestDto
            {
                BeneficiaryBusinessPartnerNumber = claimHdr.BeneficiaryBPNumber,
                ClaimSequence = claimHdr.ClaimSequence,
               ClaimTypeCode = claimHdr.ClaimTypeCode,
               FromDate = claimHdr.FromDate,
               ToDate = claimHdr.ToDate
            };

           
            // string ApiUrl = _configuration["ApiUrl"];
            var token = HttpContext.Session.GetString("access_token");
            
            using (var http = new HttpClient())
            {
              
               var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(req);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
                var response = await http.PostAsync(_applicationSettings.MemberApiUrl + "/api/v1/pensioner-payments", byteContent);
                var responseStr = await response.Content.ReadAsStringAsync();
                _findPensionerPaymentStatementResponseDto = Newtonsoft.Json.JsonConvert.DeserializeObject<FindPensionerPaymentResponseDto>(responseStr);
            }
            if (_findPensionerPaymentStatementResponseDto.statusCode == 200)
            {
                var globalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 18 },
                    DocumentTitle = "Pensioner Payments Statement"
                };

                var objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = GetHTMLString(_findPensionerPaymentStatementResponseDto.PensionerPaymentResponseDtos, claimHdr),
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "ReportCSS", "EmployeeStatement.css") },
                    //HeaderSettings = { FontName = "Courier New", FontSize = 9, Right = ".", Line = false },
                    HeaderSettings = { FontName = "Courier New", FontSize = 9, Line = false },
                    //FooterSettings = { FontName = "BroadWay", FontSize = 12, Line = false, Left = "A Life Long Promise." }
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
                ModelState.AddModelError(string.Empty, "No records found, cannot generate statement.");
                return View("PensionerStatement", req);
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

  
    public static string GetHTMLString(IEnumerable<PensionerPaymentResponseDto> pensionerPaymentResponseDtos, ClaimStatementViewModel claimHdr)
    {
        var sb = new StringBuilder();
        sb.Append(@"                        <html xmlns='http://www.w3.org/1999/xhtml'>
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
                            <span class='hcenter'><strong>Pensioner Payment Statement</strong></span><br />

                            </header>");

            sb.AppendFormat(@"
</table><br><br>
<table align='center' border='0'  width='1100' style='border - collapse: collapse;'>
  <tr >
    <td><span class='span-normaltext'><strong>Pension Payments Details</span></td>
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
    <td><span class='span-normaltext'><strong>Principal Member Name:</strong></span></td>
    <td><span class='span-normaltext'>{0} {1}</span></td>
    <td><span class='span-normaltext'><strong>Principal Member BP #:</strong></span></td>
    <td align='right'><span class='span-normaltext'>{2}</span></td>
  </tr><br><br>
  <tr>
    <td><span class='span-normaltext'><strong>Beneficiary Name:</strong></span></td>
    <td><span class='span-normaltext'>{3} {4} </span></td>
    <td><span class='span-normaltext'><strong>Beneficiary BP #:</strong></span></td>
    <td align='right'><span class='span-normaltext'>{5}</span></td>
  </tr>
  <tr>
    <td><span class='span-normaltext'><strong>Start Date:</strong></span></td>
    <td><span class='span-normaltext'>{6}</font></td>
    
  </tr>
</table>
</p>
<br />

<table align='center' border='0'  width='1100' style='border-collapse: collapse;'>
  <tr bgcolor='#03787C'>
    <td></td>
  </tr>
  
</table>", claimHdr.PrincipalMemberSurname, claimHdr.PrincipalMemberFirstName, claimHdr.PrincipalMemberBPNumber, claimHdr.BeneficiaryFirstName, claimHdr.BeneficiarySurame, claimHdr.BeneficiaryBPNumber, claimHdr.StartDate.ToShortDateString());

        sb.Append(@"
                <table align='center' border='0.5'  width='1100'  cellpadding='5px' cellspacing='0' style='border-collapse: collapse;'>
                       <tr bgcolor='#d0f6f7'>
                           <td>
                               <span class='span-normaltext'><strong>Payment Date</strong></span>
                           </td>
                           
                           <td>
                              <span class='span-normaltext'><strong>Bank</strong></span>
                           </td>
                          
                            <td>
                              <span class='span-normaltext'><strong>Account Number</strong></span>
                           </td>
 <td>
                              <span class='span-normaltext'><strong>Payment Type</strong></span>
                           </td>
                           <td>
                             <span class='span-normaltext'><strong>Amount(ZWL$)</strong></span>
                           </td>
                    </tr>"
        );

        foreach (var trans in pensionerPaymentResponseDtos)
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
                            <td>
                                <span class='span-normaltext'>{3}</span>
                            </td>
                             <td align='right>
                                <span class='span-normaltext'>{4}</span>
                            </td>
                                                       
                        </tr>", trans.PaymentDate.ToShortDateString(), trans.BankName, trans.AccountNumber,trans.RateSubType,trans.PayableAmount);

        }



            sb.AppendFormat(@"</table> <br /><p class='span-normaltext'><strong>Logon to the NSSA self-service portal,<font color ='#037C8E'>https://selfservice.nssa.org.zw</font>  to:</strong></p>
     <li class='span-normaltext'><i>Check the maximum monthly contribution rate.</i></li>
    <li class='span-normaltext'><i>Access your contribution statement.</i></li>
    <li class='span-normaltext'><i>Verify and update your details.</i></li>
    <p class='span-normaltext'>For more information on NSSA services and benefits visit our website <font color='#037C8E'> www.nssa.org.zw</font> or contact us on the following:</p>
    <p class='span-normaltext'>Telephone: +2638677000455</p>
    <p class='span-normaltext'> Email: <font color='#037C8E'>info@nssa.org.zw</font></p>

                        </body>
                        </html>");

            return sb.ToString();
    }
}
}

   