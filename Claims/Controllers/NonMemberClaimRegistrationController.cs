using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Portal.AppClasses;
using Portal.Claims.Dtos;
using Portal.Claims.Enums;
using Portal.Claims.Services.PrepareNonMemberClaim;
using Portal.Claims.Services.SaveClaimVerificationCode;
using Portal.Claims.Services.SaveNonMemberClaim;
using Portal.Claims.Services.VerifyClaimVerificationCode;
using Portal.Controllers.MemberClaims.ViewModels;
using Portal.Services.BankBranches.GetBankBranchesDropDownListService;
using Portal.Services.Banks.GetBanksDropDownListService;
using Portal.Services.Citizenship.GetCitizenshipDropDownElements;
using Portal.Services.City.FindAllCities;
using Portal.Services.ClaimingReasons.GetDropDownSelectList;
using Portal.Services.Claims.Dtos;
using Portal.Services.Claims.FindClaimDuplicateByContributorId;
using Portal.Services.Country.FindAllCountries;
using Portal.Services.Currency.GetCurrencyDropDownElements;
using Portal.Services.Documents;
using Portal.Services.Documents.Dtos;
using Portal.Services.Documents.PrepareClaimSupportingDocuments;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.Employments.Dtos;
using Portal.Services.Employments.FindAllEmployments;
using Portal.Services.EventTypes.FindEventTypesService;
using Portal.Services.Gender.GetGenderDropDownElements;
using Portal.Services.MaritalStatus.GetMaritalStatusesDropDownElements;
using Portal.Services.Nationality.GetNationalityDropDownElements;
using Portal.Services.PayeeRelationshipTypes.GetPayeeRelationshipTypeDropDownElements;
using Portal.Services.PrincipalMember.Dtos;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;
using Portal.Services.Regions.FindRegionsService;
using Portal.Services.Titles.GetTitlesDropDownList;

