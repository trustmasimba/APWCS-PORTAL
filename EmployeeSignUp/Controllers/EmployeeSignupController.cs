using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.AppClasses;
using Portal.Models;
using Portal.QRCodes.Services.Find;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.EmployeeSignUp.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class EmployeeSignupController : Controller
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly IGetQRCodeService _getQRCodeService;
        private readonly SearchEmployeeRequestDto _searchEmployeeRequestDto = new();
        private readonly IHttpContextAccessor _accessor;

        private IConverter _converter;
        private SearchEmployeeResponseDto _searchEmployeeResponseDto = new();
        private readonly CertificateKeys certificateKey = new();

        private readonly IdNumber id = new();

        private ResponseDto _responseDto = new();
        private readonly TokenResendRequestDto tokenRequest = new();

        public EmployeeSignupController(IConverter converter,
            IHttpContextAccessor accessor,
            IOptions<ApplicationSettings> applicationSettingsOptions,
            IGetQRCodeService getQRCodeService)
        {
            _accessor = accessor;
            _converter = converter;
            _applicationSettings = applicationSettingsOptions.Value;
            _getQRCodeService = getQRCodeService;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Index()
        {
            ViewBag.identityTypes = new SelectList(GetIdTypes(), "Value", "Text");
            return View();
        }
        
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult SignOut()
        {
            HttpContext.Session.Remove("access_token");
            HttpContext.Session.Remove("expires_in");
            return RedirectToAction("Login");
        }

        public IActionResult FindPerson()
        {
            List<SelectListItem> idTypes = new();
            idTypes.Add(new SelectListItem { Value = "NID", Text = "Zimbabwe Identity Number" });
            ViewBag.identityTypes = new SelectList(idTypes, "Value", "Text");
            return View();
        }

        private string HashEmail(string email)
        {
            try
            {
                if (email == null || email.Length == 0) return "--";

                if (email.Length < 5)
                {
                    string[] emailArray = email.Split("@");
                    return string.Concat(emailArray[0].Substring(0, 1), "*", "@", emailArray[1]);
                }
                else
                {
                    string[] emailArray = email.Split("@");
                    return string.Concat(emailArray[0].Substring(0, 3), "****", "@", emailArray[1]);
                }
            }
            catch (Exception)
            {
                return "--";
            }
        }


        [HttpPost]
        public async Task<IActionResult> GetPersonDetailsAsync(PersonSearch personSearch)
        {
            try
            {
                //IDNumber id = new IDNumber();
                //if (id.IsValidIdNumber(personSearch.searchText) != true && personSearch.criteria.Equals("NID") == true)
                //{
                //    ModelState.AddModelError("", "Invalid IdNumber format.");
                //}

                // string ApiUrl = _applicationSettingsOptions["ApiUrl"];
                if (ModelState.IsValid)
                {
                    ViewBag.SignUpResult = string.Empty;
                    _searchEmployeeRequestDto.SsnNumber = string.Empty;
                    _searchEmployeeRequestDto.BpNumber = string.Empty;
                    _searchEmployeeRequestDto.IdNumber = string.Empty;
                    _searchEmployeeRequestDto.ForeignIdNumber = string.Empty;

                    if (personSearch.criteria.Equals("SSN"))
                        _searchEmployeeRequestDto.SsnNumber = personSearch.searchText.Replace(" ", "");
                    if (personSearch.criteria.Equals("BPN"))
                        _searchEmployeeRequestDto.BpNumber = personSearch.searchText.Replace(" ", "");
                    if (personSearch.criteria.Equals("NID"))
                        _searchEmployeeRequestDto.IdNumber =
                            id.FormatedIdNumber(personSearch.searchText.Replace(" ", ""));
                    if (personSearch.criteria.Equals("FID"))
                        _searchEmployeeRequestDto.ForeignIdNumber = personSearch.searchText.Replace(" ", "");

                    using (HttpClient http = new())
                    {
                        string myContent = JsonConvert.SerializeObject(_searchEmployeeRequestDto);
                        byte[] buffer = Encoding.UTF8.GetBytes(myContent);
                        ByteArrayContent byteContent = new(buffer);
                        byteContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");

                        string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/employees";

                        HttpResponseMessage response = await http.PostAsync(requestUri, byteContent);
                        string responseStr = await response.Content.ReadAsStringAsync();
                        _searchEmployeeResponseDto =
                            JsonConvert.DeserializeObject<SearchEmployeeResponseDto>(responseStr);
                    }

                    if (_searchEmployeeResponseDto == null)
                    {
                        ModelState.AddModelError(string.Empty, "Person details not found!!");
                        ViewBag.identityTypes = new SelectList(GetIdTypes(), "Value", "Text");
                        return View("FindPerson", personSearch);
                    }

                    if (_searchEmployeeResponseDto.MobilePhone.Length > 8)
                        _searchEmployeeResponseDto.HashedMobilePhone = string.Concat(
                            _searchEmployeeResponseDto.MobilePhone.Substring(0, 3), "****",
                            _searchEmployeeResponseDto.MobilePhone.Substring(7));
                    //if (searchEmployeeResponseDto.EmailAddress.Length < 1) searchEmployeeResponseDto.EmailAddress = "--";
                    _searchEmployeeResponseDto.EmailAddress = HashEmail(_searchEmployeeResponseDto.EmailAddress);
                    return View("PersonDetails", _searchEmployeeResponseDto);
                }

                List<SelectListItem> idTypes = new();
                idTypes.Add(new SelectListItem { Value = "NID", Text = "Zimbabwe Identity Number" });
                ViewBag.identityTypes = new SelectList(idTypes, "Value", "Text");
                return View("FindPerson", personSearch);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.identityTypes = new SelectList(GetIdTypes(), "Value", "Text");
                return View("FindPerson", personSearch);
            }
        }
        
        private static MySSNResponseDto GetNotFoundObject(string idNumber)
        {
            return new MySSNResponseDto
            {
                mySSNDto = null,
                StatusCode = StatusCodes.Status404NotFound,
                ResponseMessage = $"No dependants were found for ID Number {idNumber}"
            };
        }


        public List<SelectListItem> GetIdTypes()
        {
            List<SelectListItem> idTypes = new();
            idTypes.Add(new SelectListItem { Value = "SSN", Text = "Social Security Number" });
            idTypes.Add(new SelectListItem { Value = "BPN", Text = "Business Partner number" });
            idTypes.Add(new SelectListItem { Value = "NID", Text = "Zimbabwe Identity Number" });
            idTypes.Add(new SelectListItem { Value = "FID", Text = "Foreign Identity Number" });
            return idTypes;
        }

        [HttpPost]
        public async Task<IActionResult> GetEmployeeDetailsAsync(PersonSearch personSearch)
        {
            try
            {
                string captchaCode = certificateKey.GenerateKey()[..6];
                ViewData["captcha"] = _getQRCodeService.Captcha(captchaCode);
                
                if (ModelState.IsValid)
                {
                    ViewBag.SignUpResult = string.Empty;
                    _searchEmployeeRequestDto.BpNumber = string.Empty;
                    _searchEmployeeRequestDto.IdNumber = string.Empty;
                    _searchEmployeeRequestDto.SsnNumber = string.Empty;
                    _searchEmployeeRequestDto.ForeignIdNumber = string.Empty;

                    if (personSearch.criteria.Equals("SSN"))
                        _searchEmployeeRequestDto.SsnNumber = personSearch.searchText.Replace(" ", "");
                    if (personSearch.criteria.Equals("BPN"))
                        _searchEmployeeRequestDto.BpNumber = personSearch.searchText.Replace(" ", "");
                    if (personSearch.criteria.Equals("NID"))
                        _searchEmployeeRequestDto.IdNumber =
                            id.FormatedIdNumber(personSearch.searchText.Replace(" ", ""));
                    if (personSearch.criteria.Equals("FID"))
                        _searchEmployeeRequestDto.ForeignIdNumber = personSearch.searchText.Replace(" ", "");

                    HttpClientHandler clientHandler = new();
                    clientHandler.ServerCertificateCustomValidationCallback =
                        (sender, cert, chain, sslPolicyErrors) => true;

                    using (HttpClient httpClient = new(clientHandler))
                    {
                        string serializedEmployeeObject = JsonConvert.SerializeObject(_searchEmployeeRequestDto);

                        byte[] serializedEmployeeObjectBytes = Encoding.UTF8.GetBytes(serializedEmployeeObject);
                        ByteArrayContent byteArrayContent = new(serializedEmployeeObjectBytes);
                        byteArrayContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");
                        
                        string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/employees";
                        
                        HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(requestUri, byteArrayContent);

                        if (httpResponseMessage.StatusCode != HttpStatusCode.OK)
                        {
                            string errorMessage = "Error occurred whilst searching for an employee with " 
                                                  + personSearch.criteria + " " + personSearch.searchText;
                            ModelState.AddModelError(string.Empty, errorMessage);
                            ViewBag.identityTypes = new SelectList(GetIdTypes(), "Value", "Text");
                            return View("Index", personSearch);
                        }
                        
                        string responseString = await httpResponseMessage.Content.ReadAsStringAsync();

                        _searchEmployeeResponseDto =
                            JsonConvert.DeserializeObject<SearchEmployeeResponseDto>(responseString);

                        if (_searchEmployeeResponseDto == null)
                        {
                            ModelState.AddModelError(string.Empty, "Person details not found!!");
                            ViewBag.identityTypes = new SelectList(GetIdTypes(), "Value", "Text");
                            return View("Index", personSearch);
                        }

                        _searchEmployeeResponseDto.Password = captchaCode;
                        if (_searchEmployeeResponseDto.MobilePhone.Replace(" ", "").Length < 10)
                        {
                            _searchEmployeeResponseDto.MobilePhone =
                                _searchEmployeeResponseDto.MobilePhone.Replace(" ", "");
                            _searchEmployeeResponseDto.HashedMobilePhone =
                                _searchEmployeeResponseDto.MobilePhone.Replace(" ", "");
                            ViewBag.SignUpResult =
                                "Mobile number is required for registration, please contact your employer or visit" +
                                " any NSSA office to update your details.";
                        }
                        else
                        {
                            _searchEmployeeResponseDto.HashedMobilePhone = string.Concat(
                                _searchEmployeeResponseDto.MobilePhone.Replace(" ", "").Substring(0, 3), "****",
                                _searchEmployeeResponseDto.MobilePhone.Replace(" ", "").Substring(7));
                        }

                        ViewData["captchaCode"] = captchaCode;
                        return View("SignUp", _searchEmployeeResponseDto);
                    }
                }

                ViewBag.identityTypes = new SelectList(GetIdTypes(), "Value", "Text");
                return View("Index", personSearch);
            }
            catch (Exception exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                ViewBag.identityTypes = new SelectList(GetIdTypes(), "Value", "Text");
                return View("Index", personSearch);
            }
        }
        
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployeeUserAsync(SearchEmployeeResponseDto searchEmployeeResponseDto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    RegisterViewModel registerViewModel = new ()
                    {
                        Username = NullToString(searchEmployeeResponseDto.EmailAddress).Equals("") 
                            ? searchEmployeeResponseDto.SsnNumber 
                            : searchEmployeeResponseDto.EmailAddress,
                        LastName = searchEmployeeResponseDto.Surname,
                        IdNumber = searchEmployeeResponseDto.IdNumber,
                        SsnNumber = searchEmployeeResponseDto.SsnNumber,
                        FirstName = searchEmployeeResponseDto.FirstName,
                        PhoneNumber = searchEmployeeResponseDto.MobilePhone,
                        Email = searchEmployeeResponseDto.EmailAddress ?? string.Empty,
                        BusinessPartnerNumber = searchEmployeeResponseDto.BusinessPartnerNumber,
                        MachineName = _accessor.HttpContext!.Connection.RemoteIpAddress!.ToString()
                    };

                    using (HttpClient httpClient = new())
                    {
                        string registerViewModelString = JsonConvert.SerializeObject(registerViewModel);
                        byte[] registerViewModelBytes = Encoding.UTF8.GetBytes(registerViewModelString);
                        ByteArrayContent registerViewModelArrayContent = new (registerViewModelBytes);
                        registerViewModelArrayContent.Headers.ContentType =
                            new MediaTypeWithQualityHeaderValue("application/json");

                        string requestUri = 
                            _applicationSettings.AuthorizationServerUrl + "/api/v1/rest-accounts/register";
                        
                        HttpResponseMessage httpResponseMessage =
                            await httpClient.PostAsync(requestUri, registerViewModelArrayContent);
                        
                        string responseData = await httpResponseMessage.Content.ReadAsStringAsync();
                        _responseDto = JsonConvert.DeserializeObject<ResponseDto>(responseData);
                    }

                    if (_responseDto.StatusCode is 200 or 201)
                    {
                        return View("RegistrationConfirmations");
                    }

                    string captchaCode = certificateKey.GenerateKey()[..6];
                    ViewData["captcha"] = _getQRCodeService.Captcha(captchaCode);
                    ViewData["captchaCode"] = captchaCode;
                    ModelState.AddModelError(string.Empty, _responseDto.ResponseMessage);
                    return View("SignUp", searchEmployeeResponseDto);
                }
                else
                {
                    string captchaCode = certificateKey.GenerateKey()[..6];
                    ViewData["captcha"] = _getQRCodeService.Captcha(captchaCode);
                    ViewData["captchaCode"] = captchaCode;
                    return View("SignUp", searchEmployeeResponseDto);
                }
            }
            catch (Exception exception)
            {
                string captchaCode = certificateKey.GenerateKey()[..6];
                ViewData["captcha"] = _getQRCodeService.Captcha(captchaCode);
                ViewData["captchaCode"] = captchaCode;
                ModelState.AddModelError(string.Empty, exception.Message);
                return View("SignUp", searchEmployeeResponseDto);
            }
        }

        public IActionResult PrivacyStatement()
        {
            return View();
        }


        public IActionResult ResetPassword()
        {
            return View();
        }

        public async Task<IActionResult> ResetPasswordConfirmationAsync(ResetUser resetUser)
        {
            try
            {
                tokenRequest.Username = resetUser.Username;
                tokenRequest.MachineName = _accessor.HttpContext!.Connection.RemoteIpAddress!.ToString();

                if (ModelState.IsValid)
                {
                    using (HttpClient httpClient = new())
                    {
                        string myContent = JsonConvert.SerializeObject(tokenRequest);
                        byte[] buffer = Encoding.UTF8.GetBytes(myContent);
                        ByteArrayContent byteArrayContent = new(buffer);
                        byteArrayContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");
                        
                        string requestUri =
                            _applicationSettings.AuthorizationServerUrl + "/api/v1/rest-accounts/resend-token";
                        
                        HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(requestUri, byteArrayContent);
                        string responseString = await httpResponseMessage.Content.ReadAsStringAsync();
                        _responseDto = JsonConvert.DeserializeObject<ResponseDto>(responseString);
                    }

                    if (_responseDto.StatusCode == 200 || _responseDto.StatusCode == 201)
                        return View("ResetPasswordConfirmation");

                    ModelState.AddModelError(string.Empty, _responseDto.ResponseMessage);
                    return View("ResetPassword", resetUser);
                }

                return View("ResetPassword", resetUser);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("ResetPassword", resetUser);
            }
        }

        public string NullToString(string Value)
        {
            return Value ?? "";
        }
    }
}