using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Accidents.Services.FindActivityOfWorkman
{
    public interface IFindActivityOfWorkmanService
    {
        IEnumerable<SelectListItem> FindActivityOfWorkman(string accessToken);
    }
}