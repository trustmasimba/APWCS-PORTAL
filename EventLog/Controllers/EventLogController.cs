using Portal.EventLog.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.EventLog.Controllers
{
    public class EventLogController : Controller
    {
        private readonly IFindLogService _findLogService;

        public EventLogController(IFindLogService findLogService)
        {
            _findLogService = findLogService;
        }
        public async Task<IActionResult> IndexAsync()
        {
            return View("Index", await _findLogService.FindAllEvents());
        }
    }
}
