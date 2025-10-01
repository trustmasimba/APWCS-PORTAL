using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.Country.FindAllCountries
{
    public interface IFindAllCountriesService
    {
        IEnumerable<SelectListItem> FindCountries(string accessToken);
    }
}