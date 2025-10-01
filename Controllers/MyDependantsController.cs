using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using AutoMapper;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using Portal.AppClasses;
using Portal.Helpers;
using Portal.Models;
using Portal.EmployeeSignIn.Services.Find;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [SessionCheck]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class MyDependantsController : Controller
    {
        private readonly IMapper _mapper;
        private readonly ApplicationSettings _applicationSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IGetLoggedOnMemberUserService _getLoggedOnMemberUserService;
        
        private ResponseDto _responseDto = new ResponseDto();
        private readonly IdNumber _idNumber = new IdNumber();
        private GetPersonResponseDto _personResponse = new GetPersonResponseDto();
        private readonly SearchPersonRequestDto _searchPersonRequestDto = new SearchPersonRequestDto();
        private static List<DependantDocumentDto> _dependantDocumentDtos = new List<DependantDocumentDto>();
        
        public MyDependantsController(
            IMapper mapper, 
            IHttpContextAccessor httpContextAccessor, 
            IOptions<ApplicationSettings> applicationSettingsOptions,
            IGetLoggedOnMemberUserService getLoggedOnMemberUserService)
        {
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _applicationSettings = applicationSettingsOptions.Value;
            _getLoggedOnMemberUserService = getLoggedOnMemberUserService;
        }
        
        public async Task<IActionResult> IndexAsync()
        {
            DependantResponseDto dependantResponseDto = new DependantResponseDto();
            try
            {
                // string ApiUrl = _configuration["ApiUrl"];
                ViewData["ErrorMessage"] = "";
                var token = HttpContext.Session.GetString("access_token");
                if (token != null)
                {
                    var stream = token;
                    var handler = new JwtSecurityTokenHandler();
                    var jsonToken = handler.ReadToken(stream);
                    var tokenS = handler.ReadToken(stream) as JwtSecurityToken;
                    var ssnNumber = tokenS.Claims.First(claim => claim.Type == "ssnNumber").Value;
                    //var ssnNumber = "3449188D";

                    string requestUrl = _applicationSettings.MemberApiUrl + "/api/v1/dependants/" + ssnNumber;
                    using (var http = new HttpClient())
                    {
                        var response = await http.GetAsync(requestUrl);
                        var responseStr = await response.Content.ReadAsStringAsync();
                        dependantResponseDto = Newtonsoft.Json.JsonConvert.DeserializeObject<DependantResponseDto>(responseStr);
                    }
                    if (dependantResponseDto.statusCode == 200)
                    {
                        return View("Index", dependantResponseDto);

                    }
                    else
                    {
                        return View("Index", dependantResponseDto);
                    }
                }
                else
                {
                    return View("Index", "Dashboard");
                }
            }
            catch (Exception)
            {
                return View("Index", "Dashboard");
            }
        }

        public List<SelectListItem> GetIdIdTypes()
        {
            List<SelectListItem> idTypes = new List<SelectListItem>();
            idTypes.Add(new SelectListItem { Value = "SSN", Text = "Social Security Number" });
            idTypes.Add(new SelectListItem { Value = "BPN", Text = "Business Partner number" });
            idTypes.Add(new SelectListItem { Value = "NID", Text = "Zimbabwe Identity Number" });
            idTypes.Add(new SelectListItem { Value = "FID", Text = "Foreign Identity Number" });
            return idTypes;
        }
        public IActionResult DependantLookup()
        {
            ViewBag.identityTypes = new SelectList(GetIdIdTypes(), "Value", "Text");
            return View();
        }


        public IActionResult DependantResponse()
        {
            //ViewBag.identityTypes = new SelectList(GetIdTypes(), "Value", "Text");
            return View();
        }

        public async Task<IActionResult> FindDependantAsync(PersonSearch searchPerson)
        {
            try
            {
                // string ApiUrl = _configuration["ApiUrl"];
                LookUpListApi lookUp = new LookUpListApi(_httpContextAccessor, _applicationSettings);
                GetDescriptions getDescriptions = new GetDescriptions(_applicationSettings, _httpContextAccessor);
                var token = HttpContext.Session.GetString("access_token");
                _searchPersonRequestDto.SsnNumber = string.Empty;
                _searchPersonRequestDto.BusinessPartnerNumber = string.Empty;
                _searchPersonRequestDto.IdNumber = string.Empty;

                if (token != null)
                {
                    _searchPersonRequestDto.SsnNumber = string.Empty;
                    _searchPersonRequestDto.BusinessPartnerNumber = string.Empty;
                    _searchPersonRequestDto.IdNumber = string.Empty;

                    if (searchPerson.criteria.Equals("SSN")) _searchPersonRequestDto.SsnNumber = searchPerson.searchText;
                    if (searchPerson.criteria.Equals("BPN")) _searchPersonRequestDto.BusinessPartnerNumber = searchPerson.searchText;
                    if (searchPerson.criteria.Equals("NID")) _searchPersonRequestDto.IdNumber = _idNumber.FormatedIdNumber(searchPerson.searchText);

                    using (var http = new HttpClient())
                    {
                        var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(_searchPersonRequestDto);
                        var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                        var byteContent = new ByteArrayContent(buffer);
                        byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
                        var response = await http.PostAsync(_applicationSettings.MemberApiUrl + "/api/v1/persons/person", byteContent);
                        var responseStr = await response.Content.ReadAsStringAsync();
                        _personResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<GetPersonResponseDto>(responseStr);
                    }
                    if (_personResponse.StatusCode == 200)
                    {
                        //string hj = findpersonResponse.findPersonIdAddress.Title.Trim();
                        //person.SsnNumber = personResponse.PersonResponseDto.SsnNumber;
                        //person.BusinessPartnerNumber = personResponse.PersonResponseDto.BusinessPartnerNumber;
                        //person.EmployerBusinessPartnerNumber = 0;
                        //person.Title = personResponse.PersonResponseDto.Title;
                        //person.FirstName = personResponse.PersonResponseDto.FirstName;
                        //person.Surname = personResponse.PersonResponseDto.Surname;
                        //person.OtherName = personResponse.PersonResponseDto.OtherName;
                        //person.Sex = personResponse.PersonResponseDto.Sex;
                        _personResponse.PersonDto.CreationSource = "PORTAL";
                        //person.BirthDate = personResponse.PersonResponseDto.BirthDate;
                        _personResponse.PersonDto.DeathDate = new DateTime(9999, 12, 31);
                        //person.MaritalStatusCode = personResponse.PersonResponseDto.MaritalStatusCode;
                        //person.NationalityCode = personResponse.PersonResponseDto.NationalityCode;
                        //person.CitizenshipCode = personResponse.PersonResponseDto.CitizenshipCode;
                        _personResponse.PersonDto.BirthDateComment = null;
                        _personResponse.PersonDto.EmploymentDateComment = "";
                        //person.TypeOfPerson = personResponse.PersonResponseDto.TypeOfPerson;
                        _personResponse.PersonDto.FromDate = new DateTime(1753, 01, 01);
                        _personResponse.PersonDto.ToDate = new DateTime(9999, 12, 31);
                        _personResponse.PersonDto.AddressValidFromDate = System.DateTime.Today;
                        _personResponse.PersonDto.AddressValidToDate = new DateTime(9999, 12, 31);
                        _personResponse.PersonDto.EmploymentType = 0;
                        _personResponse.PersonDto.WorksNumber = "";
                        _personResponse.PersonDto.Ministry = "";
                        _personResponse.PersonDto.Occupation = "";
                        _personResponse.PersonDto.NatureOfEmployment = 0;
                        _personResponse.PersonDto.StatusOfEmployment = 0;
                        _personResponse.PersonDto.Suffix = "";
                        _personResponse.PersonDto.SalaryOnCommencement = 0;
                        _personResponse.PersonDto.WorkStation = "";
                        //person.Address1 = personResponse.PersonResponseDto.Address1;
                        //person.Address2 = personResponse.PersonResponseDto.Address2;
                        //person.Address3 = personResponse.PersonResponseDto.Address3;
                        //person.Address4 = personResponse.PersonResponseDto.Address4;
                        //person.TownCode = personResponse.PersonResponseDto.TownCode;
                        //person.RegionCode = personResponse.PersonResponseDto.RegionCode;
                        //person.CountryCode = personResponse.PersonResponseDto.CountryCode;
                        //person.PostalAddress1 = personResponse.PersonResponseDto.PostalAddress1;
                        //person.PostalAddress2 = personResponse.PersonResponseDto.PostalAddress2;
                        //person.PostalAddress3 = personResponse.PersonResponseDto.PostalAddress3;
                        //person.PostalAddress4 = personResponse.PersonResponseDto.PostalAddress4;
                        //person.PostalTownCode = personResponse.PersonResponseDto.TownCode;
                        //person.PostalRegionCode = personResponse.PersonResponseDto.PostalRegionCode;
                        //person.PostalCountryCode = personResponse.PersonResponseDto.PostalCountryCode;
                        _personResponse.PersonDto.ZoneCode = string.Empty;
                        //person.MobilePhone = personResponse.PersonResponseDto.MobilePhone;
                        _personResponse.PersonDto.Website = string.Empty;
                        //person.TelephoneNumber = personResponse.PersonResponseDto.TelephoneNumber;
                        //person.EmailAddress = personResponse.PersonResponseDto.EmailAddress;
                        if (_personResponse.PersonDto.NationalityCode == 1)
                        {
                            _personResponse.PersonDto.IdType = "NID";
                        }
                        else
                        {
                            _personResponse.PersonDto.IdType = "FID";
                        }
                        //person.IdNumber = personResponse.PersonResponseDto.IdNumber;
                        //person.BirthCertificateNumber = personResponse.PersonResponseDto.BirthCertificateNumber;
                        //person.PassportNumber = personResponse.PersonResponseDto.PassportNumber;
                        //person.DriversLicenceNumber = personResponse.PersonResponseDto.DriversLicenceNumber;
                        _personResponse.PersonDto.IdsValidFromDate = System.DateTime.Now;
                        _personResponse.PersonDto.IdsValidToDate = new DateTime(9999, 12, 31);
                        _personResponse.PersonDto.Username = "";
                        _personResponse.PersonDto.UserId = "";
                        RelationshipDto relation = new RelationshipDto();
                        _personResponse.PersonDto.RelationshipDto = relation;
                        _personResponse.PersonDto.RelationshipDto.UserId = 0;
                        _personResponse.PersonDto.RelationshipDto.CreationSource = "PORTAL";
                        _personResponse.PersonDto.RelationshipDto.EducationToDate = null;
                        _personResponse.PersonDto.RelationshipDto.EducationIndicator = null;
                        _personResponse.PersonDto.RelationshipDto.DisabilityIndicator = null;
                        _personResponse.PersonDto.RelationshipDto.EducationFromDate = null;
                        _personResponse.PersonDto.RelationshipDto.RelationshipToDate = null;
                        _personResponse.PersonDto.RelationshipDto.BusinessPartnerNumber1 = 0; // findpersonResponse.findPerson.BusinessPartnerNumber;
                        //personResponse.PersonResponseDto.RelationshipResponseDto.BusinessPartnerNumber2 = personResponse.PersonResponseDto.BusinessPartnerNumber;
                        _personResponse.PersonDto.RelationshipDto.RelationshipTypeCode = null;
                        _personResponse.PersonDto.RelationshipDto.BusinessPartnerNumber3 = 0;
                        _personResponse.PersonDto.RelationshipDto.RelationshipFromDate = null;

                        ViewBag.NationalitySelectList = new SelectList(await lookUp.GetNationalitiesAsync(), "NationalityCode", "NationalityDescription", _personResponse.PersonDto.NationalityCode);
                        ViewBag.TypeOfPersonSelectList = new SelectList(await lookUp.GetTypesOfPersonAsync(), "PersonTypeCode", "PersonTypeDescription", _personResponse.PersonDto.TypeOfPerson);
                        ViewBag.TitleSelectList = new SelectList(await lookUp.GetTitlesAsync(), "TitleCode", "TitleDescription", _personResponse.PersonDto.Title);
                        ViewBag.SexSelectList = new SelectList(await lookUp.GetGenderAsync(), "Code", "CodeDescription", _personResponse.PersonDto.Sex);
                        ViewBag.MaritalStatusSelectList = new SelectList(await lookUp.GetMaritalStatusesAsync(), "Code", "CodeDescription", _personResponse.PersonDto.MaritalStatusCode);
                        ViewBag.CitizenshipSelectList = new SelectList(await lookUp.GetCitizenshipsAsync(), "CitizenshipCode", "CitizenshipDescription", _personResponse.PersonDto.CitizenshipCode);
                        ViewBag.CountrySelectList = new SelectList(await lookUp.GetCountriesAsync(), "Code", "Description", _personResponse.PersonDto.CountryCode);
                        ViewBag.TownSelectList = new SelectList(await lookUp.GetCitiesAsync(), "CityCode", "CityName", _personResponse.PersonDto.TownCode);
                        ViewBag.RegionSelectList = new SelectList(await lookUp.GetRegionsAsync(), "code", "codeDescription", _personResponse.PersonDto.RegionCode);
                        ViewBag.pstCountrySelectList = new SelectList(await lookUp.GetCountriesAsync(), "Code", "Description", _personResponse.PersonDto.PostalCountryCode);
                        ViewBag.pstTownSelectList = new SelectList(await lookUp.GetCitiesAsync(), "CityCode", "CityName", _personResponse.PersonDto.PostalTownCode);
                        ViewBag.pstRegionSelectList = new SelectList(await lookUp.GetRegionsAsync(), "code", "codeDescription", _personResponse.PersonDto.PostalRegionCode);
                        ViewBag.RelationshipSelectList = new SelectList(await lookUp.GetRelationshipsAsync(), "Code", "CodeDescription");
                        ViewBag.YesNoSelectList = new SelectList(lookUp.GetYesNo(), "Value", "Text");
                        return View("AddExistingDependant", _personResponse.PersonDto);
                    }
                    else
                    {
                        await LoadListNewAsync();
                        return View("AddNewDependant");
                    }
                }
                else
                {
                    return RedirectToAction("Index", "Dashboard");
                }
            }
            catch (Exception)
            {
                return RedirectToAction("Index", "Dashboard");
            }
        }


        private async Task LoadListNewAsync()
        {
            LookUpListApi lookUp = new LookUpListApi(_httpContextAccessor, _applicationSettings);
            GetDescriptions getDescriptions = new GetDescriptions(_applicationSettings, _httpContextAccessor);
            
            ViewBag.NationalitySelectList = new SelectList(await lookUp.GetNationalitiesAsync(), "NationalityCode", "NationalityDescription");
            ViewBag.TypeOfPersonSelectList = new SelectList(await lookUp.GetTypesOfPersonAsync(), "PersonTypeCode", "PersonTypeDescription");
            ViewBag.TitleSelectList = new SelectList(await lookUp.GetTitlesAsync(), "TitleCode", "TitleDescription");
            ViewBag.SexSelectList = new SelectList(await lookUp.GetGenderAsync(), "Code", "CodeDescription");
            ViewBag.MaritalStatusSelectList = new SelectList(await lookUp.GetMaritalStatusesAsync(), "Code", "CodeDescription");
            ViewBag.CitizenshipSelectList = new SelectList(await lookUp.GetCitizenshipsAsync(), "CitizenshipCode", "CitizenshipDescription");
            ViewBag.CountrySelectList = new SelectList(await lookUp.GetCountriesAsync(), "Code", "Description");
            ViewBag.TownSelectList = new SelectList(await lookUp.GetCitiesAsync(), "CityCode", "CityName");
            ViewBag.RegionSelectList = new SelectList(await lookUp.GetRegionsAsync(), "code", "codeDescription");
            ViewBag.pstCountrySelectList = new SelectList(await lookUp.GetCountriesAsync(), "Code", "Description");
            ViewBag.pstTownSelectList = new SelectList(await lookUp.GetCitiesAsync(), "CityCode", "CityName");
            ViewBag.pstRegionSelectList = new SelectList(await lookUp.GetRegionsAsync(), "code", "codeDescription");
            ViewBag.RelationshipSelectList = new SelectList(await lookUp.GetRelationshipsAsync(), "Code", "CodeDescription");
            ViewBag.YesNoSelectList = new SelectList(lookUp.GetYesNo(), "Value", "Text");
        }

        [HttpGet]
        public IActionResult AddDependant()
        {
            return View();
        }


        [HttpGet]
        public FileResult DownLoadFile(string fileName)
        {

            List<DependantDocumentDto> ObjFiles = _dependantDocumentDtos;

            var FileById = (from FC in ObjFiles
                            where FC.DocumentName.Equals(fileName)
                            select new { FC.FileName, FC.FileContent }).ToList().FirstOrDefault();

            return File(FileById.FileContent, "application/pdf", FileById.FileName);
        }


        [HttpPost]
        public async Task<IActionResult> AddNewDependantAsync(PersonDto reqst)
        {
            try 
            {
                var token = HttpContext.Session.GetString("access_token");
                if (token == null) return RedirectToRoute(new { action = "Login", controller = "Account", area = "Identity" });
                string SSN = _getLoggedOnMemberUserService.Setting(token, "ssnNumber");
                reqst.BusinessPartnerNumber = 0;
                reqst.SsnNumber = string.Empty;
                reqst.RelationshipDto.BusinessPartnerNumber1 = await GetBPNnumberAsync(SSN);
                string user = _getLoggedOnMemberUserService.Setting(token, "username");
                
                reqst.DependantDocumentDtos = await GetDocumentsAsync(reqst.FileUploads, SSN, user, 0);

                if (reqst.OtherName == null) reqst.OtherName = string.Empty;
                if (reqst.RelationshipDto.RelationshipToDate == null) { reqst.RelationshipDto.RelationshipToDate = new DateTime(9999, 12, 31); }
                if (reqst.RegionCode == null) { reqst.RegionCode = string.Empty; }
                if (reqst.PostalRegionCode == null) { reqst.PostalRegionCode = string.Empty; }
                if (reqst.BirthCertificateNumber == null) { reqst.BirthCertificateNumber = string.Empty; }
                if (reqst.PassportNumber == null) { reqst.PassportNumber = string.Empty; }
                if (reqst.DriversLicenceNumber == null) { reqst.DriversLicenceNumber = string.Empty; }
                if (reqst.RelationshipDto.RelationshipToDate == null) { reqst.RelationshipDto.RelationshipToDate = new DateTime(9999, 12, 31); }
                if (reqst.NationalityCode == 1 )
                {
                    reqst.IdType = "NID";
                }
                else
                {
                    reqst.IdType = "FID";
                }
                if (reqst.RelationshipDto.RelationshipFromDate < reqst.BirthDate)
                    ModelState.AddModelError(string.Empty, "Relationship start date cannot be less than birth date.");
                if (reqst.RelationshipDto.RelationshipToDate < reqst.BirthDate)
                    ModelState.AddModelError(string.Empty, "Relationship end date cannot be less than birth date.");
                if (reqst.RelationshipDto.EducationIndicator.Equals("Y") == true)
                {
                    if (reqst.RelationshipDto.EducationFromDate < reqst.BirthDate)
                        ModelState.AddModelError(string.Empty, "Education start date cannot be less than birth date.");
                }
                else
                {
                    reqst.RelationshipDto.EducationFromDate = new DateTime(9999, 12, 31);
                    reqst.RelationshipDto.EducationToDate = new DateTime(9999, 12, 31) ;
                }
                if (ModelState.IsValid)
                {
                    SavePersonRequest savePerson = _mapper.Map<SavePersonRequest>(reqst);
                    // string ApiUrl = _configuration["ApiUrl"];
                    using (var http = new HttpClient())
                    {
                        var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(savePerson);
                        var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                        var byteContent = new ByteArrayContent(buffer);
                        byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                        //byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
                        var response = await http.PostAsync(string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/persons"), byteContent);
                        if (response.IsSuccessStatusCode) {
                            var responseStr = await response.Content.ReadAsStringAsync();
                            _responseDto = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseDto>(responseStr);
                            if (_responseDto.StatusCode == 200)
                            {
                                ViewBag.Result = "Dependant details have successfully submitted for verification.";
                                return RedirectToAction("DependantResponse", "MyDependants"); ;
                            }
                            else
                            {
                                ModelState.AddModelError(string.Empty, _responseDto.ResponseMessage);
                                await LoadListNewAsync();
                                return View("AddNewDependant", reqst);
                            }
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, "An error has occurred while saving record, please contact NSSA support team.");
                            await LoadListNewAsync();
                            return View("AddNewDependant", reqst);
                        }
                    }
                }
                else
                {
                    await LoadListNewAsync();
                    return View("AddNewDependant", reqst);
                }
            }
            catch(Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadListNewAsync();
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddExistingDependantAsync(PersonDto reqst)
        {
            try
            {
                var token = HttpContext.Session.GetString("access_token");
                if (token == null) return RedirectToRoute(new { action = "Login", controller = "Account", area = "Identity" });
                string SSN = _getLoggedOnMemberUserService.Setting(token, "ssnNumber");
                string memberBPN = _getLoggedOnMemberUserService.Setting(token, "businessPartnerNumber");
                reqst.RelationshipDto.BusinessPartnerNumber1 = Convert.ToInt64(memberBPN);
                string user = _getLoggedOnMemberUserService.Setting(token, "username");
                reqst.RelationshipDto.BusinessPartnerNumber2 = reqst.BusinessPartnerNumber;
                //reqst.RelationshipDto.BusinessPartnerNumber2 = reqst.BusinessPartnerNumber;
                reqst.DependantDocumentDtos = await GetDocumentsAsync(reqst.FileUploads, SSN, user, reqst.BusinessPartnerNumber);
                if (reqst.RelationshipDto.RelationshipToDate == null) { reqst.RelationshipDto.RelationshipToDate = new DateTime(9999, 12, 31); }
                if (reqst.RegionCode == null) { reqst.RegionCode = string.Empty; }
                if (reqst.PostalRegionCode == null) { reqst.PostalRegionCode = string.Empty; }
                if (reqst.BirthCertificateNumber == null) { reqst.BirthCertificateNumber = string.Empty; }
                if (reqst.PassportNumber == null) { reqst.PassportNumber = string.Empty; }
                if (reqst.DriversLicenceNumber == null) { reqst.DriversLicenceNumber = string.Empty; }
                if (reqst.NationalityCode == 1)
                {
                    reqst.IdType = "NID";
                }
                else
                {
                    reqst.IdType = "FID";
                }
                if (reqst.RelationshipDto.RelationshipFromDate < reqst.BirthDate)
                    ModelState.AddModelError(string.Empty, "Relationship start date cannot be less than birth date.");
                if (reqst.RelationshipDto.RelationshipToDate < reqst.BirthDate)
                    ModelState.AddModelError(string.Empty, "Relationship end date cannot be less than birth date.");
                if (reqst.RelationshipDto.EducationIndicator.Equals("Y") == true)
                {
                    if (reqst.RelationshipDto.EducationFromDate < reqst.BirthDate)
                        ModelState.AddModelError(string.Empty, "Education start date cannot be less than birth date.");
                }
                else
                {
                    reqst.RelationshipDto.EducationFromDate = new DateTime(9999, 12, 31);
                    reqst.RelationshipDto.EducationToDate = new DateTime(9999, 12, 31);
                }
                if (ModelState.IsValid)
                {
                        RelationshipDocumentRequestDto savePerson = _mapper.Map<RelationshipDocumentRequestDto>(reqst);
                        // string ApiUrl = _configuration["ApiUrl"];
                        using (var http = new HttpClient())
                        {
                            var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(savePerson);
                            var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                            var byteContent = new ByteArrayContent(buffer);
                            byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
                            var response = await http.PostAsync(string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/relationship-documents"), byteContent);
                            var responseStr = await response.Content.ReadAsStringAsync();
                            _responseDto = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseDto>(responseStr);
                            if (response.IsSuccessStatusCode)
                            {
                                if (_responseDto.StatusCode == 200)
                                {
                                    ViewBag.Result = "Dependant details have successfully submitted for verification.";
                                    return RedirectToAction("DependantResponse", "MyDependants"); ;
                                }
                                else
                                {
                                    ModelState.AddModelError(string.Empty, _responseDto.ResponseMessage);
                                    await LoadListNewAsync();
                                    return View("AddExistingDependant", reqst);
                                }
                            }
                            else
                            {
                                ModelState.AddModelError(string.Empty, "An error has occurred while saving record, please contact NSSA support team.");
                                await LoadListNewAsync();
                                return View("AddExistingDependant", reqst);
                            }
                        }
                        
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Encountered an error on uploading files");
                    await LoadListNewAsync();
                    return View("AddExistingDependant", reqst);
                }
            }
            catch (Exception exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                await LoadListNewAsync();
                return View("AddExistingDependant", reqst);
            }
        }
        
        public async Task<List<DependantDocumentDto>> GetDocumentsAsync(List<IFormFile> formFiles, string ssnNumber, string username, long bpNumber)
        {
            List<DependantDocumentDto> dependantDocumentDtos = [];
            if (formFiles is { Count: > 0 })
            {
                foreach (IFormFile uploadedFile in formFiles)
                {
                    DependantDocumentDto dependantDocumentDto = new DependantDocumentDto();
                    
                    if (uploadedFile.Length > 0)
                    {
                        using MemoryStream memoryStream = new MemoryStream();
                        await uploadedFile.CopyToAsync(memoryStream);
                        byte[] fileBytes = memoryStream.ToArray();
                        dependantDocumentDto.BusinessPartnerNumber = bpNumber;
                        dependantDocumentDto.CancellationReason = string.Empty;
                        dependantDocumentDto.DateDeleted = new DateTime(9999, 12, 31);
                        dependantDocumentDto.DateUploaded = System.DateTime.Now;
                        dependantDocumentDto.DateVerified = new DateTime(9999, 12, 31);
                        dependantDocumentDto.Deleted = "N";
                        dependantDocumentDto.DeletedBy = string.Empty;
                        dependantDocumentDto.DocumentNotes = string.Empty;
                        dependantDocumentDto.DocumentName = Path.GetFileNameWithoutExtension(uploadedFile.FileName);
                        dependantDocumentDto.DocumentType = "NID";
                        dependantDocumentDto.FileName = uploadedFile.FileName;
                        dependantDocumentDto.FileContent = fileBytes;
                        dependantDocumentDto.Reference = ssnNumber;
                        dependantDocumentDto.RegionCode = string.Empty;
                        dependantDocumentDto.SourceModule = "Add Dependant";
                        dependantDocumentDto.SsnNumber = string.Empty;
                        dependantDocumentDto.Username = username;
                        dependantDocumentDto.VerifiedBy = string.Empty;
                        dependantDocumentDto.FileExtension = Path.GetExtension(uploadedFile.FileName);
                        
                        dependantDocumentDtos.Add(dependantDocumentDto);
                    }
                }
            }
            return dependantDocumentDtos;
        }

        public async Task<IActionResult> EditAsync(string dependantSsnNumber, string memberSsnNumber)
        {
            try
            {
                GetDescriptions getDescriptions = new GetDescriptions(_applicationSettings, _httpContextAccessor);
                _searchPersonRequestDto.DependantSsnNumber = dependantSsnNumber;
                _searchPersonRequestDto.MemberSsnNumber = memberSsnNumber;
                await LoadListNewAsync();
                // string ApiUrl = _configuration["ApiUrl"];
                using (var http = new HttpClient())
                {
                    var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(_searchPersonRequestDto);
                    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                    var byteContent = new ByteArrayContent(buffer);
                    byteContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");
                    var response = await http.PostAsync(string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/persons/person"), byteContent);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    _personResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<GetPersonResponseDto>(responseStr);
                }
                if (_personResponse.StatusCode == 200)
                {
                    if (_personResponse.PersonDto.RelationshipDto.EducationFromDate == new DateTime(0001, 01, 01)) _personResponse.PersonDto.RelationshipDto.EducationFromDate = null;
                    if (_personResponse.PersonDto.RelationshipDto.EducationToDate == new DateTime(0001, 01, 01)) _personResponse.PersonDto.RelationshipDto.EducationToDate = null;
                    if (_personResponse.PersonDto.RelationshipDto.RelationshipToDate == new DateTime(0001, 01, 01)) _personResponse.PersonDto.RelationshipDto.RelationshipToDate = null;
                    _personResponse.PersonDto.RelationshipDto.RelationshipTypeCode = _personResponse.PersonDto.RelationshipDto.RelationshipTypeCode;
                    //personResponse.PersonDto.RelationshipDto.RelationshipTypeCode = personResponse.PersonDto.RelationshipDto.RelationshipTypeCode.Trim();
                    _dependantDocumentDtos = _personResponse.PersonDto.DependantDocumentDtos;
                    ViewBag.Documents = _personResponse.PersonDto.DependantDocumentDtos;

                    ViewData["Sex"] = getDescriptions.GetDescription("Sex", _personResponse.PersonDto.Sex.ToString());
                    ViewData["MaritalStatusCode"] = getDescriptions.GetDescription("MaritalStatusCode", _personResponse.PersonDto.MaritalStatusCode.ToString());
                    ViewData["Titles"] = getDescriptions.GetDescription("Title", _personResponse.PersonDto.Title.ToString());

                    return View("EditDependant", _personResponse.PersonDto);
                }
                else
                {
                    //ViewData["ErrorMessage"] = "gy";
                    return View("Index");
                }
            }
            catch (Exception exception)
            {
                //ViewData["ErrorMessage"] = ex.Message;
                return View("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditDependantAsync(PersonDto reqst)
        {
            try
            {
                var token = HttpContext.Session.GetString("access_token");
                if (token == null) return RedirectToRoute(new { action = "Login", controller = "Account", area = "Identity" });
                string SSN = _getLoggedOnMemberUserService.Setting(token, "ssnNumber");
                string memberBPN = _getLoggedOnMemberUserService.Setting(token, "businessPartnerNumber");
                //reqst.BusinessPartnerNumber = 0;
               // reqst.SsnNumber = string.Empty;
                reqst.RelationshipDto.BusinessPartnerNumber1 = Convert.ToInt64(memberBPN);
                reqst.RelationshipDto.BusinessPartnerNumber2 = reqst.BusinessPartnerNumber;
                string user = _getLoggedOnMemberUserService.Setting(token, "username");

                reqst.DependantDocumentDtos = null;
                reqst.DependantDocumentDtos = await GetDocumentsAsync(reqst.FileUploads, SSN, user, 0);

                if (reqst.OtherName == null) reqst.OtherName = string.Empty;
                if (reqst.RelationshipDto.RelationshipToDate == null) { reqst.RelationshipDto.RelationshipToDate = new DateTime(9999, 12, 31); }
                if (reqst.RegionCode == null) { reqst.RegionCode = string.Empty; }
                if (reqst.PostalRegionCode == null) { reqst.PostalRegionCode = string.Empty; }
                if (reqst.BirthCertificateNumber == null) { reqst.BirthCertificateNumber = string.Empty; }
                if (reqst.PassportNumber == null) { reqst.PassportNumber = string.Empty; }
                if (reqst.DriversLicenceNumber == null) { reqst.DriversLicenceNumber = string.Empty; }
                //if (reqst.RelationshipDto.RelationshipToDate == null) { reqst.RelationshipDto.RelationshipToDate = new DateTime(9999, 12, 31); }
                if (reqst.NationalityCode == 1)
                {
                    reqst.IdType = "NID";
                }
                else
                {
                    reqst.IdType = "FID";
                }
                if (reqst.RelationshipDto.RelationshipFromDate < reqst.BirthDate)
                    ModelState.AddModelError(string.Empty, "Relationship start date cannot be less than birth date.");
                if (reqst.RelationshipDto.RelationshipToDate < reqst.BirthDate)
                    ModelState.AddModelError(string.Empty, "Relationship end date cannot be less than birth date.");
                if (reqst.RelationshipDto.EducationIndicator.Equals("Y") == true)
                {
                    if (reqst.RelationshipDto.EducationFromDate < reqst.BirthDate)
                        ModelState.AddModelError(string.Empty, "Education start date cannot be less than birth date.");
                }
                else
                {
                    reqst.RelationshipDto.EducationFromDate = new DateTime(9999, 12, 31);
                    reqst.RelationshipDto.EducationToDate = new DateTime(9999, 12, 31);
                }
                if (ModelState.IsValid)
                {
                    SavePersonRequest savePerson = _mapper.Map<SavePersonRequest>(reqst);
                    // string ApiUrl = _configuration["ApiUrl"];
                    using (var http = new HttpClient())
                    {
                        var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(savePerson);
                        var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                        var byteContent = new ByteArrayContent(buffer);
                        byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
                        var response = await http.PutAsync(string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/persons"), byteContent);
                        if (response.IsSuccessStatusCode)
                        {
                            var responseStr = await response.Content.ReadAsStringAsync();
                            _responseDto = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseDto>(responseStr);
                            if (_responseDto.StatusCode == 200)
                            {
                                ViewBag.Result = "Dependant details have been successfully updated.";
                                return RedirectToAction("DependantResponse", "MyDependants"); ;
                            }
                            else
                            {
                                ModelState.AddModelError(string.Empty, _responseDto.ResponseMessage);
                                await LoadListNewAsync();
                                return View("AddNewDependant", reqst);
                            }
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, "An error has occurred while saving record, please contact NSSA support team.");
                            await LoadListNewAsync();
                            return View("AddNewDependant", reqst);
                        }
                    }
                }
                else
                {
                    await LoadListNewAsync();
                    return View("AddNewDependant", reqst);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadListNewAsync();
                return View();
            }
        }

        public async Task<long> GetBPNnumberAsync(string SSN)
        {
            try
            {
                _searchPersonRequestDto.SsnNumber = string.Empty;
                _searchPersonRequestDto.BusinessPartnerNumber = string.Empty;
                _searchPersonRequestDto.IdNumber = string.Empty;
                _searchPersonRequestDto.SsnNumber = SSN;
                // string ApiUrl = _configuration["ApiUrl"];
                using (var http = new HttpClient())
                {
                    var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(_searchPersonRequestDto);
                    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                    var byteContent = new ByteArrayContent(buffer);
                    byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
                    var response = await http.PostAsync(string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/persons/person"), byteContent);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    _personResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<GetPersonResponseDto>(responseStr);
                }
                if (_personResponse.StatusCode == 200)
                {
                    return _personResponse.PersonDto.BusinessPartnerNumber;
                }
                else
                {
                    return 0;
                }

            }
            catch (Exception)
            {
                return 0;
            }
        }


    }
}
