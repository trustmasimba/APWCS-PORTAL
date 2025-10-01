using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindBodyPartInjuredCodes
{
    public interface IFindBodyPartInjuredCodesService
    {
        public IEnumerable<SelectListItem> FindBodyPartInjuredCodes(string accessToken);
    }
}