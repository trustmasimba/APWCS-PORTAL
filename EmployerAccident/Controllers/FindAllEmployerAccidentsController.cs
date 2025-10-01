using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Portal.Accidents.Dtos;
using Portal.Accidents.Services.FindAllEmployerAccidents;
using Portal.Areas.Identity.Data;
using Portal.EmployerDetails.Models;
using Portal.EmployerDetails.Services.Find;

namespace Portal.EmployerAccident.Controllers
{
    [Authorize(Roles = "Administrator, User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class FindAllEmployerAccidentsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFindAllEmployerAccidentsService _findAllEmployerAccidentsService;

        public FindAllEmployerAccidentsController(
            UserManager<ApplicationUser> userManager,
            IFindAllEmployerAccidentsService findAllEmployerAccidentsService)
        {
            _userManager = userManager;
            _findAllEmployerAccidentsService = findAllEmployerAccidentsService;
        }
        
        public async Task<IActionResult> FindAllEmployerAccidents()
        {
            string employerSsrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;
            
            AccidentResponseDto accidentResponseDto = 
                await _findAllEmployerAccidentsService.FindAllAccidents(employerSsrNumber);
            
            return View(accidentResponseDto);
        }
    }
}