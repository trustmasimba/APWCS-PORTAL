using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Portal.Models;
using Portal.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
//using Serilog.Context;
using Portal.Areas.Identity.Data;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers
{
    [Authorize(Roles = "Administrator")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class RoleController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly AuthDbContext _context;
        private IHttpContextAccessor _accessor;


        public RoleController(RoleManager<IdentityRole> roleMgr, UserManager<ApplicationUser> userManager, AuthDbContext context, IHttpContextAccessor accessor)
        {
            roleManager = roleMgr;
            _context = context;
            _accessor = accessor;
            _userManager = userManager;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var roles = roleManager.Roles;
            return View(roles);
        }

        [HttpGet]
        public IActionResult Add() 
        {
            
            return View();
        
        }

        [HttpPost]
        public async Task<IActionResult> Add(Role model)
        {
            var user = await _userManager.GetUserAsync(User);
            //LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            //LogContext.PushProperty("SsrNumber", _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber);
            //LogContext.PushProperty("Username", user.Email);
            if (ModelState.IsValid)
            {
                IdentityRole identityRole = new IdentityRole
                {
                    Name = model.RoleName
                };
                IdentityResult result = await roleManager.CreateAsync(identityRole);

                if (result.Succeeded) 
                {
                    //Serilog.Log.Information($"Add Roles: Successfully added role : {model.RoleName}.");
                    return RedirectToAction("Index", "Role");
                }

                foreach (IdentityError error in result.Errors) 
                {
                    //Serilog.Log.Error($"Add Roles: Failed to added role : {error.Description}.");
                    ModelState.AddModelError("", error.Description);
                }
            }
            
            return View(model);

        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            // Find the role by Role ID
            var user = await _userManager.GetUserAsync(User);
            //LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            //LogContext.PushProperty("SsrNumber", _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber);
            //LogContext.PushProperty("Username", user.Email);

            var role = await roleManager.FindByIdAsync(id);

            if (role == null)
            {
                ViewBag.ErrorMessage = $"Role with Id = {id} cannot be found";
                //Serilog.Log.Error($"Add Roles: {ViewBag.ErrorMessage}.");
                return View("NotFound");
            }

            var model = new EditRole
            {
                Id = role.Id,
                RoleName = role.Name
            };

            return View(model);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditRole model)
        {
            var role = await roleManager.FindByIdAsync(model.Id);
            string ipAddr = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            String _username = HttpContext.User.Identity.Name;

            //LogContext.PushProperty("HostMachine", ipAddr);
            //LogContext.PushProperty("SsrNumber", _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber);
            //LogContext.PushProperty("Username", _username);

            if (role == null)
            {
                ViewBag.ErrorMessage = $"Role with Id = {model.Id} cannot be found";
                //Serilog.Log.Error($"Edit Roles: {ViewBag.ErrorMessage}.");
                return View("NotFound");
            }
            else
            {
                role.Name = model.RoleName;

                // Update the Role using UpdateAsync
                var result = await roleManager.UpdateAsync(role);

                if (result.Succeeded)
                {
                   // Serilog.Log.Information($"Edit Roles: Updated role with id: {model.Id}  to {model.RoleName}.");
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                //Serilog.Log.Information($"Edit Roles: Failed to update role with id: {model.RoleName}.");
                return View(model);
            }
        }


        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            IdentityRole role = await roleManager.FindByIdAsync(id);
            string ipAddr = _accessor.HttpContext.Connection.RemoteIpAddress.ToString();
            String _username = HttpContext.User.Identity.Name;

            //LogContext.PushProperty("HostMachine", ipAddr);
            //LogContext.PushProperty("SsrNumber", _userManager.GetUserAsync(HttpContext.User).Result.SsrNumber);
            //LogContext.PushProperty("Username", _username);

            if (role != null)
            {
                string roleName = role.Name;
                string roleId = role.Id;

                IdentityResult result = await roleManager.DeleteAsync(role);
                if (result.Succeeded)
                {
                    //Serilog.Log.Information($"Delete Role: Deleted role with id:  {roleId} and name {roleName} ");
                    return RedirectToAction("Index", "Home");
                }

                foreach (IdentityError error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                    //Serilog.Log.Error($"Delete Role: Error - {error.Description} ");
                }
            }
            else
            {
                //Serilog.Log.Information($"Delete Role: Failed to delete role with id: {id},  role not found.");
                ModelState.AddModelError("", "No role found");
            }
            
            return View("Index", roleManager.Roles);
        }
    }
}
