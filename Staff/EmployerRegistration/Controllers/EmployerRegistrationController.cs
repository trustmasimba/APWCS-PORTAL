using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Portal.Models;
using Portal.SelectLists.Services.Find;
using Portal.Staff.EmployerRegistration.Dto;
using Portal.Staff.PersonRegistration.Dtos;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployerRegistration.Controllers
{
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class EmployerRegistrationController : Controller
    {
        private readonly IMapper _mapper;
        private readonly ApplicationSettings _applicationSettings;
        private readonly IFindSelectListService _findSelectListService;

        public EmployerRegistrationController( 
            IMapper mapper, 
            IFindSelectListService findSelectListService,
            IOptions<ApplicationSettings> applicationSettings)
        {
            _mapper = mapper;
            _findSelectListService = findSelectListService;
            _applicationSettings = applicationSettings.Value;
        }

        private async Task LoadListsAndSelectedAsync(EmployerDto updateEmployerViewModel)
        {
            ViewBag.bankSelectList = new SelectList(
                await _findSelectListService.GetBanks(), "Code", "CodeDescription", updateEmployerViewModel.BankName);
            ViewBag.currencySelectList = new SelectList(
                await _findSelectListService.GetActiveCurrencies(), "Code", "CodeDescription", updateEmployerViewModel.Currency);
            ViewBag.physicalcountrySelectList = new SelectList(
                await _findSelectListService.GetCountries(), "Code", "Description", updateEmployerViewModel.CountryName);
            ViewBag.postalCountrySelectList = new SelectList(
                await _findSelectListService.GetCountries(), "Code", "Description", updateEmployerViewModel.PostalCountry);
            ViewBag.employerTypeSelectList = new SelectList(
                await _findSelectListService.GetEmployerType(), "EmployerTypeCode", "EmployerTypeDescription", updateEmployerViewModel.EmployerType);
            ViewBag.companyTypeSelectList = new SelectList(
                await _findSelectListService.GetCompanyType(), "CompanyTypeCode", "CompanyTypeDescription", updateEmployerViewModel.CompanyType);
            ViewBag.industrySelectList = new SelectList(
                await _findSelectListService.GetIndustry(), "IndustryCode", "IndustryName", updateEmployerViewModel.IndustryCode);
            ViewBag.physicalTownSelectList = new SelectList(
                await _findSelectListService.GetCities(), "CityCode", "CityName", updateEmployerViewModel.City);
            ViewBag.postalTownSelectList = new SelectList(
                await _findSelectListService.GetCities(), "CityCode", "CityName", updateEmployerViewModel.PostalTownCode);
            ViewBag.physicalRegionSelectList = new SelectList(
                await _findSelectListService.GetRegions(), "code", "codeDescription", updateEmployerViewModel.RegionName);
            ViewBag.postalRegionSelectList = new SelectList(
                await _findSelectListService.GetRegions(), "code", "codeDescription", updateEmployerViewModel.PostalRegion);
            ViewBag.schemeTypeSelectList = new SelectList(
                await _findSelectListService.GetSchemeType(), "SchemeTypeCode", "SchemeTypeDescription", updateEmployerViewModel.SchemeType);
            ViewBag.bankBranchSelectList = new SelectList(
                await _findSelectListService.GetBankBranches(updateEmployerViewModel.BankName), "Code", "CodeDescription", updateEmployerViewModel.BranchCode);
            ViewBag.isActiveApwcsSelectList = new SelectList(
                _findSelectListService.GetYesOrNoOption(), "Value", "Text", updateEmployerViewModel.WCIFEmployer);
        }

        private async Task LoadSelectListsAsync()
        {
            ViewBag.bankSelectList = new SelectList(
                await _findSelectListService.GetBanks(), "Code", "CodeDescription");
            ViewBag.physicalcountrySelectList = new SelectList(
                await _findSelectListService.GetCountries(), "Code", "Description");
            ViewBag.postalCountrySelectList = new SelectList(
                await _findSelectListService.GetCountries(), "Code", "Description");
            ViewBag.employerTypeSelectList = new SelectList(
                await _findSelectListService.GetEmployerType(), "EmployerTypeCode", "EmployerTypeDescription");
            ViewBag.companyTypeSelectList = new SelectList(
                await _findSelectListService.GetCompanyType(), "CompanyTypeCode", "CompanyTypeDescription");
            ViewBag.industrySelectList = new SelectList(
                await _findSelectListService.GetIndustry(), "IndustryCode", "IndustryName");
            ViewBag.physicalTownSelectList = new SelectList(
                await _findSelectListService.GetCities(), "CityCode", "CityName");
            ViewBag.postalTownSelectList = new SelectList(
                await _findSelectListService.GetCities(), "CityCode", "CityName");
            ViewBag.physicalRegionSelectList = new SelectList(
                await _findSelectListService.GetRegions(), "code", "codeDescription");
            ViewBag.postalRegionSelectList = new SelectList(
                await _findSelectListService.GetRegions(), "code", "codeDescription");
            ViewBag.schemeTypeSelectList = new SelectList(
                await _findSelectListService.GetSchemeType(), "SchemeTypeCode", "SchemeTypeDescription");
            //ViewBag.bankBranchSelectList = new SelectList(
            //    await _findSelectListService.GetBankBranches(updateEmployerViewModel.BankName), "Code", "CodeDescription", updateEmployerViewModel.BranchCode);
            ViewBag.isActiveApwcsSelectList = new SelectList(
                _findSelectListService.GetYesOrNoOption(), "Value", "Text");
        }

        [HttpPost]
        public async Task<IActionResult> GetEmployerDetailsAsync([FromBody] EmployerRequestDto employerRequest)
        {
            EmployerResponseDto employerResponse = new();;
            
            try
            {
                using (var http = new HttpClient())
                {
                    var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(employerRequest);
                    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                    var byteContent = new ByteArrayContent(buffer);
                    byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");

                    string requestUri = string.Concat(_applicationSettings.WifiAccessApiUrl, "/api/v1/employers");

                    var response = await http.PostAsync(requestUri, byteContent);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    employerResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<EmployerResponseDto>(responseStr);
                }
                await LoadListsAndSelectedAsync(employerResponse.EmployerDto);
                return PartialView("_EmployerPartial", employerResponse.EmployerDto);
            }
            catch (Exception)
            {
                return PartialView("_EmployerPartial", employerResponse.EmployerDto);
            }
        }

        [HttpPost]
        public async Task<JsonResult> GetEmployerDetailsJsonAsync([FromBody] EmployerRequestDto employerRequest)
        {
            EmployerResponseDto employerResponse = new();
            EmployerResponseDto employerResponseDto1 = new();
            employerResponseDto1.ResponseMessage = "";
            employerResponseDto1.StatusCode = 400;
            employerResponseDto1.EmployerDto = null;
            try
            {
                using (var http = new HttpClient())
                {
                    var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(employerRequest);
                    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                    var byteContent = new ByteArrayContent(buffer);
                    byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");

                    string requestUri = string.Concat(_applicationSettings.WifiAccessApiUrl, "/api/v1/employers");

                    var httpResponseMessage = await http.PostAsync(requestUri, byteContent);
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseStr = await httpResponseMessage.Content.ReadAsStringAsync();
                        employerResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<EmployerResponseDto>(responseStr);
                        if (employerResponse is not null)
                        {
                            FormattedEmployerDetails formattedEmployerDetails =
                                                                    _mapper.Map<FormattedEmployerDetails>(employerResponse.EmployerDto);

                            return Json(new { ResponseMessage = "", StatusCode = 200, EmployerDto = formattedEmployerDetails });
                        }
                        else
                        {
                            return Json(employerResponseDto1);
                        }
                    }
                    else
                    {
                        return Json(employerResponseDto1);
                    }
                }
            }
            catch (Exception)
            {
                return Json(employerResponseDto1);
            }
        }



        [HttpPost]
        public async Task<IActionResult> GetEmployerRegistrationByNamesDetailsAsync([FromBody] EmployerRegistrationRequestDto employerRegistrationRequestDto)
        {
            // searchPersonRequestDto.IdNumber = new IDNumber().IsValidIdNumber(string IdNumber);
            // string ApiUrl = _configuration["WifiAccessApiUrl"];
            FbcemployerResponsedetailsdto fbcemployerResponsedetailsdto = new();
            try
            {
                //await LoadLookUpListsAsync();
                using (var http = new HttpClient())
                {
                    var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(employerRegistrationRequestDto);
                    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                    var byteContent = new ByteArrayContent(buffer);
                    byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");

                    string requestUri = string.Concat(_applicationSettings.WifiAccessApiUrl, "/api/v1/find-employer-details");
                    
                    var response = await http.PostAsync(requestUri, byteContent);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    fbcemployerResponsedetailsdto = Newtonsoft.Json.JsonConvert.DeserializeObject<FbcemployerResponsedetailsdto>(responseStr);
                }
                return PartialView("_EmployerRegistrationDetailsModal", fbcemployerResponsedetailsdto);
            }
            catch (Exception)
            {
                return PartialView("_EmployerRegistrationDetailsModal", fbcemployerResponsedetailsdto);
            }

        }



        public async Task<IActionResult> IndexAsync()
        {
            await LoadSelectListsAsync();
            return View();
        }


    }
}