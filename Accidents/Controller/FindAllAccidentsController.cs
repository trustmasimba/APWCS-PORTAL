using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Accidents.Dtos;
using Portal.Accidents.Services.FindAllAccidents;
using Portal.Controllers.MemberClaims;

namespace Portal.Accidents.Controller
{
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class FindAllAccidentsController : BaseController
    {
        private readonly IFindAllAccidentsService _findAllAccidentsService;

        public FindAllAccidentsController(IFindAllAccidentsService findAllAccidentsService)
        {
            _findAllAccidentsService = findAllAccidentsService;
        }

        [AllowAnonymous]
        public IActionResult FindAllAccidents()
        {
            string accessToken = HttpContext.Session.GetString("access_token");
            AccidentResponseDto accidentResponseDto = _findAllAccidentsService.FindAllAccidents(accessToken);
            return View(accidentResponseDto);
        }
    }
}