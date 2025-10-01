using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.Gender.GetGenderDropDownElements
{
    public interface IGetGenderDropDownElementsService
    {
        List<SelectListItem> GetGenderDropDownElements();
    }
}