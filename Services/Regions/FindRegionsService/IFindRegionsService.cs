using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.Regions.FindRegionsService
{
    public interface IFindRegionsService
    {
        IEnumerable<SelectListItem> FindRegion(string accessToken);
    }
}