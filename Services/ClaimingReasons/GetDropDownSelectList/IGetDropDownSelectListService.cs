using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.ClaimingReasons.GetDropDownSelectList
{
    public interface IGetDropDownSelectListService
    {
        List<SelectListItem> GetDropDownSelectList();
    }
}