using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Portal.Accidents.Dtos;
using Portal.Accidents.Services.GetLateSubmissionAmount;
using Portal.Accidents.Services.PrepareAccompanyingDocuments;
using Portal.Accidents.Services.SubmitAccidentDetails;
using Portal.Areas.Identity.Data;
using Portal.Controllers.MemberClaims;

namespace Portal.Accidents.Controller
{
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class SubmitAccidentDetailsController : BaseController
    {
        private readonly ISubmitAccidentDetailsService _submitAccidentDetailsService;
        private readonly IGetLateSubmissionAmountService _getLateSubmissionAmountService;
        private readonly IPrepareAccompanyingDocumentsService _prepareAccompanyingDocumentsService;

        public SubmitAccidentDetailsController(
            ISubmitAccidentDetailsService submitAccidentDetailsService,
            IGetLateSubmissionAmountService getLateSubmissionAmountService,
            IPrepareAccompanyingDocumentsService prepareAccompanyingDocumentsService)
        {
            _submitAccidentDetailsService = submitAccidentDetailsService;
            _getLateSubmissionAmountService = getLateSubmissionAmountService;
            _prepareAccompanyingDocumentsService = prepareAccompanyingDocumentsService;
        }

        public IActionResult SubmitAccidentDetails(List<IFormFile> files, AccidentRequestDto accidentRequestDto)
        {
            string accessToken = HttpContext.Session.GetString("access_token");

            accidentRequestDto = _getLateSubmissionAmountService
                .GetLateSubmissionAmount(accessToken, accidentRequestDto);

            accidentRequestDto.DependantDocumentDtos =
                _prepareAccompanyingDocumentsService.PrepareAccompanyingDocuments(files, accidentRequestDto);

            SubmitAccidentResponseDto submitAccidentDetails =
                _submitAccidentDetailsService.SubmitAccidentDetails(accessToken, accidentRequestDto);

            return View(submitAccidentDetails);
        }
    }
}