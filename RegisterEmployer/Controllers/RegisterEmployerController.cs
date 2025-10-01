using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Portal.EventLog.Services;
using Portal.Models;
using Microsoft.AspNetCore.Http;
using Portal.RegisterEmployer.Models;
using Portal.RegisterEmployer.Services.Find;
using Portal.RegisterEmployer.Services.Save;
using Portal.RegisterEmployer.Services.ValidateMinimumWage;
using Portal.SelectLists.Services.Find;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.RegisterEmployer.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class RegisterEmployerController : Controller
    {
        private readonly IFindSelectListService _findSelectListService;
        private readonly IRegisterEmployerService _registerEmployerService;
        private readonly IValidateMinimumWageService _validateMinimumWageService;
        private readonly IFindDuplicateLegalTradeNameService _findDuplicateLegalTradeNameService;
        private readonly IFindEmployerRegistrationDocumentsService _findEmployerRegistrationDocumentsService;

        public RegisterEmployerController(
            IFindSelectListService findSelectListService,
            IRegisterEmployerService registerEmployerService, 
            IValidateMinimumWageService validateMinimumWageService,
            IFindDuplicateLegalTradeNameService findDuplicateLegalTradeNameService,
            IFindEmployerRegistrationDocumentsService findEmployerRegistrationDocumentsService)
        {
            _findSelectListService = findSelectListService;
            _registerEmployerService = registerEmployerService;
            _validateMinimumWageService = validateMinimumWageService;
            _findDuplicateLegalTradeNameService = findDuplicateLegalTradeNameService;
            _findEmployerRegistrationDocumentsService = findEmployerRegistrationDocumentsService;
        }

        private async Task LoadMainDetailsSelectLists()
        {
            ViewBag.companyTypeSelectList = new SelectList(
                await _findSelectListService
                    .GetCompanyType(), "CompanyTypeCode", "CompanyTypeDescription");
            ViewBag.currencySelectList = new SelectList(
                await _findSelectListService
                    .GetActiveAndInactiveCurrencies(), "CurrencyName", "CurrencyName");
            ViewBag.industryCodeSelectList = new SelectList(
                await _findSelectListService.GetIndustry(), "IndustryCode", "IndustryName");
        }
        private async Task LoadContactDetailsSelectLists()
        {
            ViewBag.physicalcountrySelectList = new SelectList(
               await _findSelectListService.GetCountries(), "Code", "Description");
            ViewBag.postalCountrySelectList = new SelectList(
                await _findSelectListService.GetCountries(), "Code", "Description");
            ViewBag.physicalTownSelectList = new SelectList(
               await _findSelectListService.GetCities(), "CityCode", "CityName");
            ViewBag.postalTownSelectList = new SelectList(
                await _findSelectListService.GetCities(), "CityCode", "CityName");
            ViewBag.physicalRegionSelectList = new SelectList(
                await _findSelectListService.GetRegions(), "code", "codeDescription");
            ViewBag.postalRegionSelectList = new SelectList(
                await _findSelectListService.GetRegions(), "code", "codeDescription");
        }
        private async Task LoadBankingDetatailsSelectLists()
        {
            ViewBag.bankSelectList = new SelectList(
             await _findSelectListService.GetBanks(), "Code", "CodeDescription");
        }
        private async Task LoadBankingDetatailsSelectLists(BankingDetails bankingDetails)
        {
            ViewBag.bankSelectList = new SelectList(
             await _findSelectListService.GetBanks(), "Code", "CodeDescription", bankingDetails.BankName);
            ViewBag.bankBranchSelectList = new SelectList(
                await _findSelectListService.GetBankBranches(bankingDetails.BankName), "Code", "CodeDescription");
        }
        private async Task LoadContactPersonOrDirectorDetatailsSelectLists()
        {
            ViewBag.isDirectorSelectList = new SelectList(
              _findSelectListService.GetYesOrNoOption(), "Value", "Text");
            ViewBag.isContactPersonSelectList = new SelectList(
              _findSelectListService.GetYesOrNoOption(), "Value", "Text");

            ViewBag.directorTypeSelectList = new SelectList(
              await _findSelectListService.GetDirectorType(), "Code", "CodeDescription");

            ViewBag.titleSelectList = new SelectList(
             await _findSelectListService.GetTitles(), "TitleCode", "TitleDescription");

            ViewBag.genderSelectList = new SelectList(
            await _findSelectListService.GetGender(), "Code", "CodeDescription");

            ViewBag.maritalStatusSelectList = new SelectList(
            await _findSelectListService.GetMaritalStatuses(), "Code", "CodeDescription");

            ViewBag.citizenshipSelectList = new SelectList(
           await _findSelectListService.GetCitizenship(), "CitizenshipCode", "CitizenshipDescription");

            ViewBag.nationalitySelectList = new SelectList(
            await _findSelectListService.GetNationalities(), "NationalityCode", "NationalityDescription");

            ViewBag.physicalcountrySelectList = new SelectList(
              await _findSelectListService.GetCountries(), "Code", "Description");
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> getBranchAsync(string bankcode)
        {
            return Json(new SelectList(
                    await _findSelectListService.GetBankBranches(bankcode), "Code", "CodeDescription"));
        }
        private void KeepData()
        {
            if (TempData["MainDetails"] != null) TempData.Keep("MainDetails");
            if (TempData["ContactDetails"] != null) TempData.Keep("ContactDetails");
            if (TempData["BankingDetails"] != null) TempData.Keep("BankingDetails");
            if (TempData["ContactPersonAndDirectorsDetails"] != null) TempData.Keep("ContactPersonAndDirectorsDetails");
        }

        private void ClearData()
        {
            TempData["MainDetails"] = null;
            TempData["ContactDetails"] = null;
            TempData["BankingDetails"] = null;
            TempData["ContactPersonAndDirectorsDetails"] = null;
        }

        [HttpGet]
        public async Task<IActionResult> MainDetailsAsync()
        {
            KeepData();
            await LoadMainDetailsSelectLists();
            if (TempData["MainDetails"] == null) {
                return View();
            }
            else
            {
                MainDetail mainDetail = JsonConvert.DeserializeObject<MainDetail>(TempData["MainDetails"].ToString());
                return View(mainDetail);
            }
        }

        [HttpPost]
        public async Task<IActionResult> MainDetailsAsync(MainDetail mainDetails)
        {
            KeepData();
            if (await _findDuplicateLegalTradeNameService.IsExistant(mainDetails.LegalName, mainDetails.TradeName) == true)
            {
                ModelState.AddModelError("LegalName", "Legal Name and Trade Name already registered.");
                ModelState.AddModelError("TradeName", "Legal Name and Trade Name already registered.");
            }
            if (ModelState.IsValid)
            {
                TempData["MainDetails"] = JsonConvert.SerializeObject(mainDetails);
                return RedirectToAction("ContactDetails");
            }
            else
            {
                await LoadMainDetailsSelectLists();
                return View("MainDetails", mainDetails);
            }
        }

        [HttpPost]
        public async Task<JsonResult> ValidateMinimumWage(ValidateMinimumWageRequestDto validateMinimumWageRequestDto)
        {
            ValidateMinimumWageResponseDto validateMinimumWageResponseDto =
                await _validateMinimumWageService.ValidateMinimumWage(validateMinimumWageRequestDto);
            return Json(validateMinimumWageResponseDto);
        }

        [HttpGet]
        public async Task<IActionResult> ContactDetailsAsync()
        {
            await LoadContactDetailsSelectLists();
            KeepData();
            if (TempData["ContactDetails"] == null)
            {
                return View();
            }
            else
            {
                ContactDetails contactDetails = JsonConvert.DeserializeObject<ContactDetails>(TempData["ContactDetails"].ToString());
                return View(contactDetails);
            }

        }

        [HttpPost]
        public async Task<IActionResult> ContactDetailsAsync(ContactDetails contactDetails)
        {
            KeepData();
            if (ModelState.IsValid)
            {
                TempData["ContactDetails"] = JsonConvert.SerializeObject(contactDetails);
                return RedirectToAction("BankingDetails");
            }
            else
            {
                await LoadContactDetailsSelectLists();
                return View("ContactDetails", contactDetails);
            }
        }

        [HttpGet]
        public async Task<IActionResult> BankingDetailsAsync()
        {
            await LoadBankingDetatailsSelectLists();
            KeepData();
            if (TempData["BankingDetails"] == null)
            {
                return View();
            }
            else
            {
                BankingDetails bankingDetails = JsonConvert.DeserializeObject<BankingDetails>(TempData["BankingDetails"].ToString());
                await LoadBankingDetatailsSelectLists(bankingDetails);
                return View(bankingDetails);
            }
        }

        [HttpPost]
        public async Task<IActionResult> BankingDetailsAsync(BankingDetails bankingDetails)
        {
            KeepData();
            if (ModelState.IsValid)
            {
                TempData["BankingDetails"] = JsonConvert.SerializeObject(bankingDetails);
                return RedirectToAction("ContactPersonAndDirectorsDetails");
            }
            else
            {
                await LoadBankingDetatailsSelectLists();
                return View("BankingDetails", bankingDetails);
            }
        }

        [HttpGet]
        public IActionResult ContactPersonAndDirectorsDetails()
        {
            KeepData();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> AddAsync()
        {
            KeepData();
            await LoadContactPersonOrDirectorDetatailsSelectLists();
            return PartialView("_AddContactPersonOrDirectorPartial");
        }

        private DateTime GetCompanyStartDate()
        {
            if (TempData["MainDetails"] != null)
            {
                MainDetail mainDetail = JsonConvert.DeserializeObject<MainDetail>(TempData["MainDetails"].ToString());
                return mainDetail.CommencementDate;
            }
            else
            {
                return DateTime.Today;
            }
        }

        private int GenerateNewId(IList<ContactPersonOrDirector> myList)
        {
            if (myList.Count <= 0) return 1;
            else
            {
                ContactPersonOrDirector record = myList.OrderByDescending(x => x.Id).ToList().FirstOrDefault();
                return record.Id + 1;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> AddAsync(ContactPersonOrDirector contactPersonOrDirector)
        {
            KeepData();
            DateTime companyStartDate = GetCompanyStartDate();
            if (contactPersonOrDirector.StartDate > companyStartDate)
                ModelState.AddModelError("StartDate", "Start date cannot be less than company commencement date of " + companyStartDate.ToString("dd/MM/yyyy"));
            if(contactPersonOrDirector.IsDirector != null) { 
            if(contactPersonOrDirector.IsDirector.Equals("Y") && contactPersonOrDirector.DirectorType.Equals("-1"))
                ModelState.AddModelError("DirectorType", "Director Type is required.");
            }
            if (ModelState.IsValid)
            {
                IList<ContactPersonOrDirector> contactDetails = new List<ContactPersonOrDirector>();
                if (TempData["ContactPersonAndDirectorsDetails"] != null)
                {
                    contactDetails = JsonConvert.DeserializeObject<List<ContactPersonOrDirector>>(TempData["ContactPersonAndDirectorsDetails"].ToString());
                }

                contactPersonOrDirector.Id = GenerateNewId(contactDetails);
                contactDetails.Add(contactPersonOrDirector);
                TempData["ContactPersonAndDirectorsDetails"] = JsonConvert.SerializeObject(contactDetails);
            }
            else
            {
                await LoadContactPersonOrDirectorDetatailsSelectLists();
                return PartialView("_AddContactPersonOrDirectorPartial", contactPersonOrDirector);
            }
            return PartialView("_AddContactPersonOrDirectorPartial");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAsync(int Id)
        {
            KeepData();
            if (TempData["ContactPersonAndDirectorsDetails"] != null)
            {
                IList<ContactPersonOrDirector> contactDetails = new List<ContactPersonOrDirector>();
                await LoadContactPersonOrDirectorDetatailsSelectLists();
                contactDetails = JsonConvert.DeserializeObject<List<ContactPersonOrDirector>>(TempData["ContactPersonAndDirectorsDetails"].ToString());
                ContactPersonOrDirector person = contactDetails.Where(x => x.Id == Id).ToList().FirstOrDefault();
                return PartialView("_UpdateContactPersonOrDirectorPartial", person);
            }
            else
            {
                return RedirectToAction("ContactPersonAndDirectorsDetails");
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> UpdateAsync(ContactPersonOrDirector contactPersonOrDirector)
        {
            KeepData();
            if (contactPersonOrDirector.StartDate < GetCompanyStartDate())
                ModelState.AddModelError("StartDate", "Start date cannot be less than company commencement date.");

            if (contactPersonOrDirector.IsDirector != null)
            {
                if (contactPersonOrDirector.IsDirector.Equals("Y") && contactPersonOrDirector.DirectorType.Equals("-1"))
                    ModelState.AddModelError("DirectorType", "Director Type is required.");
            }

            if (ModelState.IsValid)
            {
                IList<ContactPersonOrDirector> contactDetails = new List<ContactPersonOrDirector>();
                if (TempData["ContactPersonAndDirectorsDetails"] != null)
                {
                    contactDetails = JsonConvert.DeserializeObject<List<ContactPersonOrDirector>>(TempData["ContactPersonAndDirectorsDetails"].ToString());
                }

                IList<ContactPersonOrDirector> excludededList = contactDetails.Where(x => x.Id != contactPersonOrDirector.Id).ToList();
                excludededList.Add(contactPersonOrDirector);
                TempData["ContactPersonAndDirectorsDetails"] = JsonConvert.SerializeObject(excludededList);
            }
            else
            {
                await LoadContactPersonOrDirectorDetatailsSelectLists();
                return PartialView("_UpdateContactPersonOrDirectorPartial", contactPersonOrDirector);
            }
            return PartialView("_UpdateContactPersonOrDirectorPartial");
        }

        [HttpGet]
        public IActionResult Delete(int Id)
        {
            KeepData();
            if (TempData["ContactPersonAndDirectorsDetails"] != null)
            {
                IList<ContactPersonOrDirector> contactDetails = new List<ContactPersonOrDirector>();
                contactDetails = JsonConvert.DeserializeObject<List<ContactPersonOrDirector>>(TempData["ContactPersonAndDirectorsDetails"].ToString());
                ContactPersonOrDirector person = contactDetails.Where(x => x.Id == Id).ToList().FirstOrDefault();
                return PartialView("_DeleteContactPersonOrDirectorPartial", person);
            }
            else
            {
                return RedirectToAction("ContactPersonAndDirectorsDetails");
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public IActionResult Delete(ContactPersonOrDirector contactPersonOrDirector)
        {
            KeepData();
            IList<ContactPersonOrDirector> contactDetails = new List<ContactPersonOrDirector>();
            if (TempData["ContactPersonAndDirectorsDetails"] != null)
            {
                contactDetails = JsonConvert.DeserializeObject<List<ContactPersonOrDirector>>(TempData["ContactPersonAndDirectorsDetails"].ToString());
                IList<ContactPersonOrDirector> excludededList = contactDetails.Where(x => x.Id != contactPersonOrDirector.Id).ToList();
                TempData["ContactPersonAndDirectorsDetails"] = JsonConvert.SerializeObject(excludededList);
            }
            ModelState.Clear();
            return PartialView("_DeleteContactPersonOrDirectorPartial");
        }

        private int GetNumberPerRole(IList<ContactPersonOrDirector> contactDetails, string Role)
        {
            IList<ContactPersonOrDirector> listOfPeople = new List<ContactPersonOrDirector>();
            if (Role.Equals("Director"))
                listOfPeople = contactDetails.Where(x => x.IsDirector.Equals("Y")).ToList();
            else if (Role.Equals("ContactPerson"))
                listOfPeople = contactDetails.Where(x => x.IsContactPerson.Equals("Y")).ToList();
            else
                listOfPeople = contactDetails.Where(x => x.IsContactPerson.Equals("Z")).ToList();
            return listOfPeople.Count;
        }

        [HttpGet]
        public async Task<IActionResult> SupportingDocumentsAsync()
        {
            KeepData();
            IList<ContactPersonOrDirector> contactDetails = new List<ContactPersonOrDirector>();
            if (TempData["ContactPersonAndDirectorsDetails"] != null)
            {
                contactDetails = JsonConvert.DeserializeObject<List<ContactPersonOrDirector>>(TempData["ContactPersonAndDirectorsDetails"].ToString());
            }

            bool hasErrors = false;
            if (GetNumberPerRole(contactDetails, "Director") < 1)
            {
                ViewBag.Director = "Must provide at least 1 Directors.";
                hasErrors = true;
            }

            if (GetNumberPerRole(contactDetails, "ContactPerson") < 1)
            {
                ViewBag.ContactPerson = "Must provide at least 1 Contact Person.";
                hasErrors = true;
            }

            if (hasErrors == true) return View("ContactPersonAndDirectorsDetails");
            else {

                List<EmployerDocument> registrationDocuments = await _findEmployerRegistrationDocumentsService.GetEmployerDocumentNamesAsync();

                SupportingDocuments employerRegistration = new()
                {
                    EmployerDocuments = registrationDocuments
                };
                return View(employerRegistration);
            }
                //return View();
        }

        [HttpGet]
        public IActionResult Close()
        {
            ClearData();
            return RedirectToPage("/Account/Login", new { area = "Identity" });
        }

        [HttpPost]
        public async Task<IActionResult> SupportingDocumentsAsync(SupportingDocuments supportingDocuments)
        {
            KeepData();
            if (ModelState.IsValid)
            {
                if (TempData["MainDetails"] == null) return RedirectToAction("MainDetails");
                if (TempData["ContactDetails"] == null) return RedirectToAction("ContactDetails");
                if (TempData["BankingDetails"] == null) return RedirectToAction("BankingDetails");
                if (TempData["ContactPersonAndDirectorsDetails"] == null) return RedirectToAction("ContactPersonAndDirectorsDetails"); 

                MainDetail mainDetail = JsonConvert.DeserializeObject<MainDetail>(TempData["MainDetails"].ToString());
                ContactDetails contactDetails = JsonConvert.DeserializeObject<ContactDetails>(TempData["ContactDetails"].ToString());
                BankingDetails bankingDetails = JsonConvert.DeserializeObject<BankingDetails>(TempData["BankingDetails"].ToString());
                List<ContactPersonOrDirector> contactPersonOrDirectors = JsonConvert.DeserializeObject<List<ContactPersonOrDirector>>(TempData["ContactPersonAndDirectorsDetails"].ToString());
                StatusResponse statusResponse = await _registerEmployerService.RegisterEmployer(mainDetail, contactDetails, bankingDetails, contactPersonOrDirectors, supportingDocuments);
                if (statusResponse.IsSuccessful == false) ModelState.AddModelError("", statusResponse.Message);
                else
                {
                    ViewBag.Result = statusResponse.Message;
                    ClearData();
                    return View("Result");
                }              
            }
            return View("SupportingDocuments", supportingDocuments);
        }

    }
 }
