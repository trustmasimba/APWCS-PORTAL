using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Portal.Controllers.MemberClaims.ViewModels;
using Portal.Services.Benefits.Dtos;
using Portal.Services.Benefits.FindBenefitsService;
using Portal.Services.PreparedClaim.AddBeneficiaryService;
using Portal.Services.PreparedClaim.Dtos;

namespace Portal.Controllers.MemberClaims
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class BeneficiaryClaimDetailsController : BaseController
    {
        private readonly IAddBeneficiaryService _addBeneficiaryService;
        private readonly IFindBenefitTypesService _findBenefitTypesService;

        public BeneficiaryClaimDetailsController(
            IAddBeneficiaryService addBeneficiaryService,
            IFindBenefitTypesService findBenefitTypesService)
        {
            _addBeneficiaryService = addBeneficiaryService;
            _findBenefitTypesService = findBenefitTypesService;
        }

        [HttpPost]
        public IActionResult DisplayBeneficiaryClaimDetails(BenefitRequestDto benefitRequestDto)
        {
            string accessToken = HttpContext.Session.GetString("access_token");
            string preparedClaim = HttpContext.Session.GetString("prepared_claim");

            List<BenefitDto> benefitDtos = _findBenefitTypesService.FindBenefitTypes(accessToken, benefitRequestDto);

            preparedClaim =
                _addBeneficiaryService.AddBeneficiary(accessToken, preparedClaim, benefitRequestDto, benefitDtos);

            HttpContext.Session.SetString("prepared_claim", preparedClaim);

            return View(new BeneficiaryClaimDetailsViewModel
            {
                BenefitDtos = benefitDtos,
                PreparedClaimDto = JsonConvert.DeserializeObject<PreparedClaimDto>(preparedClaim)
            });
        }
    }
}