using System.Collections.Generic;
using Portal.Services.BankBranches.Dtos;

namespace Portal.Services.BankBranches.FindBankBranchesService
{
    public interface IFindBankBranchesService
    {
        List<BankBranchDto> FindAllBankBranches(string bankCode, string accessToken);
    }
}