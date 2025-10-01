using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindCurrencyCodes
{
    public interface IFindCurrencyCodesService
    {
        IEnumerable<SelectListItem> FindCurrencyCodes(string accessToken);
    }
}