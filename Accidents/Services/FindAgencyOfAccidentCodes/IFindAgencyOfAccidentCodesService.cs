using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindAgencyOfAccidentCodes
{
    public interface IFindAgencyOfAccidentCodesService
    {
        IEnumerable<SelectListItem> FindAgencyOfAccidentCodes(string accessToken);
    }
}