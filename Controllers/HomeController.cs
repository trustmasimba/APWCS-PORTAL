using System.Linq;
using Portal.Models;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Portal.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Serilog.Context;
using System.Threading.Tasks;
using Portal.AppClasses;
using System;
using System.Collections.Generic;
using Portal.Contributions.Services.Find;
using Portal.SelectLists.Services.Find;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.SelectLists.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [Authorize(Roles = "Administrator,User")]
    //[ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class HomeController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private IHttpContextAccessor _accessor;
        private IFindScheduleOfInsurableEarningsService _findScheduleOfInsurable;
        private IFindSelectListService _findSelectListService;
        public HomeController(AppDbContext context, SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager, IHttpContextAccessor accessor,
            IFindScheduleOfInsurableEarningsService findScheduleOfInsurable,
            IFindSelectListService findSelectListService)
        {
            _signInManager = signInManager;
            _context = context;
            _userManager = userManager;
            _accessor = accessor;
            _findScheduleOfInsurable = findScheduleOfInsurable;
            _findSelectListService = findSelectListService;
        }
        public string SSRNumber { get; set; }
        Employer employer = new Employer();
        public async Task<IActionResult> Index()
        {
            //try
            //{
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;

            LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            LogContext.PushProperty("SsrNumber", _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);
            LogContext.PushProperty("Username", currentUser);

            Entities entities = new Entities(_context, _accessor);
            employer = entities.EmployerDetails(_userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);
            ViewBag.schedule = await _findScheduleOfInsurable.GetScheduleOfInsurableEarnings();

            if (employer == null)
            {
                Serilog.Log.Information($"Home => Failed to get Employer Details from user SSR: {SSRNumber}.");
                await _signInManager.SignOutAsync();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                Serilog.Log.Information($"Loaded Dashboard for SSR: {employer.SSRNumber}.");
                return View(employer);
            }
            //}
            //catch (Exception ex)
            //{
            //    Serilog.Log.Error($"Home =>: {ex.Message}.");
            //    return RedirectToAction("Index", "Home");
            //}
        }

        public async Task<IActionResult> SelectEmployerAsync()
        {
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result?.Email;
            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result?.SSRNumber;

            List<EmployerNameAndSSR> employerNameAndSsrs =
                await _findSelectListService.GetEmployersLinkedToUser(currentUser);

            ViewBag.employers =
                new SelectList(employerNameAndSsrs, "SsrNumber", "TradeName", ssrNumber);
            return PartialView("_SelectEmployer");
        }

        [HttpPost]
        public async Task<IActionResult> ChangeEmployer(string ssrNumber)
        {
            if (String.IsNullOrEmpty(ssrNumber)) ModelState.AddModelError("", "Please select Employer.");
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            LogContext.PushProperty("SsrNumber", _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber);
            LogContext.PushProperty("Username", currentUser);
            if (ModelState.IsValid)
            {
                ApplicationUser user = await _userManager.GetUserAsync(User);
                user.SSRNumber = ssrNumber;
                await _userManager.UpdateAsync(user);
                Serilog.Log.Information($"Home => Changed logged on employer to SSR: {ssrNumber}.");
            }
            return PartialView("_SelectEmployer");
        }
        public IActionResult Privacy()
        {
            return View("Privacy");
        }


        //public IActionResult Error()
        //{
        //    return View();
        //}

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]


        [AllowAnonymous]
        public IActionResult Error()
        {
            return View(/*new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }*/);
        }
    }
}
