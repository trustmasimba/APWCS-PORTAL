using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.BankBranches.FindBankBranchesService;

namespace Portal.Services.BankBranches.GetBankBranchesDropDownListService
{
    public class GetBankBranchesDropDownListService : IGetBankBranchesDropDownListService
    {
        private readonly IFindBankBranchesService _findBankBranchesService;

        public GetBankBranchesDropDownListService(IFindBankBranchesService findBankBranchesService)
        {
            _findBankBranchesService = findBankBranchesService;
        }

        public IEnumerable<SelectListItem> GetBankBranchesDropDownList(string accessToken, string bankCode)
        {
            return _findBankBranchesService.FindAllBankBranches(bankCode, accessToken)
                .Select(bankBranchDto => new SelectListItem
                {
                    Text = bankBranchDto.CodeDescription, 
                    Value = bankBranchDto.CodeDescription + " (" + bankBranchDto.Code + ")"
                }).ToList();
        }
    }
}