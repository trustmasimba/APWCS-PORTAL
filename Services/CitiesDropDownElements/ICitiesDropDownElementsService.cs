using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.CitiesDropDownElements
{
    public interface ICitiesDropDownElementsService
    {
        IEnumerable<SelectListItem> GetCitiesDropDownElements(string accessToken);
    }
}