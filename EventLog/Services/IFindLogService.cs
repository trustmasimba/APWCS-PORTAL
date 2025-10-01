using Portal.EventLog.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.EventLog.Services
{
    public interface IFindLogService
    {
        Task<IEnumerable<Event>> FindAllEvents();
    }
}
