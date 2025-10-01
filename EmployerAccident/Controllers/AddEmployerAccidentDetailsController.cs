using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Accidents.Services.PrepareAccidentRequestViewModel;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.EmployerAccident.Controllers
{
    [Authorize(Roles = "Administrator, User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class AddEmployerAccidentDetailsController : Controller
    {
        private readonly IPrepareAccidentRequestViewModelService _prepareAccidentRequestViewModelService;

        public AddEmployerAccidentDetailsController(
            IPrepareAccidentRequestViewModelService prepareAccidentRequestViewModelService)
        {
            _prepareAccidentRequestViewModelService = prepareAccidentRequestViewModelService;
        }

        public IActionResult AddAccidentDetails(EmployeePrincipalMemberDto employeePrincipalMemberDto)
        {
            string accessToken = HttpContext.Session.GetString("access_token");
            return View(_prepareAccidentRequestViewModelService
                .prepareAccidentRequestViewModel(accessToken, employeePrincipalMemberDto));
        }
    }
}