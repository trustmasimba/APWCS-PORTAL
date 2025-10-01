using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindAccidentStatusCodes
{
    public interface IFindAccidentStatusCodesService
    {
        IEnumerable<SelectListItem> FindAccidentStatusCodes(string accessToken);
    }
}