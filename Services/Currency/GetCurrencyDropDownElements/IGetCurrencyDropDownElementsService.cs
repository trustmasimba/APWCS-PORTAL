using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.Currency.GetCurrencyDropDownElements
{
    public interface IGetCurrencyDropDownElementsService
    {
        List<SelectListItem> GetCurrencyDropDownElements();
    }
}