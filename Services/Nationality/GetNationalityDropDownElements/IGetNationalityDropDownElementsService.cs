using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.Nationality.GetNationalityDropDownElements
{
    public interface IGetNationalityDropDownElementsService
    {
        List<SelectListItem> GetNationalityDropDownElements();
    }
}