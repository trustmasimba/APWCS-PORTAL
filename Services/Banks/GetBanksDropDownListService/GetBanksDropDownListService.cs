using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.Banks.Dtos;
using Portal.Services.Banks.FindBanksService;

namespace Portal.Services.Banks.GetBanksDropDownListService
{
    public class GetBanksDropDownListService : IGetBanksDropDownListService
    {
        private readonly IFindBanksService _findBanksService;

        public GetBanksDropDownListService(IFindBanksService findBanksService)
        {
            _findBanksService = findBanksService;
        }

        public IEnumerable<SelectListItem> GetBanksDropDownList()
        {
            List<BankDto> bankDtos = _findBanksService.FindAllBanks(null);
            return bankDtos.Select(bankDto => new SelectListItem
            {
                Text = bankDto.CodeDescription, 
                Value = bankDto.CodeDescription + " (" + bankDto.Code + ")"
            }).ToList();
        }
    }
}