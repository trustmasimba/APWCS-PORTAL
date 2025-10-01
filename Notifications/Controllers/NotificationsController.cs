using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Portal.Areas.Identity.Data;
using Portal.Models;
using Portal.Notifications.Dtos;
using Portal.Notifications.Services.Find;
using Portal.Notifications.Services.Update;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Notifications.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class NotificationsController : Controller
    {
        private readonly IFindNotificationsService _findNotificationsService;
        private readonly IUpdateNotificationReadStatusService _updateNotificationReadStatusService;
        private readonly UserManager<ApplicationUser> _userManager;
        public NotificationsController(IFindNotificationsService findNotificationsService, 
                                       IUpdateNotificationReadStatusService updateNotificationReadStatusService, 
                                       UserManager<ApplicationUser> userManager)
        {
            _findNotificationsService = findNotificationsService;
            _updateNotificationReadStatusService = updateNotificationReadStatusService;
            _userManager = userManager; 
        }

        public async Task<JsonResult> GetNotificationsAsync(string Profile)
        {
            string currentUser = string.Empty;
            if (Profile.Equals("Member") == true)
            {
                string token = HttpContext.Session.GetString("access_token");
                currentUser = GetUserName(token);
            }
            else if (Profile.Equals("Employer") == true)
            {
                currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            }
            else
            {
                currentUser = string.Empty;
            }
            GetUserNotificationsRequestDto getUserNotificationsRequest = new()
            {
                Profile = Profile,
                RecipientUsername = currentUser
            };
            List<NotificationDto> fg = await _findNotificationsService.GetUserNotificationsAsync(getUserNotificationsRequest);
            return Json(fg.Where(x => x.IsRead == false).ToList());
        }

        public async Task<IActionResult> AllNotificationsAsync(string Profile)
        {
            try
            {
                string currentUser = string.Empty;
                if (NullToString(Profile).Equals("Member") == true)
                {
                    string token = HttpContext.Session.GetString("access_token");
                    currentUser = GetUserName(token);
                }
                else if (NullToString(Profile).Equals("Employer") == true)
                {
                    currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
                }
                else
                {
                    currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
                }

                GetUserNotificationsRequestDto getUserNotificationsRequest = new()
                {
                    Profile = Profile,
                    RecipientUsername = currentUser
                };
                List<NotificationDto> fg = await _findNotificationsService.GetUserNotificationsAsync(getUserNotificationsRequest);

                if (Profile.Equals("Member") == true)
                    return View("AllMemberNotifications", fg);
                else if (Profile.Equals("Employer") == true)
                    return View("AllNotifications", fg);
                else
                    return View("AllNotifications", fg);
            }catch(Exception ex)
            {
                return RedirectToAction("Index", "Home");
            }
            
        }

        private string GetUserName(string token)
        {
            string usename = string.Empty;
            if (token != null)
            {
                var stream = token;
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(stream);
                var tokenS = handler.ReadToken(stream) as JwtSecurityToken;
                usename = tokenS.Claims.First(claim => claim.Type == "username").Value;
            }
            return usename;
        }

        public async Task<IActionResult> AllMemberNotificationsAsync()
        {
            string token = HttpContext.Session.GetString("access_token");
            string currentUser = GetUserName(token);
            GetUserNotificationsRequestDto getUserNotificationsRequest = new()
            {
                Profile = "Member",
                RecipientUsername = currentUser
            };
            List<NotificationDto> fg = await _findNotificationsService.GetUserNotificationsAsync(getUserNotificationsRequest);
            return View("AllMemberNotifications", fg);
        }


        static string NullToString(object Value)
        {

            // Value.ToString() allows for Value being DBNull, but will also convert int, double, etc.
            return Value == null ? "" : Value.ToString();

            // If this is not what you want then this form may suit you better, handles 'Null' and DBNull otherwise tries a straight cast
            // which will throw if Value isn't actually a string object.
            //return Value == null || Value == DBNull.Value ? "" : (string)Value;
        }

        public async Task<ActionResult> GetNotificationByIdAsync(string Id)
        {
            string currentUser = _userManager.GetUserAsync(HttpContext.User).Result.Email;
            Notification notification = await _findNotificationsService.GetNotification(Id);
            if(notification is not null)
            {
                UpdateReadStatusRequestDto updateReadStatusRequest = new()
                {
                    NotificationId = Convert.ToInt32(Id),
                    UpdatedBy = currentUser
                };
                bool HasUpdated = await _updateNotificationReadStatusService.SaveAsync(updateReadStatusRequest);
                return View("Read", notification);
            }
            return RedirectToAction("Index","Home");
        }

    }
}
