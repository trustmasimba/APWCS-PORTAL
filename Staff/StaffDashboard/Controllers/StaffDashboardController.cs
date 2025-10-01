using Microsoft.AspNetCore.Mvc;
using Portal.Helpers;

namespace Portal.Staff.StaffDashboard.Controllers
{
    [StaffSessionCheck]
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class StaffDashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
