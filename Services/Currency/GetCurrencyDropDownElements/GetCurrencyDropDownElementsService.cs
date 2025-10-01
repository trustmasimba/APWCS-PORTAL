using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.Currency.Dtos;
using Portal.Services.Currency.FindAllCurrencies;

namespace Portal.Services.Currency.GetCurrencyDropDownElements
{
    public class GetCurrencyDropDownElementsService : IGetCurrencyDropDownElementsService
    {
        private readonly IFindAllCurrenciesService _findAllCurrenciesService;

        public GetCurrencyDropDownElementsService(IFindAllCurrenciesService findAllCurrenciesService)
        {
            _findAllCurrenciesService = findAllCurrenciesService;
        }

        public List<SelectListItem> GetCurrencyDropDownElements()
        {
            return _findAllCurrenciesService.FindAllCurrencies().Select(currencyDto => new SelectListItem
            {
                Text = currencyDto.Code,
                Value = currencyDto.Code,
            }).ToList();
        }
    }
}