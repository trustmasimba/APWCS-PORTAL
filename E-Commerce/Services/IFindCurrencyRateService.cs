using System;

namespace Portal.E_Commerce.Services
{
    public interface IFindCurrencyRateService
    {
        decimal FindCurrencyRate(DateTime valueDate, string currency);
    }
}