namespace Portal.Claims.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class NonMemberClaimRegistrationController : Controller
    {
        private readonly IFindRegionsService _findRegionsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IFindAllCitiesService _findAllCitiesService;
        private readonly IFindEventTypesService _findEventTypesService;
        private readonly IFindAllCountriesService _findAllCountriesService;
        private readonly ILogger<NonMemberClaimRegistrationController> _logger;
        private readonly IFindAllEmploymentsService _findAllEmploymentsService;
        private readonly ISaveNonMemberClaimService _saveNonMemberClaimService;
        private readonly IFindPrincipalMemberService _findPrincipalMemberService;
        private readonly IGetBanksDropDownListService _getBanksDropDownListService;
        private readonly IGetDropDownSelectListService _getDropDownSelectListService;
        private readonly IPrepareNonMemberClaimService _prepareNonMemberClaimService;
        private readonly IFindPrincipalMemberAjaxService _findPrincipalMemberAjaxService;
        private readonly ISaveClaimVerificationCodeService _saveClaimVerificationCodeService;
        private readonly IGetGenderDropDownElementsService _getGenderDropDownElementsService;
        private readonly IGetTitlesDropDownElementsService _getTitlesDropDownElementsService;
        private readonly IVerifyClaimVerificationCodeService _verifyClaimVerificationCodeService;
        private readonly IGetCurrencyDropDownElementsService _getCurrencyDropDownElementsService;
        private readonly IGetBankBranchesDropDownListService _getBankBranchesDropDownListService;
        private readonly IGetNationalityDropDownElementsService _getNationalityDropDownElementsService;
        private readonly IGetCitizenshipDropDownElementsService _getCitizenshipDropDownElementsService;
        private readonly IPrepareClaimSupportingDocumentsService _prepareClaimSupportingDocumentsService;
        private readonly IFindClaimDuplicateByContributorIdService _findClaimDuplicateByContributorIdService;
        private readonly IGetMaritalStatusesDropDownElementsService _getMaritalStatusesDropDownElementsService;
        private readonly IGetClaimDocumentNamesByClaimReasonCodeService _getClaimDocumentNamesByClaimReasonCodeService;
        private readonly IGetPayeeRelationshipTypeDropDownElementsService _getPayeeRelationshipTypeDropDownElementsService;

        public NonMemberClaimRegistrationController(
            IFindRegionsService findRegionsService,
            IHttpContextAccessor httpContextAccessor,
            IFindAllCitiesService findAllCitiesService,
            IFindEventTypesService findEventTypesService,
            IFindAllCountriesService findAllCountriesService,
            ISaveNonMemberClaimService saveNonMemberClaimService,
            IFindAllEmploymentsService findAllEmploymentsService,
            ILogger<NonMemberClaimRegistrationController> logger,
            IFindPrincipalMemberService findPrincipalMemberService,
            IGetBanksDropDownListService getBanksDropDownListService,
            IGetDropDownSelectListService getDropDownSelectListService,
            IPrepareNonMemberClaimService prepareNonMemberClaimService,
            IFindPrincipalMemberAjaxService findPrincipalMemberAjaxService,
            ISaveClaimVerificationCodeService saveClaimVerificationCodeService,
            IGetGenderDropDownElementsService getGenderDropDownElementsService,
            IGetTitlesDropDownElementsService getTitlesDropDownElementsService,
            IVerifyClaimVerificationCodeService verifyClaimVerificationCodeService,
            IGetCurrencyDropDownElementsService getCurrencyDropDownElementsService,
            IGetBankBranchesDropDownListService getBankBranchesDropDownListService,
            IGetNationalityDropDownElementsService getNationalityDropDownElementsService,
            IGetCitizenshipDropDownElementsService getCitizenshipDropDownElementsService,
            IPrepareClaimSupportingDocumentsService prepareClaimSupportingDocumentsService,
            IFindClaimDuplicateByContributorIdService findClaimDuplicateByContributorIdService,
            IGetMaritalStatusesDropDownElementsService getMaritalStatusesDropDownElementsService,
            IGetClaimDocumentNamesByClaimReasonCodeService getClaimDocumentNamesByClaimReasonCodeService,
            IGetPayeeRelationshipTypeDropDownElementsService getPayeeRelationshipTypeDropDownElementsService)
        {
            _logger = logger;
            _findRegionsService = findRegionsService;
            _httpContextAccessor = httpContextAccessor;
            _findAllCitiesService = findAllCitiesService;
            _findEventTypesService = findEventTypesService;
            _findAllCountriesService = findAllCountriesService;
            _findAllEmploymentsService = findAllEmploymentsService;
            _saveNonMemberClaimService = saveNonMemberClaimService;
            _findPrincipalMemberService = findPrincipalMemberService;
            _getBanksDropDownListService = getBanksDropDownListService;
            _getBanksDropDownListService = getBanksDropDownListService;
            _getDropDownSelectListService = getDropDownSelectListService;
            _prepareNonMemberClaimService = prepareNonMemberClaimService;
            _findPrincipalMemberAjaxService = findPrincipalMemberAjaxService;
            _saveClaimVerificationCodeService = saveClaimVerificationCodeService;
            _getGenderDropDownElementsService = getGenderDropDownElementsService;
            _getTitlesDropDownElementsService = getTitlesDropDownElementsService;
            _verifyClaimVerificationCodeService = verifyClaimVerificationCodeService;
            _getCurrencyDropDownElementsService = getCurrencyDropDownElementsService;
            _getBankBranchesDropDownListService = getBankBranchesDropDownListService;
            _getNationalityDropDownElementsService = getNationalityDropDownElementsService;
            _getCitizenshipDropDownElementsService = getCitizenshipDropDownElementsService;
            _prepareClaimSupportingDocumentsService = prepareClaimSupportingDocumentsService;
            _findClaimDuplicateByContributorIdService = findClaimDuplicateByContributorIdService;
            _getMaritalStatusesDropDownElementsService = getMaritalStatusesDropDownElementsService;
            _getClaimDocumentNamesByClaimReasonCodeService = getClaimDocumentNamesByClaimReasonCodeService;
            _getPayeeRelationshipTypeDropDownElementsService = getPayeeRelationshipTypeDropDownElementsService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetBeneficiaryBankDetails(BeneficiaryContactDetailsDto beneficiaryContactDetailsDto)
        {
            ISession session = HttpContext.Session;

            const string claimReason = ClaimSessionVariables.ClaimReason;
            bool isDeathClaimReason = session.GetString(claimReason)!.Equals(nameof(ClaimReasonType.Death));

            if (!isDeathClaimReason)
            {
                const string beneficiaryContactDetails = ClaimSessionVariables.BeneficiaryContactDetails;
                string beneficiaryContactDetailsDtoString = JsonConvert.SerializeObject(beneficiaryContactDetailsDto);
                session.SetString(beneficiaryContactDetails, beneficiaryContactDetailsDtoString);
            }

            return View(new BeneficiaryBankDropDownElements
            {
                BanksDropDownElements = _getBanksDropDownListService.GetBanksDropDownList(),
                CurrenciesDropDownElements = _getCurrencyDropDownElementsService.GetCurrencyDropDownElements()
            });
        }

        public IActionResult SaveBeneficiaryZwgBankDetails(
            BeneficiaryBankDetailsRequestDto beneficiaryBankDetailsRequestDto)
        {
            string beneficiaryBankDetailsDtoString = JsonConvert.SerializeObject(beneficiaryBankDetailsRequestDto);
            const string beneficiaryZwgBankDetails = ClaimSessionVariables.BeneficiaryZwgBankDetails;
            HttpContext.Session.SetString(beneficiaryZwgBankDetails, beneficiaryBankDetailsDtoString);

            BeneficiaryBankDropDownElements beneficiaryBankDropDownElements = new ()
            {
                BanksDropDownElements = _getBanksDropDownListService.GetBanksDropDownList(),
                CurrenciesDropDownElements = _getCurrencyDropDownElementsService.GetCurrencyDropDownElements()
            };

            return View("GetBeneficiaryUsdBankDetails", beneficiaryBankDropDownElements);
        }

        public async Task<IActionResult> SaveClaimRegistration()
        {
            NonMemberClaimHeaderRequestDto nonMemberClaimHeaderRequestDto =
                _prepareNonMemberClaimService.PrepareNonMemberClaim(NonMemberClaimRegistrationStages.SAVE_CLAIM);

            InsertNonMemberClaimHeaderResponseDto insertNonMemberClaimHeaderResponseDto =
                await _saveNonMemberClaimService.SaveNonMemberClaim(nonMemberClaimHeaderRequestDto);

            if (insertNonMemberClaimHeaderResponseDto.StatusCode != StatusCodes.Status200OK)
                return View("SaveError", insertNonMemberClaimHeaderResponseDto);

            HttpContext.Session.SetString(ClaimSessionVariables.SsnNumber, "");
            HttpContext.Session.SetString(ClaimSessionVariables.DateOfEvent, "");

            ClaimDuplicateResponseDto claimDuplicateResponseDto = await _findClaimDuplicateByContributorIdService
                .FindClaimDuplicateByContributorId(nonMemberClaimHeaderRequestDto.ContributorIdNumber);

            return claimDuplicateResponseDto.StatusCode == StatusCodes.Status200OK
                ? View(claimDuplicateResponseDto)
                : View("SaveError", insertNonMemberClaimHeaderResponseDto); 
        }

        public IActionResult GetBeneficiaryContactDetails(BeneficiaryPersonalDetailsDto beneficiaryPersonalDetailsDto)
        {
            ISession session = HttpContext.Session;

            if (beneficiaryPersonalDetailsDto.IdNumber != null && beneficiaryPersonalDetailsDto.FirstName != null)
            {
                const string citizenshipCode = ClaimSessionVariables.CitizenshipCode;
                beneficiaryPersonalDetailsDto.CitizenshipCode = session.GetString(citizenshipCode);
                beneficiaryPersonalDetailsDto.Sex = session.GetString(ClaimSessionVariables.Gender);

                const string beneficiaryPersonalDetails = ClaimSessionVariables.BeneficiaryPersonalDetails;
                string beneficiaryPersonalDetailsDtoString = JsonConvert.SerializeObject(beneficiaryPersonalDetailsDto);

                session.SetString(beneficiaryPersonalDetails, beneficiaryPersonalDetailsDtoString);
            }

            return View(new DropDownElements
            {
                AllRegions = _findRegionsService.FindRegion(null),
                AllCities = _findAllCitiesService.FindCities(null),
                AllCountries = _findAllCountriesService.FindCountries(null)
            });
        }

        [HttpPost]
        public JsonResult CreateBeneficiaryBankDetails(
            List<BeneficiaryBankDetailsRequestDto> beneficiaryBankDetailsRequestDtos)
        {
            string beneficiaryBankDetailsDtosString = JsonConvert.SerializeObject(beneficiaryBankDetailsRequestDtos);
            HttpContext.Session.SetString("beneficiary-bank-details", beneficiaryBankDetailsDtosString);

            return Json(beneficiaryBankDetailsDtosString);
        }

        [HttpPost]
        public async Task<JsonResult> SaveClaimVerificationCode(string beneficiaryDetails)
        {
            ApiResponseDto<ClaimVerificationOtpResponseDto> apiResponseDto =
                await _saveClaimVerificationCodeService.SaveClaimVerificationOtpAsync(beneficiaryDetails);
            return Json(apiResponseDto);
        }

        [HttpGet]
        public async Task<JsonResult> VerifyClaimVerificationCode(string enteredOneTimePassword)
        {
            ApiResponseDto<VerificationCodeResponseDto> apiResponseDto =
                await _verifyClaimVerificationCodeService.VerifyClaimVerificationCodeAsync(enteredOneTimePassword);
            return Json(apiResponseDto);
        }

        [HttpGet]
        public JsonResult GetNumberOfBeneficiaryBankDetails()
        {
            string causeOfClaim = HttpContext.Session.GetString("beneficiary-bank-details");
            List<BeneficiaryBankDetailsRequestDto> beneficiaryBankDetailsRequestDtos = causeOfClaim == null
                ? null
                : JsonConvert.DeserializeObject<List<BeneficiaryBankDetailsRequestDto>>(causeOfClaim);

            int numberOfSavedBanks = beneficiaryBankDetailsRequestDtos?.Count ?? 0;

            return Json(numberOfSavedBanks);
        }

        public IActionResult UploadNonMemberClaimRegistrationDocuments(string employmentDetailsDtos)
        {
            employmentDetailsDtos = string.IsNullOrEmpty(employmentDetailsDtos) ? string.Empty : employmentDetailsDtos;
            HttpContext.Session.SetString(ClaimSessionVariables.EmploymentDeclarationsDetails, employmentDetailsDtos);
            _getClaimDocumentNamesByClaimReasonCodeService.GetClaimDocumentNamesByClaimReasonCode();

            return View();
        }

        public IActionResult DisplayPrincipalMemberEmploymentDetails(string ssnNumber, string dateOfEvent)
        {
            string urlReferrer = Request.Headers.Referer!.ToString();

            if (urlReferrer.EndsWith("/NonMemberClaimRegistration/GetPrincipalMemberMainDetails"))
            {
                HttpContext.Session.SetString(ClaimSessionVariables.SsnNumber, ssnNumber);
                HttpContext.Session.SetString(ClaimSessionVariables.DateOfEvent, dateOfEvent);
            }
            else
            {
                ssnNumber = HttpContext.Session.GetString(ClaimSessionVariables.SsnNumber);
                dateOfEvent = HttpContext.Session.GetString(ClaimSessionVariables.DateOfEvent);
            }

            return View(new DisplayBeneficiaryMemberViewModel
            {
                DateOfEvent = dateOfEvent,
                EmploymentViewModels = _findAllEmploymentsService.FindAllEmployments(ssnNumber)
                    .Select(employmentDto => new EmploymentViewModel
                    {
                        TradeName = HashValue(employmentDto.TradeName),
                        EmploymentEndDate = HashValue(employmentDto.EmploymentEndDate),
                        EmploymentStatusDescription = HashValue(employmentDto.EmploymentStatusDescription),
                        StartDate = HashValue(employmentDto.StartDate.ToString("dd/MM/yyyy"))
                    }).ToList()
            });
        }

        private static string HashValue(string variable)
        {
            string variablePrefix;

            if (variable.Length == 0)
            {
                return "";
            }
            if (variable is { Length: 1 })
            {
                return variable;
            }
            if (variable is { Length: 2 })
            {
                return "*" + variable.Substring(1,1);
            }
            switch (variable.Length)
            {
                case 3:
                    variablePrefix = variable.Substring(1, 2);
                    return "*" + variablePrefix;
                case >= 4 and < 5:
                    variablePrefix = variable.Substring(1, 2);
                    return "*" + variablePrefix + "*";
                case >= 5 and < 9:
                    variablePrefix = variable.Substring(3, 2);
                    return "**" + variablePrefix + "**";
                case >= 9 and < 13:
                    variablePrefix = variable.Substring(3, 4);
                    return "***" + variablePrefix + "***";
            }

            variablePrefix = variable.Substring(0, 4);
            string variableSuffix = new('*', variable.Length - 5);
            return variablePrefix + variableSuffix;
        }

        public IActionResult MembershipSelection()
        {
            return View();
        }

        public IActionResult GetBeneficiaryPersonalDetails(
            string documentTitleTypes,
            [FromForm] IFormFileCollection files)
        {
            _prepareClaimSupportingDocumentsService.PrepareClaimSupportingDocuments(documentTitleTypes, files);

            return View(new BeneficiaryPersonalDetailsViewModal
            {
                AllRegions = _findRegionsService.FindRegion(null),
                AllCities = _findAllCitiesService.FindCities(null),
                AllCountries = _findAllCountriesService.FindCountries(null),
                BanksDropDownElements = _getBanksDropDownListService.GetBanksDropDownList(),
                GenderElements = _getGenderDropDownElementsService.GetGenderDropDownElements(),
                TitlesElements = _getTitlesDropDownElementsService.GetTitlesDropDownElements(),
                MaritalStatusesElements =
                    _getMaritalStatusesDropDownElementsService.GetMaritalStatusesDropDownElements(),
                RelationshipTypesElements =
                    _getPayeeRelationshipTypeDropDownElementsService.GetRelationshipTypeDropDownElements(),
                CitizenshipElements = _getCitizenshipDropDownElementsService.GetCitizenshipDropDownElements(),
                CurrenciesDropDownElements = _getCurrencyDropDownElementsService.GetCurrencyDropDownElements(),
                NationalitiesElements = _getNationalityDropDownElementsService.GetNationalityDropDownElements()
            });
        }

        public IActionResult ClaimReason()
        {
            return View(_getDropDownSelectListService.GetDropDownSelectList());
        }

        public IActionResult GetPrincipalMemberIdentification(string claimReason)
        {
            string urlReferrer = Request.Headers["Referer"]!.ToString();
            HttpContext.Session.Remove(ClaimSessionVariables.DateOfEvent);

            if (urlReferrer.EndsWith("/NonMemberClaimRegistration/ClaimReason"))
            {
                HttpContext.Session.SetString(ClaimSessionVariables.ClaimReason, claimReason.Split(" ")[1]);
                HttpContext.Session.SetString(ClaimSessionVariables.ClaimReasonCode, claimReason.Split(" ")[0]);
            }

            return View();
        }

        public async Task<IActionResult> GetPrincipalMemberMainDetails(string idNumber)
        {
            string urlReferrer = Request.Headers.Referer!.ToString();

            if (urlReferrer.EndsWith("/NonMemberClaimRegistration/GetPrincipalMemberIdentification"))
                HttpContext.Session.SetString(ClaimSessionVariables.IdNumber, idNumber);
            else
                idNumber = HttpContext.Session.GetString(ClaimSessionVariables.IdNumber);

            string accessToken = HttpContext.Session.GetString("access_token");

            ClaimDuplicateResponseDto claimDuplicateResponseDto =
                await _findClaimDuplicateByContributorIdService.FindClaimDuplicateByContributorId(idNumber);

            if (claimDuplicateResponseDto.StatusCode.Equals(StatusCodes.Status200OK))
            {
                claimDuplicateResponseDto.DateCreated =
                    claimDuplicateResponseDto.ClaimDuplicate.DateCaptured.ToString("d MMMM yyyy HH:mm:ss")
                        .ToUpper();
                claimDuplicateResponseDto.ClaimDuplicate.ReasonForClaim =
                    claimDuplicateResponseDto.ClaimDuplicate.ReasonForClaim is null
                    ? " "
                    : claimDuplicateResponseDto.ClaimDuplicate.ReasonForClaim.ToUpper();
                return View("ContributorClaimDuplicate", claimDuplicateResponseDto);
            }

            FindPrincipalMemberResponseDto principalMemberResponseDto =
                _findPrincipalMemberService.FindPrincipalMember(idNumber, accessToken);

            if (principalMemberResponseDto.StatusCode.Equals(StatusCodes.Status404NotFound))
            {
                principalMemberResponseDto.PrincipalMemberDetails = new PrincipalMemberDetailsDto
                {
                    IdNumber = idNumber
                };

                return View("PrincipalMemberNotFound", new DisplayPrincipalMemberDetailsViewModel
                {
                    FindPrincipalMemberResponseDto = principalMemberResponseDto
                });
            }

            if (principalMemberResponseDto.StatusCode.Equals(StatusCodes.Status500InternalServerError))
                return View("Error", new DisplayPrincipalMemberDetailsViewModel
                {
                    Regions = null,
                    EventTypes = null,
                    FindPrincipalMemberResponseDto = principalMemberResponseDto
                });

            DateTime birthDate = principalMemberResponseDto.PrincipalMemberDetails.BirthDate;

            int principalMemberAge = DateTime.Now.Year - birthDate.Year;
            string claimingReason = HttpContext.Session.GetString(ClaimSessionVariables.ClaimReason);
            bool isClaimingReasonInvalidity = claimingReason!.Equals(nameof(ClaimReasonType.Invalidity));
            bool isClaimingReasonRetirement = claimingReason!.Equals(nameof(ClaimReasonType.Retirement));

            if (isClaimingReasonInvalidity && principalMemberAge > 60 || isClaimingReasonRetirement && principalMemberAge < 55)
            {
                return View("Error", new DisplayPrincipalMemberDetailsViewModel
                {
                    Regions = null,
                    EventTypes = null,
                    FindPrincipalMemberResponseDto = new FindPrincipalMemberResponseDto
                    {
                        Beneficiaries = null,
                        PrincipalMemberDetails = null,
                        ValidateIdNumberResponseDto = default,
                        StatusCode = StatusCodes.Status500InternalServerError,
                        ResponseMessage = isClaimingReasonRetirement
                            ? "You cannot claim for retirement when your age is less than 55."
                            : "You cannot claim for Invalidity when your age is greater than 60.",
                    }
                });
            }

            string stringifiedPrincipalMember = JsonConvert.SerializeObject(principalMemberResponseDto);
            HttpContext.Session.SetString(ClaimSessionVariables.PrincipalMember, stringifiedPrincipalMember);

            _prepareNonMemberClaimService
                .PrepareNonMemberClaim(NonMemberClaimRegistrationStages.PRINCIPAL_MEMBER_MAIN_DETAILS);

            string dateOfBirth = birthDate.ToString(CultureInfo.InvariantCulture);
            HttpContext.Session.SetString(ClaimSessionVariables.DateOfBirth, dateOfBirth);

            return View(new DisplayPrincipalMemberDetailsViewModel
            {
                Regions = _findRegionsService.FindRegion(accessToken),
                FindPrincipalMemberResponseDto = principalMemberResponseDto,
                EventTypes = _findEventTypesService.FindEventTypes(accessToken)
            });
        }

        [HttpGet]
        public async Task<JsonResult> FindPrincipalMemberAjax(string idNumber, bool isMemberClaimType)
        {
            FindPrincipalMemberResponseDto findPrincipalMemberResponseDto =
                await _findPrincipalMemberAjaxService.FindPrincipalMember(idNumber, null);

            PrincipalMemberDetailsDto principalMemberDetailsDto = findPrincipalMemberResponseDto.PrincipalMemberDetails;

            if (isMemberClaimType)
            {
                BeneficiaryPersonalDetailsDto beneficiaryPersonalDetailsDto = new ()
                {
                    Sex = principalMemberDetailsDto.Sex,
                    Title = principalMemberDetailsDto.Title,
                    LastName = principalMemberDetailsDto.Surname,
                    IdNumber = principalMemberDetailsDto.IdNumber,
                    FirstName = principalMemberDetailsDto.FirstName,
                    OtherNames = principalMemberDetailsDto.OtherNames,
                    PassportNumber = principalMemberDetailsDto.PassportNumber,
                    CitizenshipCode = principalMemberDetailsDto.CitizenshipCode,
                    NationalityCode = principalMemberDetailsDto.NationalityCode,
                    BirthEntryNumber = principalMemberDetailsDto.BirthEntryNumber,
                    RelationshipType = principalMemberDetailsDto.RelationshipType,
                    MaritalStatusCode = principalMemberDetailsDto.MaritalStatusCode,
                    DriversLicenceNumber = principalMemberDetailsDto.DriversLicenceNumber,
                    DateOfBirth = principalMemberDetailsDto.BirthDate.ToString(CultureInfo.InvariantCulture),
                };

                string beneficiaryPersonalDetailsString = JsonConvert.SerializeObject(beneficiaryPersonalDetailsDto);
                const string beneficiaryPersonalDetails = ClaimSessionVariables.BeneficiaryPersonalDetails;
                HttpContext.Session.SetString(beneficiaryPersonalDetails, beneficiaryPersonalDetailsString);
            }

            return Json(findPrincipalMemberResponseDto);
        }

        [HttpPost]
        public JsonResult ResolveSelectedRelationshipHasChild(string selectedRelationship, bool hasChildDependent)
        {
            HttpContext.Session.SetString(ClaimSessionVariables.SelectedRelationship, selectedRelationship);
            HttpContext.Session.SetString(ClaimSessionVariables.HasChildDependent, hasChildDependent.ToString());

            return Json(true);
        }

        [HttpPost]
        public JsonResult UploadSpouseDetails(SpouseDetailsDto spouseDetailsDto)
        {
            return Json(spouseDetailsDto);
        }

        [HttpPost]
        public JsonResult PrepareDocumentTypeTitle(string documentTitleTypeDtos)
        {
            _httpContextAccessor.HttpContext!.Session
                .SetString(ClaimSessionVariables.DocumentTitleTypes, documentTitleTypeDtos);

            return Json(documentTitleTypeDtos);
        }

        public IActionResult Close()
        {
            throw new NotImplementedException();
        }

        public JsonResult SetGenderValue(string gender)
        {
            const string pattern = @"\((.*?)\)"; // anything between ()

            Match match = Regex.Match(gender, pattern);
            if (match.Success)
            {
                gender = match.Groups[1].Value;
            }

            HttpContext.Session.SetString("gender", gender);
            return Json(gender);
        }

        public JsonResult SetCitizenshipValue(string citizenshipCode)
        {
            HttpContext.Session.SetString("citizenship-code", citizenshipCode);
            return Json(citizenshipCode);
        }

        public IActionResult SubmitClaimRegistration()
        {
            return null;
        }

        public IActionResult GetLastBornChildDetails()
        {
            return View(new BeneficiaryPersonalDetailsViewModal
            {
                GenderElements = _getGenderDropDownElementsService.GetGenderDropDownElements(),
                TitlesElements = _getTitlesDropDownElementsService.GetTitlesDropDownElements(),
                MaritalStatusesElements =
                    _getMaritalStatusesDropDownElementsService.GetMaritalStatusesDropDownElements(),
                RelationshipTypesElements =
                    _getPayeeRelationshipTypeDropDownElementsService.GetRelationshipTypeDropDownElements(),
                CitizenshipElements = _getCitizenshipDropDownElementsService.GetCitizenshipDropDownElements(),
                NationalitiesElements = _getNationalityDropDownElementsService.GetNationalityDropDownElements()
            });
        }

        public IActionResult SelectClaimToSubmit()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetBankBranches(string bankCode, bool finished)
        {
            const string pattern = @"\((.*?)\)";

            Match match = Regex.Match(bankCode, pattern);
            if (match.Success)
            {
                bankCode = match.Groups[1].Value;
            }

            if (finished)
            {
                string principalMemberString = JsonConvert.SerializeObject(bankCode);
                HttpContext.Session.SetString(ClaimSessionVariables.PrincipalMember, principalMemberString);

                _prepareNonMemberClaimService
                    .PrepareNonMemberClaim(NonMemberClaimRegistrationStages.PRINCIPAL_MEMBER_MAIN_DETAILS);
            }

            return Json(_getBankBranchesDropDownListService.GetBankBranchesDropDownList(null, bankCode));
        }

        [HttpPost]
        public JsonResult ValidateIdNumber(string idNumber)
        {
            try
            {
                string formatedIdNumber = new IdNumber().FormatedIdNumber(idNumber.Trim());
                return Json( new ApiResponseDto<string>
                {
                    Success = true,
                    Data = formatedIdNumber,
                    StatusCode = StatusCodes.Status200OK,
                    ResponseMessage = "ID Number was successfully validated."
                });
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return Json( new ApiResponseDto<string>
                {
                    Data = null,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "The supplied ID Number is not valid."
                });
            }
        }

        [HttpPost]
        public JsonResult ValidateSsrNumber(string ssrNumber)
        {
            try
            {
                bool isValidSsrNumber = new SsrNumber().IsValidSsr(ssrNumber.Trim().ToUpper());
                return Json( new ApiResponseDto<bool>
                {
                    Data = isValidSsrNumber,
                    Success = isValidSsrNumber,
                    StatusCode = isValidSsrNumber
                        ? StatusCodes.Status200OK
                        : StatusCodes.Status500InternalServerError,
                    ResponseMessage = isValidSsrNumber
                        ? "SSR Number was successfully validated."
                        : "The supplied SSR Number is not valid."
                });
            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message);
                return Json( new ApiResponseDto<bool>
                {
                    Data = false,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "Error occurred whilst validating the SSR Number."
                });
            }
        }
    }
}
