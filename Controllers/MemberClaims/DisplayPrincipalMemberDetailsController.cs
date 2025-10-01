using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Controllers.MemberClaims.ViewModels;
using Portal.Services.EventTypes.FindEventTypesService;
using Portal.Services.PreparedClaim.AddPrincipalMemberService;
using Portal.Services.PrincipalMember.Dtos;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;
using Portal.Services.PrincipalMember.ValidatePrincipalMemberService;
using Portal.Services.Regions.FindRegionsService;

namespace Portal.Controllers.MemberClaims
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class DisplayPrincipalMemberDetailsController : BaseController
    {
        private readonly IFindRegionsService _findRegionsService;
        private readonly IFindEventTypesService _findEventTypesService;
        private readonly IAddPrincipalMemberService _addPrincipalMemberService;
        private readonly IFindPrincipalMemberService _findPrincipalMemberService;
        private readonly IValidatePrincipalMemberService _validatePrincipalMemberService;

        public DisplayPrincipalMemberDetailsController(
            IFindRegionsService findRegionsService,
            IFindEventTypesService findEventTypesService,
            IAddPrincipalMemberService addPrincipalMemberService,
            IFindPrincipalMemberService findPrincipalMemberService,
            IValidatePrincipalMemberService validatePrincipalMemberService)
        {
            _findRegionsService = findRegionsService;
            _findEventTypesService = findEventTypesService;
            _addPrincipalMemberService = addPrincipalMemberService;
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

                return View("PrincipalMemberNotFound", new DisplayPrincipalMemberDetailsViewModel
                {
                    FindPrincipalMemberResponseDto = principalMemberResponseDto
                });
            }

            if (!_validatePrincipalMemberService.IsRelatedToPrincipalMember(accessToken, principalMemberResponseDto))
                return View("NotRelatedToPrincipalMember");

            string addedPrincipalMember = _addPrincipalMemberService.AddPrincipalMember(principalMemberResponseDto);

            HttpContext.Session.SetString("prepared_claim", addedPrincipalMember);

            return View(new DisplayPrincipalMemberDetailsViewModel
            {
                Regions = _findRegionsService.FindRegion(accessToken),
                FindPrincipalMemberResponseDto = principalMemberResponseDto,
                EventTypes = _findEventTypesService.FindEventTypes(accessToken)
            });
        }
    }
}