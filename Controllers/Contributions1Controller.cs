using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portal.Areas.Identity.Data;
using Portal.Contributions.Models;
using Portal.Models;

namespace Portal.Controllers
{
    [Authorize(Roles = "Administrator,User")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class Contributions1Controller : Controller
    {
        private readonly AppDbContext _context;

        private readonly UserManager<ApplicationUser> _userManager;

        public Contributions1Controller(AppDbContext context,
           UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            return View();
        }

        List<Contribution> contrib = new List<Contribution>();
        [HttpPost]
        public IActionResult GetContributions( string hasHdr, string searchPhrase, int startPeriod, int endPeriod)
        {
            string SSR =  _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber;

            string sql = "Select SsrNumber, SSNNumber, NationalID, Surname, Firstname, Period " +
              " ,StartDate, EndDate, NPSInsEarning, NPSContrib" +
              " , ActualInsEarning, InsEarningVariance, ActualContri , NPSContribVariance, BPNumber " +
              " ,BirthDate, CapturedBy, DateCaptured FROM NPD.REG.vwContributions where SsrNumber = '" + SSR + "' ";


            if(searchPhrase != null) { 
                if (hasHdr.Equals("SSN") && searchPhrase.Length > 3)
                {
                    sql += " And SSNNumber = '" + searchPhrase + "'  ";
                }

                if(hasHdr.Equals("BPN") && searchPhrase.Length > 3)
                {
                    sql += " And BPNumber = '" + searchPhrase + "'  ";
                }
            }
            if (startPeriod.ToString().Length == 4 && endPeriod.ToString().Length == 4)
            {
                sql += " and Period between '"+ startPeriod + "' and '" + endPeriod + "' ";
            }

            if (startPeriod.ToString().Length == 4 && endPeriod.ToString().Length != 4)
            {
                sql += " and Period between '" + startPeriod + "' and '" + startPeriod + "' ";
            }

            if (startPeriod.ToString().Length != 4 && endPeriod.ToString().Length == 4)
            {
                sql += " and Period between '" + endPeriod + "' and '" + endPeriod + "' ";
            }

            sql += " order by period desc";


            contrib = _context.Contributions.FromSqlRaw<Contribution>(sql)
                  .ToList();

            return View("Contributions", contrib);
        }
        public IActionResult Contribution()
        {
            return View();
        }


    }
}
