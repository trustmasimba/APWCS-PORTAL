using Microsoft.AspNetCore.Mvc;

namespace Portal.Controllers.MemberClaims
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class APWCSBaseController : Controller
    {
        // No authentication checks - this controller is for public actions
    }
}