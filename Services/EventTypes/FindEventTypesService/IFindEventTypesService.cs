using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.EventTypes.FindEventTypesService
{
    public interface IFindEventTypesService
    {
        IEnumerable<SelectListItem> FindEventTypes(string accessToken);
    }
}