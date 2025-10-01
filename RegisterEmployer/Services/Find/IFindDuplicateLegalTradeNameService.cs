using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.RegisterEmployer.Services.Find
{
    public interface IFindDuplicateLegalTradeNameService
    {
        Task<bool> IsExistant(string legalName, string tradeName);
    }
}
