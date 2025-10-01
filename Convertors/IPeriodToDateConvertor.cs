using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Convertors
{
    public interface IPeriodToDateConvertor
    {
        DateTime ConvertToDate(string period, string EndorStart);
    }
}
