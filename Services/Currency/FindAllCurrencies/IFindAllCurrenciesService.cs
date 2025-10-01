using System.Collections.Generic;
using Portal.Services.Currency.Dtos;

namespace Portal.Services.Currency.FindAllCurrencies
{
    public interface IFindAllCurrenciesService
    {
        List<CurrencyDto> FindAllCurrencies();
    }
}