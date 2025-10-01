using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Portal.Accidents.Services.FindCurrencyCodes;
using Portal.Accidents.Services.FindOccupationCodes;
using Portal.Areas.Identity.Data;
using Portal.Controllers.MemberClaims.ViewModels;
using Portal.EmployerAccident.Dtos;
using Portal.EmployerAccident.Services.ValidateEmployerPrincipalMember;
using Portal.Services.EventTypes.FindEventTypesService;
using Portal.Services.PreparedClaim.AddPrincipalMemberService;
using Portal.Services.PrincipalMember.Dtos;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;
using Portal.Services.Regions.FindRegionsService;

namespace Portal.EmployerAccident.Controllers
{
    [Authorize(Roles = "Administrator, User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class FindEmployerPrincipalMemberController : Controller
    {
        private readonly IFindRegionsService _findRegionsService;
        private readonly IFindEventTypesService _findEventTypesService;
        private readonly IFindCurrencyCodesService _findCurrencyCodesService;
        private readonly IAddPrincipalMemberService _addPrincipalMemberService;
        private readonly IFindOccupationCodesService _findOccupationCodesService;
        private readonly IFindPrincipalMemberService _findPrincipalMemberService;
        private readonly IValidateEmployerEmployeeService _validateEmployerEmployeeService;
        
        public FindEmployerPrincipalMemberController(
            IFindRegionsService findRegionsService,
            IFindEventTypesService findEventTypesService,
            IFindCurrencyCodesService findCurrencyCodesService,
            IAddPrincipalMemberService addPrincipalMemberService,
            IFindPrincipalMemberService findPrincipalMemberService,
            IFindOccupationCodesService findOccupationCodesService,
            IValidateEmployerEmployeeService validateEmployerEmployeeService)
        {
            _findRegionsService = findRegionsService;
            _findEventTypesService = findEventTypesService;
            _findCurrencyCodesService = findCurrencyCodesService;
            _addPrincipalMemberService = addPrincipalMemberService;
            _findOccupationCodesService = findOccupationCodesService;
            _findPrincipalMemberService = findPrincipalMemberService;
            _validateEmployerEmployeeService = validateEmployerEmployeeService;
        }

        public async Task<IActionResult> ViewPrincipalMemberDetails(string idNumber)
        {
            string accessToken = HttpContext.Session.GetString("access_token");

            if (string.IsNullOrEmpty(idNumber))
            {
                return RedirectToAction("FindAllEmployerAccidents", "FindAllEmployerAccidents");
            }
            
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

            RelatedToEmployerDto relatedToEmployerDto =
                await _validateEmployerEmployeeService.ValidateEmployerEmployee(principalMemberResponseDto);
            
            if (!relatedToEmployerDto.IsRelatedToEmployer)
            {
                return View("~/Views/FindEmployerPrincipalMember/NotRelatedToEmployer.cshtml", relatedToEmployerDto);
            }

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