using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.MaritalStatus.GetMaritalStatusesDropDownElements
{
    public interface IGetMaritalStatusesDropDownElementsService
    {
        List<SelectListItem> GetMaritalStatusesDropDownElements();
    }
}