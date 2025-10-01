using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Portal.Controllers.MemberClaims.ViewModels;
using Portal.Services.BankBranches.BankBranchHandlerService;
using Portal.Services.BankDetails.Dtos;
using Portal.Services.BankDetails.FindBankDetailsService;
using Portal.Services.Banks.Dtos;
using Portal.Services.Banks.FindBanksService;
using Portal.Services.Banks.GetBanksDropDownListService;
using Portal.Services.Documents.Dtos;
using Portal.Services.Documents.FindClaimDocumentNamesService;
using Portal.Services.Documents.PrepareViewDocumentsService;
using Portal.Services.PreparedClaim.Dtos;

namespace Portal.Controllers.MemberClaims
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class BeneficiaryBankDetailsController : BaseController
    {
        private readonly IFindBankDetailsService _findBankDetailsService;
        private readonly IBankBranchHandlerService _bankBranchHandlerService;
        private readonly IGetBanksDropDownListService _getBanksDropDownListService;
        private readonly IPrepareViewDocumentsService _prepareViewDocumentsService;
        private readonly IFindClaimDocumentNamesService _findClaimDocumentNamesService;

        public BeneficiaryBankDetailsController(
            IFindBanksService findBanksService,
            IFindBankDetailsService findBankDetailsService,
            IBankBranchHandlerService bankBranchHandlerService,
            IGetBanksDropDownListService getBanksDropDownListService,
            IPrepareViewDocumentsService prepareViewDocumentsService,
            IFindClaimDocumentNamesService findClaimDocumentNamesService)
        {
            _findBankDetailsService = findBankDetailsService;
            _bankBranchHandlerService = bankBranchHandlerService;
            _getBanksDropDownListService = getBanksDropDownListService;
            _prepareViewDocumentsService = prepareViewDocumentsService;
            _findClaimDocumentNamesService = findClaimDocumentNamesService;
        }

        public IActionResult DisplayBeneficiaryBankDetails(FindBankDetailRequestDto findBankDetailRequestDto)
        {
            string accessToken = HttpContext.Session.GetString("access_token");
            string preparedClaim = HttpContext.Session.GetString("prepared_claim");

            BankDetailResponseDto bankDetailResponseDto =
                _findBankDetailsService.FindBankDetails(accessToken, findBankDetailRequestDto);

            List<DocumentNameDto> claimDocumentNames =
                _findClaimDocumentNamesService.FindClaimDocumentsNames(accessToken, preparedClaim);

            ViewDocumentsDto prepareViewDocuments =
                _prepareViewDocumentsService.PrepareViewDocuments(claimDocumentNames);

            return View(new BankBankBranchesViewModel
            {
                ClaimDocumentNameDtos = claimDocumentNames,
                BankDetailDto = bankDetailResponseDto?.BeneficiaryBankDetails,
                Banks = _getBanksDropDownListService.GetBanksDropDownList(),
                PreparedClaimDto = JsonConvert.DeserializeObject<PreparedClaimDto>(preparedClaim),
                ViewDocumentsDto = prepareViewDocuments,
                BankBranches = _bankBranchHandlerService.BankBranchesHandler(accessToken, bankDetailResponseDto)
            });
        }
    }
}