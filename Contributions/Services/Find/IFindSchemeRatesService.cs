using Portal.Contributions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Find
{
    public interface IFindSchemeRatesService
    {
        Task<SchemesRatesResponseDto> GetSchemeRatesAsync(string SSRNumber, string period);
        Task<POBSContribution> GetPOBSRatesAsync(DateTime period);
    }
}
