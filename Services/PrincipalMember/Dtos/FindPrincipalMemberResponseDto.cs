using System.Collections.Generic;
using Portal.Models;
using Portal.Services.Beneficiaries.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;

namespace Portal.Services.PrincipalMember.Dtos
{
    public class FindPrincipalMemberResponseDto : ResponseDto
    {
        public List<BeneficiaryDto> Beneficiaries { get; set; }
        public PrincipalMemberDetailsDto PrincipalMemberDetails { get; set; }
        public ValidateIdNumberResponseDto ValidateIdNumberResponseDto { get; set; }
    }
}