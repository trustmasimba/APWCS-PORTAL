using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindTypeOfAccidentCodes
{
    public interface IFindTypeOfAccidentCodesService
    {
        IEnumerable<SelectListItem> FindTypeOfAccidentCodes(string accessToken);
    }
}