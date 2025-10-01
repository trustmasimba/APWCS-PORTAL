using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Helpers
{
    public class StaffSessionCheck: ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            string expiresIn = context.HttpContext.Session.GetString("staff_expires_in");
            string accessToken = context.HttpContext.Session.GetString("staff_access_token");

            if (accessToken == null | HasSessionExpired(expiresIn))
            {
                context.Result = new RedirectToRouteResult(new RouteValueDictionary(new
                {
                    controller = "StaffAuthentication",
                    action = "Login"
                }));
            }
        }

        private static bool HasSessionExpired(string expiryTime)
        {
            DateTime expiryDateTime = Convert.ToDateTime(expiryTime);// DateTime.ParseExact(expiryTime, "hh:mm:ss tt", System.Globalization.CultureInfo.CurrentCulture);
            return DateTime.Now.CompareTo(expiryDateTime) > 0;
        }
    }
}
