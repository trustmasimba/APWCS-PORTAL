using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Portal.Claims.Dtos;
using Portal.Claims.Enums;
using Portal.Controllers.MemberClaims.ViewModels;
using Portal.Services.BankBranches.GetBankBranchesDropDownListService;
using Portal.Services.Banks.GetBanksDropDownListService;
using Portal.Services.CitiesDropDownElements;
using Portal.Services.Claims.Dtos;
using Portal.Services.Claims.SaveClaimService;
using Portal.Services.Claims.SaveMemberClaimService;
using Portal.Services.CountriesDropDownElements;
using Portal.Services.Currency.GetCurrencyDropDownElements;
using Portal.Services.Documents.GetClaimDocumentsByReason;
using Portal.Services.Employments.Dtos;
using Portal.Services.Employments.FindAllEmployments;
using Portal.Services.EventTypes.FindEventTypesService;
using Portal.Services.PreparedMemberClaimObject;
using Portal.Services.PrincipalMember.Dtos;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;
using Portal.Services.Regions.FindRegionsService;

namespace Portal.Controllers.MemberClaims
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ReasonForClaimingController : BaseController
    {
        private readonly IFindRegionsService _findRegionsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IFindEventTypesService _findEventTypesService;
        private readonly ICitiesDropDownElementsService _citiesDropDownElementsService;
        private readonly IFindAllEmploymentsService _findAllEmploymentsService;
        private readonly IGetClaimDocumentsByReasonService _getClaimDocumentsByReasonService;
        private readonly IFindPrincipalMemberService _findPrincipalMemberService;
        private readonly IGetCurrencyDropDownElementsService _getCurrencyDropDownElementsService;
        private readonly ICountriesDropDownElementsService _countriesDropDownElementsService;
        private readonly IGetBanksDropDownListService _findGetBanksDropDownListService;
        private readonly IGetBankBranchesDropDownListService _getBankBranchesDropDownListService;
        private readonly IPreparedMemberClaimObjectService _preparedMemberClaimObjectService;
        private readonly ISaveMemberClaimService _saveMemberClaimService;

        public ReasonForClaimingController(
            IFindEventTypesService findEventTypesService,
            IFindAllEmploymentsService findAllEmploymentsService,
            IFindPrincipalMemberService findPrincipalMemberService,
            IFindRegionsService findRegionsService,
            IHttpContextAccessor httpContextAccessor,
            ICountriesDropDownElementsService countriesDropDownElementsService,
            ICitiesDropDownElementsService citiesDropDownElementsService,
            IGetBanksDropDownListService findGetBanksDropDownListService, 
            IGetBankBranchesDropDownListService getBankBranchesDropDownListService,
            IGetCurrencyDropDownElementsService getCurrencyDropDownElementsService, 
            IGetClaimDocumentsByReasonService getClaimDocumentsByReasonService, 
            IPreparedMemberClaimObjectService preparedMemberClaimObjectService,
            ISaveMemberClaimService saveMemberClaimService)
        {
            _findEventTypesService = findEventTypesService;
            _findAllEmploymentsService = findAllEmploymentsService;
            _findPrincipalMemberService = findPrincipalMemberService;
            _findRegionsService = findRegionsService;
            _httpContextAccessor = httpContextAccessor;
            _countriesDropDownElementsService = countriesDropDownElementsService;
            _citiesDropDownElementsService = citiesDropDownElementsService;
            _findGetBanksDropDownListService = findGetBanksDropDownListService;
            _getBankBranchesDropDownListService = getBankBranchesDropDownListService;
            _getCurrencyDropDownElementsService = getCurrencyDropDownElementsService;
            _getClaimDocumentsByReasonService = getClaimDocumentsByReasonService;
            _preparedMemberClaimObjectService = preparedMemberClaimObjectService;
            _saveMemberClaimService = saveMemberClaimService;
        }

        public IActionResult ReasonForClaiming(string idNumber)
        {
            HttpContext.Session.SetString("IdNumber", idNumber);

            string accessToken = HttpContext.Session.GetString("access_token");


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

            return View(new DisplayPrincipalMemberDetailsViewModel
            {
                FindPrincipalMemberResponseDto = principalMemberResponseDto,
                EventTypes = _findEventTypesService.FindEventTypes(accessToken)
            });
        }

        public IActionResult ViewPrincipalMemberDetails(string causeOfClaim)
        {
            string accessToken = HttpContext.Session.GetString("access_token");

            string idNumber = HttpContext.Session.GetString("IdNumber");
            
            HttpContext.Session.SetString("cause-of-claim", causeOfClaim.Split(" ")[1]);
            HttpContext.Session.SetString("cause-of-claim-code", causeOfClaim.Split(" ")[0]);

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
            
            string stringifiedPrincipalMemberDto = JsonConvert.SerializeObject(principalMemberResponseDto);
            HttpContext.Session.SetString(ClaimSessionVariables.PrincipalMember, stringifiedPrincipalMemberDto);

            List<string> claimDocumentNames =
                _getClaimDocumentsByReasonService.GetClaimDocumentsByReason(causeOfClaim);

            IEnumerable<SelectListItem> citiesDropDownElements =
                _citiesDropDownElementsService.GetCitiesDropDownElements(null);

            IEnumerable<SelectListItem> countriesDropDownElements =
                _countriesDropDownElementsService.GetCountriesDropDownElements(null);

            List<EmploymentDto> employmentDtos =
                _findAllEmploymentsService.FindAllEmployments(principalMemberResponseDto.PrincipalMemberDetails
                    .SsnNumber);

            List<SelectListItem> currencyDropDownElements = 
                _getCurrencyDropDownElementsService.GetCurrencyDropDownElements();

            IEnumerable<SelectListItem> findGetBanksDropDownList =
                _findGetBanksDropDownListService.GetBanksDropDownList();
            
            return View(new DisplayPrincipalMemberDetailsViewModel
            {
                Banks = findGetBanksDropDownList,
                Cities = citiesDropDownElements,
                ClaimDocumentNames = claimDocumentNames,
                CurrencyCodes = currencyDropDownElements,
                EmploymentDtos = employmentDtos,
                SelectedCauseOfClaim = causeOfClaim,
                Countries = countriesDropDownElements,
                Regions = _findRegionsService.FindRegion(null),
                FindPrincipalMemberResponseDto = principalMemberResponseDto,
                EventTypes = _findEventTypesService.FindEventTypes(accessToken)
            });
        }
        
        [HttpPost]
        public JsonResult CreateBeneficiaryBankDetails(List<BeneficiaryBankDetailsRequestDto> beneficiaryBankDetailsRequestDtos)
        {
            string stringifiedBeneficiaryBankDetailsRequestDtos =
                JsonConvert.SerializeObject(beneficiaryBankDetailsRequestDtos);
            HttpContext.Session.SetString("beneficiary-bank-details", stringifiedBeneficiaryBankDetailsRequestDtos);

            return Json(stringifiedBeneficiaryBankDetailsRequestDtos);
        }

        //[HttpGet]
        //public JsonResult GetNumberOfBeneficiaryBankDetails()
        //{
        //    string causeOfClaim = HttpContext.Session.GetString("beneficiary-bank-details");
        //    List<BeneficiaryBankDetailsRequestDto> beneficiaryBankDetailsRequestDtos = causeOfClaim == null
        //        ? null
        //        : JsonConvert.DeserializeObject<List<BeneficiaryBankDetailsRequestDto>>(causeOfClaim);

        //    int numberOfSavedBanks = beneficiaryBankDetailsRequestDtos == null
        //        ? 0
        //        : beneficiaryBankDetailsRequestDtos.Count;

        //    return Json(numberOfSavedBanks);
        //}


        [HttpGet]
        public JsonResult GetBankBranches(string bankCode, bool finished)
        {
            if (finished)
            {
                string stringifiedPrincipalMember = JsonConvert.SerializeObject(bankCode);
                HttpContext.Session.SetString(ClaimSessionVariables.PrincipalMember, stringifiedPrincipalMember);
            }
            return Json(_getBankBranchesDropDownListService.GetBankBranchesDropDownList(null, bankCode));
        }

        public async Task<IActionResult> SaveMemberClaim(
            [FromForm] IFormFileCollection files, 
            SaveMemberClaimRequestDto saveMemberClaimRequestDto)
        {
            saveMemberClaimRequestDto.Files = files;

            SaveClaimRequestDto saveClaimRequestDto = _preparedMemberClaimObjectService
                .PreparedMemberClaimObject(_httpContextAccessor.HttpContext, saveMemberClaimRequestDto);

            SaveClaimResponseDto saveClaimResponseDto =
                await _saveMemberClaimService.SaveMemberClaim(saveClaimRequestDto);

            if (saveClaimResponseDto.StatusCode.Equals(StatusCodes.Status409Conflict))
            {
                return View("DuplicateClaimFound", saveClaimResponseDto);
            } 
            else if (saveClaimResponseDto.StatusCode != StatusCodes.Status200OK)
            {
                return View("SaveMemberClaimError", saveClaimResponseDto);
            }
            
            return View(saveClaimResponseDto);
        }
    }
}