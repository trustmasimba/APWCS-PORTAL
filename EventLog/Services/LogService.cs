using Microsoft.AspNetCore.Http;
using Serilog.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.EventLog.Services
{
    public class LogService : ILogService
    {
        private readonly IHttpContextAccessor _accessor;
        public LogService (IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }
        public void LoadUser(string user, string ssr)
        {
            LogContext.PushProperty("Username", user);
            LogContext.PushProperty("SsrNumber", ssr);
            LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
        }
    }
}
