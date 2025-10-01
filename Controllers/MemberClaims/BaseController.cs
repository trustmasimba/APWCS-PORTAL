using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;

namespace Portal.Controllers.MemberClaims
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext actionExecutingContext)
        {
            string accessToken = HttpContext.Session.GetString("access_token");

            if (accessToken == null)
                actionExecutingContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
                {
                    area = "Identity",
                    page = "/Account/Login"
                }));
        }
    }
}