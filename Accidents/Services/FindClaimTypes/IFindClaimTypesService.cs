using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindClaimTypes
{
    public interface IFindClaimTypesService
    {
        IEnumerable<SelectListItem> FindEventTypes(string accessToken);
    }
}