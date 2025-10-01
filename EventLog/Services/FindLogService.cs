using Portal.Data;
using Portal.EventLog.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.EventLog.Services;
using Portal;

namespace Fleet.EventLog.Services
{
    public class FindLogService: IFindLogService
    {
        private readonly AppDbContext _applicationDbContext;
        
        public FindLogService(AppDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;    
        }

        public async Task<IEnumerable<Event>> FindAllEvents()
        {
            try
            {
                IEnumerable<Event> events = await _applicationDbContext.Events
                    .FromSqlRaw<Event>("EXEC uspGetLog")
                    .ToListAsync();

                return events;
            }
            catch (Exception exception)
            {
               Serilog.Log.Error(exception.Message);
                return null;
            }
        }
    }
}
