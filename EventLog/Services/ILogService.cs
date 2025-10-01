using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.EventLog.Services
{
    public interface ILogService
    {
        void LoadUser(string user, string ssr);
    }
}
