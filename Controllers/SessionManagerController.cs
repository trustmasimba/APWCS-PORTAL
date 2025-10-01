using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class SessionManagerController : Controller
    {
        private readonly ApplicationSettings _applicationSettings;

        public SessionManagerController(IOptions<ApplicationSettings> applicationSettings)
        {
            _applicationSettings = applicationSettings.Value;
        }

        public JsonResult GetSessionSettings()
        {
            return Json(new
            {
                _applicationSettings.SessionTimeout,
                _applicationSettings.SessionExpirationWarning
            });
        }
    }
}