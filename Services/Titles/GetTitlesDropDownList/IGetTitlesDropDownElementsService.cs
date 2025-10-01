using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.Titles.GetTitlesDropDownList
{
    public interface IGetTitlesDropDownElementsService
    {
        List<SelectListItem> GetTitlesDropDownElements();
    }
}