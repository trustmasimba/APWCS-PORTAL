using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Find
{
    public interface IFindContributionRatesService
    {
        Task<decimal> GetRate(string currencyCode, DateTime valueDate);
    }
}
