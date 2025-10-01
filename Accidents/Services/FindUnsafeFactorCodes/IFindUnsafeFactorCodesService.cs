using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindUnsafeFactorCodes
{
    public interface IFindUnsafeFactorCodesService
    {
        IEnumerable<SelectListItem> FindUnsafeFactorCodes(string accessToken);
    }
}