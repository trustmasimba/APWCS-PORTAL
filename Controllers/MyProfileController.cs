using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Portal.AppClasses;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class MyProfileController : Controller
    {
        private readonly IMapper _mapper;
        private readonly ApplicationSettings _applicationSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public MyProfileController(
            IMapper mapper, 
            IHttpContextAccessor httpContextAccessor, 
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _applicationSettings = applicationSettingsOptions.Value;
        }

        private ResponseDto _responseDto = new ResponseDto();
        private GetPersonResponseDto _personResponse = new GetPersonResponseDto();
        private readonly SearchPersonRequestDto _searchPersonRequestDto = new SearchPersonRequestDto();
        
        public async Task<IActionResult> IndexAsync()
        {
                // string ApiUrl = _configuration["ApiUrl"];
                LookUpListApi lookUp = new LookUpListApi(_httpContextAccessor, _applicationSettings);
                GetDescriptions getDescriptions = new GetDescriptions(_applicationSettings, _httpContextAccessor);
                string token = HttpContext.Session.GetString("access_token");

                if (token != null)
                {
                    string stream = token;
                    JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
                    SecurityToken securityToken = jwtSecurityTokenHandler.ReadToken(stream);
                    JwtSecurityToken jwtSecurityToken = jwtSecurityTokenHandler.ReadToken(stream) as JwtSecurityToken;
                    
                    _searchPersonRequestDto.SsnNumber = jwtSecurityToken?.Claims.First(claim => claim.Type == "ssnNumber").Value;

                    using (HttpClient httpClient = new HttpClient())
                    {
                        string myContent = Newtonsoft.Json.JsonConvert.SerializeObject(_searchPersonRequestDto);
                        byte[] buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                        ByteArrayContent byteContent = new ByteArrayContent(buffer);
                        byteContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");

                        string requestUri = string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/persons/person");

                        HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(requestUri, byteContent);
                        string responseStr = await httpResponseMessage.Content.ReadAsStringAsync();
                        _personResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<GetPersonResponseDto>(responseStr);
                    }
                    
                    if (_personResponse.StatusCode == 200)
                    {
                        string hj = _personResponse.PersonDto.Title.Trim();
                        ViewBag.NationalitySelectList = new SelectList(await lookUp.GetNationalitiesAsync(), "NationalityCode", "NationalityDescription", _personResponse.PersonDto.NationalityCode);
                        ViewBag.TypeOfPersonSelectList = new SelectList(await lookUp.GetTypesOfPersonAsync(), "PersonTypeCode", "PersonTypeDescription", _personResponse.PersonDto.TypeOfPerson);
                        ViewBag.TitleSelectList = new SelectList(await lookUp.GetTitlesAsync(), "TitleCode", "TitleDescription", hj);
                        ViewBag.SexSelectList = new SelectList(await lookUp.GetGenderAsync(), "Code", "CodeDescription", _personResponse.PersonDto.Sex);
                        ViewBag.MaritalStatusSelectList = new SelectList(await lookUp.GetMaritalStatusesAsync(), "Code", "CodeDescription", _personResponse.PersonDto.MaritalStatusCode);
                        ViewBag.CitizenshipSelectList = new SelectList(await lookUp.GetCitizenshipsAsync(), "CitizenshipCode", "CitizenshipDescription", _personResponse.PersonDto.CitizenshipCode);
                        ViewBag.CountrySelectList = new SelectList(await lookUp.GetCountriesAsync(), "Code", "Description", _personResponse.PersonDto.CountryCode);
                        ViewBag.TownSelectList = new SelectList(await lookUp.GetCitiesAsync(), "CityCode", "CityName", _personResponse.PersonDto.TownCode);
                        ViewBag.RegionSelectList = new SelectList(await lookUp.GetRegionsAsync(), "code", "codeDescription", _personResponse.PersonDto.RegionCode);
                        ViewBag.pstCountrySelectList = new SelectList(await lookUp.GetCountriesAsync(), "Code", "Description", _personResponse.PersonDto.PostalCountryCode);
                        ViewBag.pstTownSelectList = new SelectList(await lookUp.GetCitiesAsync(), "CityCode", "CityName", _personResponse.PersonDto.PostalTownCode);
                        ViewBag.pstRegionSelectList = new SelectList(await lookUp.GetRegionsAsync(), "code", "codeDescription", _personResponse.PersonDto.PostalRegionCode);
                        ViewData["Nationality"] = getDescriptions.GetDescription("Nationality", _personResponse.PersonDto.NationalityCode.ToString());
                        ViewData["Citizenship"] = getDescriptions.GetDescription("Citizenship", _personResponse.PersonDto.CitizenshipCode.ToString());
                        ViewData["Sex"] = getDescriptions.GetDescription("Sex", _personResponse.PersonDto.Sex.ToString());
                        ViewData["MaritalStatusCode"] = getDescriptions.GetDescription("MaritalStatusCode", _personResponse.PersonDto.MaritalStatusCode.ToString());
                        ViewData["Titles"] = getDescriptions.GetDescription("Title", _personResponse.PersonDto.Title.ToString());
                        return View("Index", _personResponse.PersonDto);
                    }
                    else
                    {
                        return View("Index", "Dashboard");
                    }
                }
                else
                {
                    return View("Index", "Dashboard");
                }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfileAsync(PersonDto model)
        {
            // string apiUrl = _configuration["ApiUrl"];
            LookUpListApi lookUp = new LookUpListApi(_httpContextAccessor, _applicationSettings);
            DateTime defaultDate = new DateTime(9999, 12, 31);
            if (ModelState.IsValid)
            {
                SavePersonRequest savePerson = _mapper.Map<SavePersonRequest>(model);
                using (var http = new HttpClient())
                {
                    var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(savePerson);
                    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                    var byteContent = new ByteArrayContent(buffer);
                    byteContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");

                    string requestUri = string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/persons");

                    var response = await http.PutAsync(requestUri, byteContent);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    _responseDto = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseDto>(responseStr);
                }
                if (_responseDto.StatusCode == 200 || _responseDto.StatusCode == 201)
                {
                    ViewBag.NationalitySelectList = new SelectList(await lookUp.GetNationalitiesAsync(), "NationalityCode", "NationalityDescription", model.NationalityCode);
                    ViewBag.TypeOfPersonSelectList = new SelectList(await lookUp.GetTypesOfPersonAsync(), "PersonTypeCode", "PersonTypeDescription", model.TypeOfPerson);
                    ViewBag.TitleSelectList = new SelectList(await lookUp.GetTitlesAsync(), "TitleCode", "TitleDescription", model.Title);
                    ViewBag.SexSelectList = new SelectList(await lookUp.GetGenderAsync(), "Code", "CodeDescription", model.Sex);
                    ViewBag.MaritalStatusSelectList = new SelectList(await lookUp.GetMaritalStatusesAsync(), "Code", "CodeDescription", model.MaritalStatusCode);
                    ViewBag.CitizenshipSelectList = new SelectList(await lookUp.GetCitizenshipsAsync(), "CitizenshipCode", "CitizenshipDescription", model.CitizenshipCode);
                    ViewBag.CountrySelectList = new SelectList(await lookUp.GetCountriesAsync(), "Code", "Description", model.CountryCode);
                    ViewBag.TownSelectList = new SelectList(await lookUp.GetCitiesAsync(), "CityCode", "CityName", model.TownCode);
                    ViewBag.RegionSelectList = new SelectList(await lookUp.GetRegionsAsync(), "code", "codeDescription", model.RegionCode);
                    ViewBag.pstCountrySelectList = new SelectList(await lookUp.GetCountriesAsync(), "Code", "Description", model.PostalCountryCode);
                    ViewBag.pstTownSelectList = new SelectList(await lookUp.GetCitiesAsync(), "CityCode", "CityName", model.PostalTownCode);
                    ViewBag.pstRegionSelectList = new SelectList(await lookUp.GetRegionsAsync(), "code", "codeDescription", model.PostalRegionCode);

                    ViewBag.Result = "Record successfully updated!";                
                    return View("Index", model);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, _responseDto.ResponseMessage);
                    ViewBag.NationalitySelectList = new SelectList(await lookUp.GetNationalitiesAsync(), "NationalityCode", "NationalityDescription", model.NationalityCode);
                    ViewBag.TypeOfPersonSelectList = new SelectList(await lookUp.GetTypesOfPersonAsync(), "PersonTypeCode", "PersonTypeDescription", model.TypeOfPerson);
                    ViewBag.TitleSelectList = new SelectList(await lookUp.GetTitlesAsync(), "TitleCode", "TitleDescription", model.Title);
                    ViewBag.SexSelectList = new SelectList(await lookUp.GetGenderAsync(), "Code", "CodeDescription", model.Sex);
                    ViewBag.MaritalStatusSelectList = new SelectList(await lookUp.GetMaritalStatusesAsync(), "Code", "CodeDescription", model.MaritalStatusCode);
                    ViewBag.CitizenshipSelectList = new SelectList(await lookUp.GetCitizenshipsAsync(), "CitizenshipCode", "CitizenshipDescription", model.CitizenshipCode);
                    ViewBag.CountrySelectList = new SelectList(await lookUp.GetCountriesAsync(), "Code", "Description", model.CountryCode);
                    ViewBag.TownSelectList = new SelectList(await lookUp.GetCitiesAsync(), "CityCode", "CityName", model.TownCode);
                    ViewBag.RegionSelectList = new SelectList(await lookUp.GetRegionsAsync(), "code", "codeDescription", model.RegionCode);
                    ViewBag.pstCountrySelectList = new SelectList(await lookUp.GetCountriesAsync(), "Code", "Description", model.PostalCountryCode);
                    ViewBag.pstTownSelectList = new SelectList(await lookUp.GetCitiesAsync(), "CityCode", "CityName", model.PostalTownCode);
                    ViewBag.pstRegionSelectList = new SelectList(await lookUp.GetRegionsAsync(), "code", "codeDescription", model.PostalRegionCode);
                    return View("Index", model);
                }
            }
            else {
                ViewBag.NationalitySelectList = new SelectList(await lookUp.GetNationalitiesAsync(), "NationalityCode", "NationalityDescription", model.NationalityCode);
                ViewBag.TypeOfPersonSelectList = new SelectList(await lookUp.GetTypesOfPersonAsync(), "PersonTypeCode", "PersonTypeDescription", model.TypeOfPerson);
                ViewBag.TitleSelectList = new SelectList(await lookUp.GetTitlesAsync(), "TitleCode", "TitleDescription", model.Title);
                ViewBag.SexSelectList = new SelectList(await lookUp.GetGenderAsync(), "Code", "CodeDescription", model.Sex);
                ViewBag.MaritalStatusSelectList = new SelectList(await lookUp.GetMaritalStatusesAsync(), "Code", "CodeDescription", model.MaritalStatusCode);
                ViewBag.CitizenshipSelectList = new SelectList(await lookUp.GetCitizenshipsAsync(), "CitizenshipCode", "CitizenshipDescription", model.CitizenshipCode);
                ViewBag.CountrySelectList = new SelectList(await lookUp.GetCountriesAsync(), "Code", "Description", model.CountryCode);
                ViewBag.TownSelectList = new SelectList(await lookUp.GetCitiesAsync(), "CityCode", "CityName", model.TownCode);
                ViewBag.RegionSelectList = new SelectList(await lookUp.GetRegionsAsync(), "code", "codeDescription", model.RegionCode);
                ViewBag.pstCountrySelectList = new SelectList(await lookUp.GetCountriesAsync(), "Code", "Description", model.PostalCountryCode);
                ViewBag.pstTownSelectList = new SelectList(await lookUp.GetCitiesAsync(), "CityCode", "CityName", model.PostalTownCode);
                ViewBag.pstRegionSelectList = new SelectList(await lookUp.GetRegionsAsync(), "code", "codeDescription", model.PostalRegionCode);
                return View("Index", model);
            }
        }
    }
}
