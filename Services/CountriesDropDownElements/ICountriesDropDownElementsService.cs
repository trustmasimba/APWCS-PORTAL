using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.CountriesDropDownElements
{
    public interface ICountriesDropDownElementsService
    {
        IEnumerable<SelectListItem> GetCountriesDropDownElements(string accessToken);
    }
}