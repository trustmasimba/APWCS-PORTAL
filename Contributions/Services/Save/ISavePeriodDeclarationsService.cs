using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Save
{
    public interface ISavePeriodDeclarationsService
    {
        Task<bool> SaveDeclarationAsync(DateTime period, string ssrNumber, int apwcsNumberofEmployees, int npsNumberofEmployees,
                                                               decimal npsAmount, decimal apwcsAmount, string Curreny, decimal rate,
                                                               string userName);
    }
}
