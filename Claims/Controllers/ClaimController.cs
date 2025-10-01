using Microsoft.AspNetCore.Mvc;
using Portal.Claims.Dtos;

namespace Portal.Claims.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ClaimController : Controller
    {
        // GET
        public IActionResult Index()
        {
            return View();
        }
        
        
        [HttpPost]
        public JsonResult UploadSpouseDetails(SpouseDetailsDto spouseDetailsDto)
        {
            return Json(spouseDetailsDto);
        }
    }
}