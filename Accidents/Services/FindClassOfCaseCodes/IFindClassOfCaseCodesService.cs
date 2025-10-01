using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindClassOfCaseCodes
{
    public interface IFindClassOfCaseCodesService
    {
        IEnumerable<SelectListItem> FindClassOfCaseCodes(string accessToken);
    }
}