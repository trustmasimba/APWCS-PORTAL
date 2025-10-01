using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindOccupationCodes
{
    public interface IFindOccupationCodesService
    {
        IEnumerable<SelectListItem> FindOccupationCodes(string accessToken);
    }
}