using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindThirdPartStatusCodes
{
    public interface IFindThirdPartStatusCodesService
    {
        IEnumerable<SelectListItem> FindThirdPartStatusCodes(string accessToken);
    }
}