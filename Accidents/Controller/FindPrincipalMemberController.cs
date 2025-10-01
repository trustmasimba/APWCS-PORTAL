using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Accidents.Services.FindCurrencyCodes;
using Portal.Accidents.Services.FindOccupationCodes;
using Portal.Controllers.MemberClaims;
using Portal.Controllers.MemberClaims.ViewModels;
using Portal.Services.EventTypes.FindEventTypesService;
using Portal.Services.PreparedClaim.AddPrincipalMemberService;
using Portal.Services.PrincipalMember.Dtos;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;
using Portal.Services.PrincipalMember.ValidatePrincipalMemberService;
using Portal.Services.Regions.FindRegionsService;

namespace Portal.Accidents.Controller
{
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class FindPrincipalMemberController : BaseController
    {
        private readonly IFindRegionsService _findRegionsService;
        private readonly IFindEventTypesService _findEventTypesService;
        private readonly IFindCurrencyCodesService _findCurrencyCodesService;
        private readonly IAddPrincipalMemberService _addPrincipalMemberService;
        private readonly IFindOccupationCodesService _findOccupationCodesService;
        private readonly IFindPrincipalMemberService _findPrincipalMemberService;
        private readonly IValidatePrincipalMemberService _validatePrincipalMemberService;

        public FindPrincipalMemberController(
            IFindRegionsService findRegionsService,
            IFindEventTypesService findEventTypesService,
            IFindCurrencyCodesService findCurrencyCodesService,
            IAddPrincipalMemberService addPrincipalMemberService,
            IFindPrincipalMemberService findPrincipalMemberService,
            IFindOccupationCodesService findOccupationCodesService,
            IValidatePrincipalMemberService validatePrincipalMemberService)
        {
            _findRegionsService = findRegionsService;
            _findEventTypesService = findEventTypesService;
            _findCurrencyCodesService = findCurrencyCodesService;
            _addPrincipalMemberService = addPrincipalMemberService;
            _findOccupationCodesService = findOccupationCodesService;
            _findPrincipalMemberService = findPrincipalMemberService;
            _validatePrincipalMemberService = validatePrincipalMemberService;
        }

        public IActionResult ViewPrincipalMemberDetails(string idNumber)
        {
            string accessToken = HttpContext.Session.GetString("access_token");

            FindPrincipalMemberResponseDto principalMemberResponseDto =
                _findPrincipalMemberService.FindPrincipalMember(idNumber, accessToken);

            if (principalMemberResponseDto.StatusCode.Equals(StatusCodes.Status404NotFound))
            {
                principalMemberResponseDto.PrincipalMemberDetails = new PrincipalMemberDetailsDto
                {
                    IdNumber = idNumber
                };

                return View("~/Views/DisplayPrincipalMemberDetails/PrincipalMemberNotFound.cshtml",
                    new DisplayPrincipalMemberDetailsViewModel
                    {
                        FindPrincipalMemberResponseDto = principalMemberResponseDto
                    });
            }

            if (!_validatePrincipalMemberService.IsRelatedToPrincipalMember(accessToken, principalMemberResponseDto))
                return View("~/Views/DisplayPrincipalMemberDetails/NotRelatedToPrincipalMember.cshtml");

            string addedPrincipalMember = _addPrincipalMemberService.AddPrincipalMember(principalMemberResponseDto);

            HttpContext.Session.SetString("prepared_claim", addedPrincipalMember);

            return View(new DisplayPrincipalMemberDetailsViewModel
            {
                Regions = _findRegionsService.FindRegion(accessToken),
                FindPrincipalMemberResponseDto = principalMemberResponseDto,
                EventTypes = _findEventTypesService.FindEventTypes(accessToken),
                CurrencyCodes = _findCurrencyCodesService.FindCurrencyCodes(accessToken),
                OccupationCodes = _findOccupationCodesService.FindOccupationCodes(accessToken)
            });
        }
    }
}