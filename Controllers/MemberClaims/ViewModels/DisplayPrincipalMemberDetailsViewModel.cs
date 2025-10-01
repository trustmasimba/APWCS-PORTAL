using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.Employments.Dtos;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Controllers.MemberClaims.ViewModels
{
    public class DisplayPrincipalMemberDetailsViewModel
    {
        public List<EmploymentDto> EmploymentDtos { get; set; }
        public IEnumerable<SelectListItem> Banks { get; set; }
        public IEnumerable<SelectListItem> Cities { get; set; }
        public IEnumerable<SelectListItem> Regions { get; set; }
        public string SelectedCauseOfClaim { get; internal set; }
        public IEnumerable<SelectListItem> Countries { get; set; }
        public IEnumerable<SelectListItem> EventTypes { get; set; }
        public IEnumerable<string> ClaimDocumentNames { get; set; }
        public IEnumerable<SelectListItem> CurrencyCodes { get; set; }
        public IEnumerable<SelectListItem> OccupationCodes { get; set; }
        public FindPrincipalMemberResponseDto FindPrincipalMemberResponseDto { get; set; }
    }
}