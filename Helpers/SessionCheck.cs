using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Helpers
{
    public class SessionCheck : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            string expiresIn = context.HttpContext.Session.GetString("expires_in");
            string accessToken = context.HttpContext.Session.GetString("access_token");

            if (accessToken == null | HasSessionExpired(expiresIn))
            {
                context.Result = new RedirectToRouteResult(new RouteValueDictionary(new
                {
                    controller = "EmployeeSignup",
                    action = "Login"
                }));
            }
        }

        private static bool HasSessionExpired(string expiryTime)
        {
            DateTime expiryDateTime = DateTime.ParseExact(expiryTime, "MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            return DateTime.Now.CompareTo(expiryDateTime) > 0;
        }
    }
}
