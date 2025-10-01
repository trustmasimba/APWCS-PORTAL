using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Controllers.MemberClaims;

namespace Portal.Accidents.Controller
{
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class HandleUploadedDocumentsController : Microsoft.AspNetCore.Mvc.Controller
    {
        [HttpPost]
        public JsonResult Upload(List<IFormFile> files)
        {
            IEnumerable<string> fileNames = files.Select(file => file.FileName);
            return Json(fileNames);
        }
    }
}