using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.BankDetails.Dtos;
using Portal.Services.Documents.Dtos;
using Portal.Services.PreparedClaim.Dtos;

namespace Portal.Controllers.MemberClaims.ViewModels
{
    public class BankBankBranchesViewModel
    {
        public ViewDocumentsDto ViewDocumentsDto { get; set; }
        public BankDetailDto BankDetailDto { get; set; }
        public IEnumerable<SelectListItem> Banks { get; set; }
        public PreparedClaimDto PreparedClaimDto { get; set; }
        public IEnumerable<SelectListItem> BankBranches { get; set; }
        public List<DocumentNameDto> ClaimDocumentNameDtos { get; set; }
    }
}