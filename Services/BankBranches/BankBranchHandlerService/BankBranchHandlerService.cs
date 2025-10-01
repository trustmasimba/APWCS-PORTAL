using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.BankBranches.Dtos;
using Portal.Services.BankBranches.FindBankBranchesService;
using Portal.Services.BankBranches.GetBankBranchesDropDownListService;
using Portal.Services.BankDetails.Dtos;

namespace Portal.Services.BankBranches.BankBranchHandlerService
{
    public class BankBranchHandlerService : IBankBranchHandlerService
    {
        private readonly IFindBankBranchesService _findBankBranchesService;
        private readonly IGetBankBranchesDropDownListService _getBankBranchesDropDownListService;

        public BankBranchHandlerService(
            IFindBankBranchesService findBankBranchesService,
            IGetBankBranchesDropDownListService getBankBranchesDropDownListService)
        {
            _findBankBranchesService = findBankBranchesService;
            _getBankBranchesDropDownListService = getBankBranchesDropDownListService;
        }

        public IEnumerable<SelectListItem> BankBranchesHandler(string accessToken, 
            BankDetailResponseDto bankDetailResponseDto)
        {
            if (bankDetailResponseDto.BeneficiaryBankDetails == null) return new List<SelectListItem>();

            string bankCode = bankDetailResponseDto.BeneficiaryBankDetails.BankCode;

            if (bankCode == null) return new List<SelectListItem>();

            return _getBankBranchesDropDownListService.GetBankBranchesDropDownList(accessToken, bankCode);
        }
    }
}