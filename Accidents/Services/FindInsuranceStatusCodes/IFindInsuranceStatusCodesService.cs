using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindInsuranceStatusCodes
{
    public interface IFindInsuranceStatusCodesService
    {
        IEnumerable<SelectListItem> FindInsuranceStatusCodes(string accessToken);
    }
}