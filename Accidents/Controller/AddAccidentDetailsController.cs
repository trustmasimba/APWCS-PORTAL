using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Portal.Accidents.Services.PrepareAccidentRequestViewModel;
using Portal.Accidents.ViewModels;
using Portal.Controllers.MemberClaims;
using Portal.Services.BankDetails.Dtos;
using Portal.Services.Beneficiaries.Dtos;
using Portal.Services.Benefits.Dtos;
using Portal.Services.Documents.Dtos;
using Portal.Services.Documents.FindClaimDocumentNamesService;
using Portal.Services.Documents.PrepareViewDocumentsService;
using Portal.Services.PreparedClaim.Dtos;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Accidents.Controller
{
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class AddAccidentDetailsController : BaseController
    {
        private readonly IPrepareViewDocumentsService _prepareViewDocumentsService;
        private readonly IFindClaimDocumentNamesService _findClaimDocumentNamesService;
        private readonly IPrepareAccidentRequestViewModelService _prepareAccidentRequestViewModelService;

        public AddAccidentDetailsController(
            IPrepareViewDocumentsService prepareViewDocumentsService,
            IFindClaimDocumentNamesService findClaimDocumentNamesService,
            IPrepareAccidentRequestViewModelService prepareAccidentRequestViewModelService)
        {
            _prepareAccidentRequestViewModelService = prepareAccidentRequestViewModelService;
            _prepareViewDocumentsService = prepareViewDocumentsService;
            _findClaimDocumentNamesService = findClaimDocumentNamesService;
        }

        public IActionResult AddAccidentDetails(EmployeePrincipalMemberDto employeePrincipalMemberDto)
        {
            string accessToken = HttpContext.Session.GetString("access_token");

            // PreparedClaimDto preparedClaimDto = new();
            // string preparedClaim = JsonConvert.SerializeObject(preparedClaimDto);
            //
            // List<DocumentNameDto> claimDocumentNames =
            //     _findClaimDocumentNamesService.FindClaimDocumentsNames(accessToken, preparedClaim);
            //
            // ViewDocumentsDto prepareViewDocuments =
            //     _prepareViewDocumentsService.PrepareViewDocuments(claimDocumentNames);

            AccidentRequestViewModel prepareAccidentRequestViewModel = _prepareAccidentRequestViewModelService
                .prepareAccidentRequestViewModel(accessToken, employeePrincipalMemberDto);
            
            return View(prepareAccidentRequestViewModel);
        }
    }
}