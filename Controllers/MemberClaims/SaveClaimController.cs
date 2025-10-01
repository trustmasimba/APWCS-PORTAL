using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Controllers.MemberClaims.ViewModels;
using Portal.Services.BankDetails.Dtos;
using Portal.Services.Claims.Dtos;
using Portal.Services.Claims.PrepareNonMemberClaimObject;
using Portal.Services.Claims.PrepareNonMemberClaimObjectService;
using Portal.Services.Claims.SaveClaimService;
using Portal.Services.Documents.Dtos;
using Portal.Services.Documents.PrepareClaimDocumentsService;
using Portal.Services.PreparedClaim.AddBankDetailsService;

namespace Portal.Controllers.MemberClaims
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class SaveClaimController : BaseController
    {
        private readonly IAddBankDetailsService _addBankDetailsService;
        private readonly IPrepareClaimDocumentsService _prepareClaimDocumentsService;
        private readonly IPrepareNonMemberClaimObjectService _prepareNonMemberClaimObjectService;
        private readonly ISaveClaimService _saveClaimService;

        public SaveClaimController(
            ISaveClaimService saveClaimService,
            IAddBankDetailsService addBankDetailsService,
            IPrepareNonMemberClaimObjectService prepareNonMemberClaimObjectService,
            IPrepareClaimDocumentsService prepareClaimDocumentsService)
        {
            _saveClaimService = saveClaimService;
            _addBankDetailsService = addBankDetailsService;
            _prepareNonMemberClaimObjectService = prepareNonMemberClaimObjectService;
            _prepareClaimDocumentsService = prepareClaimDocumentsService;
        }

        public IActionResult SaveClaim(
            [FromForm] IFormFileCollection files,
            SaveBankDetailsRequestDto saveBankDetailsRequestDto)
        {
            string accessToken = HttpContext.Session.GetString("access_token");
            string preparedClaim = HttpContext.Session.GetString("prepared_claim");

            preparedClaim = _addBankDetailsService.AddBankDetails(preparedClaim, saveBankDetailsRequestDto);

            HttpContext.Session.SetString("prepared_claim", preparedClaim);

            List<DependantDocumentDto> dependantDocumentDtos =
                _prepareClaimDocumentsService.PrepareClaimDocuments(new PrepareClaimDocumentsDto
                {
                    AccessToken = accessToken,
                    FormFileCollection = files,
                    PreparedClaim = preparedClaim,
                    DocumentsDetails = saveBankDetailsRequestDto.DocumentDetails
                });

            List<SaveClaimRequestDto> saveClaimRequestDtos =
                _prepareNonMemberClaimObjectService.PrepareClaimObject(accessToken, preparedClaim, dependantDocumentDtos);

            SaveClaimResponseDto saveClaimResponseDto = _saveClaimService.SaveClaim(accessToken, saveClaimRequestDtos);

            if (saveClaimResponseDto.StatusCode.Equals(StatusCodes.Status200OK))
                return View("SaveClaim", new SaveClaimViewModel
                {
                    StatusCode = saveClaimResponseDto.StatusCode,
                    StatusMessage = saveClaimResponseDto.ResponseMessage,
                    ReferenceNumber = saveClaimResponseDto.InsertClaimHeaderResponse.ClaimGuid
                });

            return View("SaveClaim", new SaveClaimViewModel
            {
                ReferenceNumber = "0",
                StatusCode = saveClaimResponseDto.StatusCode,
                StatusMessage = saveClaimResponseDto.ResponseMessage
            });
        }
    }
}