using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Portal.Areas.Identity.Data;
using Portal.Data;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

//using Serilog.Context;

namespace Portal.Controllers
{

    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [Authorize(Roles = "Administrator, Director")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AuthDbContext _context;
        private IHttpContextAccessor _accessor;


        public UsersController(UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager, AuthDbContext context,
            IHttpContextAccessor accessor)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _accessor = accessor;
        }

        public List<UserModel> Users = new List<UserModel>();


        public async Task<IActionResult> Index()
        {
            var _user = await _userManager.Users.ToListAsync();
            foreach (var U in _user)
            {
                UserModel X = new UserModel
                {
                    userId = U.Id,
                    Usernames = U.UserName,
                    FullName = U.FirstName + " " + U.LastName,
                    IDNo = U.IDNumber,
                    Organiation = U.Organisation
                };
                var roles = await _userManager.GetRolesAsync(U);
                X.userRoles = "";
                foreach (var r in roles)
                {
                    if (!X.userRoles.Contains(","))
                    {
                        if (!X.userRoles.Equals(""))
                        {
                            X.userRoles += "," + r;
                        }
                        else
                        {
                            X.userRoles += r;
                        }

                    }
                    else
                    {
                        X.userRoles += "," + r;
                    }
                }

                Users.Add(X);

            }
            return View(Users);
        }


        [HttpGet]

        public async Task<IActionResult> ListUsers()
        {

            string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber.ToUpper();
            List<ApplicationUser> _user = new List<ApplicationUser>();
            if (User.IsInRole("Administrator")) _user = await _userManager.Users.ToListAsync();
            else _user = await _userManager.Users.Where(u => u.SSRNumber == ssrNumber).ToListAsync();

            //var _user = await _userManager.Users.ToListAsync();
            foreach (var U in _user)
            {
                UserModel X = new UserModel
                {
                    userId = U.Id,
                    Usernames = U.UserName,
                    FullName = U.FirstName + " " + U.LastName,
                    IDNo = U.IDNumber,
                    Organiation = U.Organisation,
                    SSRNumber = U.SSRNumber,
                    EmailConfirmed = U.EmailConfirmed,
                    PhoneNumber = U.PhoneNumber,
                    AccessFailedCount = U.AccessFailedCount,
                    LockoutEnabled = U.LockoutEnabled,
                    DateEntered = U.DateEntered,
                    Active = U.Active,
                };
                var roles = await _userManager.GetRolesAsync(U);
                X.userRoles = "";
                foreach (var r in roles)
                {
                    if (!X.userRoles.Contains(","))
                    {
                        if (!X.userRoles.Equals(""))
                        {
                            X.userRoles += "," + r;
                        }
                        else
                        {
                            X.userRoles += r;
                        }

                    }
                    else
                    {
                        X.userRoles += "," + r;
                    }
                }

                Users.Add(X);

            }

            //if (User.IsInRole("Administrator"))
            return View(Users);
            //else
            //{
            //    List<UserModel> xy;
            //    string ssrNumber = _userManager.GetUserAsync(HttpContext.User).Result.SSRNumber.ToUpper();

            //    xy = Users.Where(x =>x.SSRNumber != null && x.SSRNumber.ToUpper().Equals(ssrNumber) ).ToList();
            //    return View(xy);
            //}
        }


