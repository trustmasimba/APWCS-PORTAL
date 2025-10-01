using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.ClaimingReasons.FindAllClaimingReasons;

namespace Portal.Services.ClaimingReasons.GetDropDownSelectList
{
    public class GetDropDownSelectListService : IGetDropDownSelectListService
    {
        private readonly IFindAllClaimingReasonsService _findAllClaimingReasonsService;

        public GetDropDownSelectListService(IFindAllClaimingReasonsService findAllClaimingReasonsService)
        {
            _findAllClaimingReasonsService = findAllClaimingReasonsService;
        }

        public List<SelectListItem> GetDropDownSelectList()
        {
            return _findAllClaimingReasonsService.FindAllClaimingReasons().Select(claimingReason => new SelectListItem
            {
                Text = claimingReason.Description,
                Value = claimingReason.Code + " " + claimingReason.Description
            }).ToList();
        }
    }
}