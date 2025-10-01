using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindPlaceOfOccurrenceDictionaries
{
    public interface IFindPlaceOfOccurrenceDictionariesService
    {
        IEnumerable<SelectListItem> FindPlaceOfOccurrenceDictionaries(string accessToken);
    }
}