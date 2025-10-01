using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.BankBranches.GetBankBranchesDropDownListService
{
    public interface IGetBankBranchesDropDownListService
    {
        IEnumerable<SelectListItem> GetBankBranchesDropDownList(string accessToken, string bankCode);
    }
}