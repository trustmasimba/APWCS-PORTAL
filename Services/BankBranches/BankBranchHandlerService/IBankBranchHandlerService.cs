using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.BankDetails.Dtos;

namespace Portal.Services.BankBranches.BankBranchHandlerService
{
    public interface IBankBranchHandlerService
    {
        IEnumerable<SelectListItem>
            BankBranchesHandler(string accessToken, BankDetailResponseDto bankDetailResponseDto);
    }
}