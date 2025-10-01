using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Accidents.Dtos;
using Portal.Accidents.Services.GetLateSubmissionAmount;
using Portal.Accidents.Services.PrepareAccompanyingDocuments;
using Portal.Accidents.Services.SubmitAccidentDetails;

namespace Portal.EmployerAccident.Controllers
{
    [Authorize(Roles = "Administrator, User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class SubmitEmployerAccidentDetailsController : Controller
    {
        private readonly ISubmitAccidentDetailsService _submitAccidentDetailsService;
        private readonly IGetLateSubmissionAmountService _getLateSubmissionAmountService;
        private readonly IPrepareAccompanyingDocumentsService _prepareAccompanyingDocumentsService;

        public SubmitEmployerAccidentDetailsController(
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