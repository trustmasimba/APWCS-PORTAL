using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.Citizenship.GetCitizenshipDropDownElements
{
    public interface IGetCitizenshipDropDownElementsService
    {
        List<SelectListItem> GetCitizenshipDropDownElements();
    }
}