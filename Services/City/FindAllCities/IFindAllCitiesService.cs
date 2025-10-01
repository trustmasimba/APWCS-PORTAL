using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.City.FindAllCities
{
    public interface IFindAllCitiesService
    {
        IEnumerable<SelectListItem> FindCities(string accessToken);
    }
}