using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindRegionCodes
{
    public interface IFindRegionCodesService
    {
        IEnumerable<SelectListItem> FindRegionCodes(string accessToken);
    }
}