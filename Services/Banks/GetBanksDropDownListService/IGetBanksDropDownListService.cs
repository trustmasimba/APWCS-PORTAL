using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.Banks.Dtos;

namespace Portal.Services.Banks.GetBanksDropDownListService
{
    public interface IGetBanksDropDownListService
    {
        IEnumerable<SelectListItem> GetBanksDropDownList();
    }
}