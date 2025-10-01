using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Portal.Staff.WifiRequest.Dtos;
using Portal.Staff.WifiRequest.Services.Find;
using Portal.Staff.WifiRequest.Services.Save;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Staff.WifiRequest.Controllers
{
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class WifirequestController : Controller
    {
        private readonly ISaveWifiRequestService _saveWifiRequestService;
        private readonly IFindWifiRequestsService _findWifiRequestsService;

        public WifirequestController(ISaveWifiRequestService saveWifiRequestService, IFindWifiRequestsService findWifiRequestsService)
        {
            _saveWifiRequestService = saveWifiRequestService;
            _findWifiRequestsService = findWifiRequestsService;
        }

        public IActionResult Index()
        {
            ViewBag.Result = null;
            var token = HttpContext.Session.GetString("staff_access_token");
            if (token != null)
            {
                var stream = token;
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(stream);
                var tokenS = handler.ReadToken(stream) as JwtSecurityToken;
                var fullname = tokenS.Claims.First(claim => claim.Type == "fullName").Value;
                WifiRequestDto requestDto = new()
                {
                    RequestedBy = tokenS.Claims.First(claim => claim.Type == "email").Value,
                    PersonVisited = tokenS.Claims.First(claim => claim.Type == "fullName").Value,
                    JobTitle = tokenS.Claims.First(claim => claim.Type == "role").Value,
                    CompanyName = string.Empty,
                    NumberOfTickets = null, 
                    GuestName = string.Empty,
                    ReasonForAccess = string.Empty
                };
                return View(requestDto);
            }
            else {
                ModelState.AddModelError("", "Session has expired, please sign out and login.");
                return View("StaffDashoard", "Index");
            }
        }

        public async Task<IActionResult> RequestForWifiAccessAsync(WifiRequestDto wifiRequest)
        {
            if (ModelState.IsValid)
            {
                bool isSaved = await _saveWifiRequestService.SaveWifiRequestAsync(wifiRequest);
                if (isSaved) {
                    ViewBag.Result = "Wifi token(s) request has been submitted succesfully.";
                    var token = HttpContext.Session.GetString("staff_access_token");
                    if (token != null)
                    {
                        var stream = token;
                        var handler = new JwtSecurityTokenHandler();
                        var jsonToken = handler.ReadToken(stream);
                        var tokenS = handler.ReadToken(stream) as JwtSecurityToken;
                        var fullname = tokenS.Claims.First(claim => claim.Type == "fullName").Value;
                        WifiRequestDto requestDto = new()
                        {
                            RequestedBy = tokenS.Claims.First(claim => claim.Type == "email").Value,
                            PersonVisited = tokenS.Claims.First(claim => claim.Type == "fullName").Value,
                            JobTitle = tokenS.Claims.First(claim => claim.Type == "role").Value,
                            CompanyName = string.Empty,
                            NumberOfTickets = null,
                            GuestName = string.Empty,
                            ReasonForAccess = string.Empty
                        };
                        return View("Index", requestDto);
                        //return View(requestDto);
                    }
                    else
                    {
                        ModelState.AddModelError("", "Session has expired, please sign out and login.");
                        return View("StaffDashoard", "Index");
                    }
                   
                }
                else {
                    ModelState.AddModelError("", "Failed to submit request, please try again.");
                    return View("Index");
                }
            }
            return View("Index", wifiRequest);
        }
        public IActionResult WifiAccessRequestsByRequestorAsync()
        {
            var token = HttpContext.Session.GetString("staff_access_token");
            if (token != null)
            {
                var stream = token;
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(stream);
                var tokenS = handler.ReadToken(stream) as JwtSecurityToken;
                var fullname = tokenS.Claims.First(claim => claim.Type == "fullName").Value;
                GetWifiPasswordRequestsDto getWifiPasswordRequests = new()
                {
                    RequestedByEmail = tokenS.Claims.First(claim => claim.Type == "email").Value,
                    FromDate = DateTime.Today,
                    ToDate = DateTime.Today,
                };
                return View(getWifiPasswordRequests);
            }
            else
            {
                ModelState.AddModelError("", "Session has expired, please sign out and login.");
                return View("StaffDashoard", "Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> WifiAccessRequestsByRequestorAsync(GetWifiPasswordRequestsDto getWifiPasswordRequests)
        {
            int result = DateTime.Compare(getWifiPasswordRequests.ToDate, getWifiPasswordRequests.FromDate);
            if (result < 0)  ModelState.AddModelError("", "End date cannot be less than Start date.");
            if (NullToString(getWifiPasswordRequests.RequestedByEmail).Length < 1) ModelState.AddModelError("", "Session has expired, please sign out and login.");
            if (ModelState.IsValid)
            {
                List<WifiPasswordRequestDto> wifiPasswordRequests = await _findWifiRequestsService.GetWifiRequestsByRequestorAsync(getWifiPasswordRequests);
               return View("WifiAccessRequests", wifiPasswordRequests);
            }
            return View("WifiAccessRequestsByRequestor", getWifiPasswordRequests);
        }

        public string NullToString(string value)
        {
            return value?.ToString() ?? string.Empty;
        }
    }
}
