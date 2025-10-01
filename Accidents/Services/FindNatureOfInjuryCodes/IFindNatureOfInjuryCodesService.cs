using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindNatureOfInjuryCodes
{
    public interface IFindNatureOfInjuryCodesService
    {
        IEnumerable<SelectListItem> FindNatureOfInjuryCodes(string accessToken);
    }
}