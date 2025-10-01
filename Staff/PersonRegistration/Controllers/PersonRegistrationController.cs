using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Portal.CustomValidation;
using Portal.Models;
using Portal.SelectLists.Services.Find;
using Portal.Staff.PersonRegistration.Dtos;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.PersonRegistration.Controllers
{
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class PersonRegistrationController : Controller
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly IFindSelectListService _findSelectListService;

        public PersonRegistrationController(
            IFindSelectListService findSelectListService, 
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _findSelectListService = findSelectListService;
            _applicationSettings = applicationSettingsOptions.Value;
        }
        private async Task LoadLookUpListsAsync()
        {
            ViewBag.NationalitySelectList = new SelectList(await _findSelectListService.GetNationalities(), "NationalityCode", "NationalityDescription");
            ViewBag.TypeOfPersonSelectList = new SelectList(await _findSelectListService.GetPersonTypes(), "PersonTypeCode", "PersonTypeDescription");
            ViewBag.TitleSelectList = new SelectList(await _findSelectListService.GetTitles(), "TitleCode", "TitleDescription");
            ViewBag.SexSelectList = new SelectList(await _findSelectListService.GetGender(), "Code", "CodeDescription");
            ViewBag.MaritalStatusSelectList = new SelectList(await _findSelectListService.GetMaritalStatuses(), "Code", "CodeDescription");
            ViewBag.CitizenshipSelectList = new SelectList(await _findSelectListService.GetCitizenship(), "CitizenshipCode", "CitizenshipDescription");
            ViewBag.CountrySelectList = new SelectList(await _findSelectListService.GetCountries(), "Code", "Description");
            ViewBag.TownSelectList = new SelectList(await _findSelectListService.GetCities(), "CityCode", "CityName");
            ViewBag.RegionSelectList = new SelectList(await _findSelectListService.GetRegions(), "code", "codeDescription");
            ViewBag.StatusOfEmploymentSelectList = new SelectList(await _findSelectListService.GetEmploymentStatuses(), "StatusOfEmploymentCode", "StatusOfEmploymentDescription");
            ViewBag.NatureOfEmploymentSelectList = new SelectList(await _findSelectListService.GetEmploymentNatures(), "NatureOfEmploymentCode", "NatureOfEmploymentDescription");
            ViewBag.MinistrySelectList = new SelectList(await _findSelectListService.GetMinistries(), "GovernmentMinistryCode", "GovernmentMinistryDescription");
        }
        public async Task<IActionResult> IndexAsync()
        {
            await LoadLookUpListsAsync();
            PersonDetailsEmploymentAndDependantsDto personDetails = new();
            return View(personDetails);
        }

        [HttpPost]
        public async Task<IActionResult> GetPersonDetailsAsync([FromBody] SearchPersonRequestDto searchPersonRequestDto)
        {
            // searchPersonRequestDto.IdNumber = new IDNumber().IsValidIdNumber(string IdNumber);
            string memberApiUrl = _applicationSettings.MemberApiUrl;
            PersonDetailsEmploymentAndDependantsDto personDetails = new();
            try
            {
                await LoadLookUpListsAsync();
                using (var http = new HttpClient())
                {
                    var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(searchPersonRequestDto);
                    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                    var byteContent = new ByteArrayContent(buffer);
                    byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
                    var response = await http.PostAsync(string.Concat(memberApiUrl, "/api/v1/staff"), byteContent);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    personDetails = Newtonsoft.Json.JsonConvert.DeserializeObject<PersonDetailsEmploymentAndDependantsDto>(responseStr);
                }
                return PartialView("_PersonalDetailsEmploymentsAndDependantsPartial", personDetails);
            }
            catch (Exception)
            {
                return PartialView("_PersonalDetailsEmploymentsAndDependantsPartial", personDetails);
            }

        }



        [HttpPost]
        public async Task<IActionResult> GetPersonByNamesDetailsAsync([FromBody] SearchPersonByNamesDto searchPersonByNamesDto)
        {
            // searchPersonRequestDto.IdNumber = new IDNumber().IsValidIdNumber(string IdNumber);
            string memberApiUrl = _applicationSettings.MemberApiUrl;
            PersonInformation personInformation = new();
            try
            {
                await LoadLookUpListsAsync();
                using (var http = new HttpClient())
                {
                    var myContent = Newtonsoft.Json.JsonConvert.SerializeObject(searchPersonByNamesDto);
                    var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                    var byteContent = new ByteArrayContent(buffer);
                    byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
                    var response = await http.PostAsync(string.Concat(memberApiUrl, "/api/v1/persons-search"), byteContent);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    personInformation = Newtonsoft.Json.JsonConvert.DeserializeObject<PersonInformation>(responseStr);
                }
                return PartialView("_PersonDetailsModal", personInformation);
            }
            catch (Exception)
            {
                return PartialView("_PersonDetailsModal", personInformation);
            }

        }
    }
}