        [HttpGet]
        public async Task<IActionResult> Assign(string id)
        {
            UserRoles model = new UserRoles
            {
                UserId = id
            };
            var user = await _userManager.FindByIdAsync(id);
            model.Usernames = user.UserName;
            model.FullName = user.FirstName + " " + user.LastName;
            model.IDNo = user.IDNumber;
            model.Organiation = user.Organisation;
            var roleList = _roleManager.Roles.Select(r => new { r.Id, r.Name }).ToList();
            model.RoleSelectList = new SelectList(roleList, "Id", "Name");

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Assign(UserRoles model)
        {
            var role = await _roleManager.FindByIdAsync(model.RoleId);
            var userid = model.UserId;
            var user = await _userManager.FindByIdAsync(model.UserId);
            string ipAddr = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            //String _username = HttpContext.User.Identity.Name;

            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;

            //LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            //LogContext.PushProperty("Username", currentUser);
            if (role == null)
            {
                ViewBag.ErrorMessage = $"Role with Id = {model.RoleId} cannot be found";
                //Serilog.Log.Error($"Assign Role => {ViewBag.ErrorMessage}.");
                return View("NotFound");
            }
            else if (userid == null)
            {
                ViewBag.ErrorMessage = $"Role with Id = {model.Usernames} cannot be found";
                // Serilog.Log.Error($"Assign Role => {ViewBag.ErrorMessage}.");
                return View("NotFound");
            }
            else
            {
                // Update the Role using UpdateAsync
                var result = await _userManager.AddToRoleAsync(user, role.Name);

                if (result.Succeeded)
                {
                    // Serilog.Log.Information($"Assign Role => Assigned role  {role.Name} to user: {user.UserName}.");
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                    // Serilog.Log.Error($"Assign Role => Failed to assign role with {error.Description}.");
                }
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Revoke(string id)
        {
            UserRoles model = new UserRoles
            {
                UserId = id
            };
            var user = await _userManager.FindByIdAsync(id);
            model.Usernames = user.UserName;
            model.FullName = user.FirstName + " " + user.LastName;
            model.IDNo = user.IDNumber;
            model.Organiation = user.Organisation;
            //var roleList = _userManager.GetRolesAsync(user).Result.ToList();


            var roleList = _roleManager.Roles.Select(r => new { r.Id, r.Name }).ToList();
            model.RoleSelectList = new SelectList(roleList, "Id", "Name");

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AccountMgr(string id)
        {

            var user = await _userManager.FindByIdAsync(id);
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            //LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            //LogContext.PushProperty("Username", currentUser);


            string msg;

            if (user.Active == true)
            {
                msg = "Account De-activated.";
                user.Active = false;
            }
            else
            {
                msg = "Account Activated.";
                user.Active = true;
            }

            //var roleList = _userManager.GetRolesAsync(user).Result.ToList();
            await _userManager.UpdateAsync(user);
            string ipAddr = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            String _username = HttpContext.User.Identity.Name;
            //AuditLog al = new AuditLog(_context, _username, msg, ipAddr);
            //al.AddActivity();

            //Serilog.Log.Information($"Account Activation => {msg} with name {user.Email}.");
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Revoke(UserRoles model)
        {
            var role = await _roleManager.FindByIdAsync(model.RoleId);
            var user = await _userManager.FindByIdAsync(model.UserId);
            string ipAddr = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            //String _username = HttpContext.User.Identity.Name;

            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            ////LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            ////LogContext.PushProperty("Username", currentUser);

            if (role.Name == null)
            {
                ViewBag.ErrorMessage = $"Role with Id = {model.RoleId} cannot be found";
                // Serilog.Log.Error($"Roles => {ViewBag.ErrorMessage}.");
                return View("NotFound");
            }
            else if (await _userManager.IsInRoleAsync(user, role.Name) == false)
            {
                ViewBag.ErrorMessage = $"User  has not been assigned role {role.Name}.";
                // Serilog.Log.Error($"Roles => {ViewBag.ErrorMessage}.");
                return View("NotFound");
            }
            else if (model.UserId == null)
            {
                ViewBag.ErrorMessage = $"Role with Id = {model.Usernames} cannot be found";
                // Serilog.Log.Error($"Roles => {ViewBag.ErrorMessage}.");
                return View("NotFound");
            }
            else
            {

                // Update the Role using UpdateAsync
                var result = await _userManager.RemoveFromRoleAsync(user, role.Name); ;

                if (result.Succeeded)
                {
                    //Serilog.Log.Information($"Roles => Removed role: {role.Name} to user: {user.UserName}");
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                    // Serilog.Log.Information($"Roles => {error.Description}");
                }
                return View(model);
            }
        }


    }
}
