using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Controllers.MemberClaims.ViewModels;
using Portal.Services.BankBranches.FindBankBranchesService;
using Portal.Services.Banks.FindBanksService;
using Portal.Services.Banks.GetBanksDropDownListService;

namespace Portal.Controllers.MemberClaims
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class SaveBeneficiaryBankDetailsController : BaseController
    {
        private readonly IFindBankBranchesService _findBankBranchesService;
        private readonly IFindBanksService _findBanksService;
        private readonly IGetBanksDropDownListService _getBanksDropDownListService;

        public SaveBeneficiaryBankDetailsController(
            IFindBanksService findBanksService,
            IFindBankBranchesService findBankBranchesService,
            IGetBanksDropDownListService getBanksDropDownListService)
        {
            _findBanksService = findBanksService;
            _findBankBranchesService = findBankBranchesService;
            _getBanksDropDownListService = getBanksDropDownListService;
        }

        public JsonResult GetSaveBankDetailsView()
        {
            string accessToken = HttpContext.Session.GetString("access_token");

            return Json(new BankBankBranchesViewModel
            {
                Banks = _getBanksDropDownListService.GetBanksDropDownList()
            });
        }

        public JsonResult DetailsView(string bankCode)
        {
            string accessToken = HttpContext.Session.GetString("access_token");

            return Json(_findBankBranchesService.FindAllBankBranches(bankCode, accessToken));
        }
    }
}