// using System;
// using System.Net.Http;
// using System.Threading.Tasks;
// using DinkToPdf.Contracts;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.Extensions.Configuration;
// using Newtonsoft.Json;
// using Portal.AppClasses;
// using Portal.Models;
//
// namespace Portal.Controllers.MemberClaims
// {
//     public class MemberClaimsController : Controller
//     {
//
//         private IConverter _converter;
//         private IHttpContextAccessor _accessor;
//         private readonly IConfiguration _configuration;
//
//         FindClaimsResponseDto findClaimsResponseDto = new FindClaimsResponseDto();
//         GetCurrentUser getUser = new GetCurrentUser();
//         public MemberClaimsController(IConverter converter, IHttpContextAccessor accessor, IConfiguration configuration)
//         {
//             _converter = converter;
//             _accessor = accessor;
//             _configuration = configuration;
//         }
//         public async Task<IActionResult> IndexAsync()
//         {
//             
//             try
//             {
//                 string ApiUrl = _configuration["ApiUrl"];
//                 ViewData["error"] = "";
//                 string token = HttpContext.Session.GetString("access_token");
//                 if (token == null) return RedirectToRoute(new { action = "Login", controller = "Account", area = "Identity" });
//                 string SSN = getUser.Setting(token, "ssnNumber");
//                 string memberBPN = getUser.Setting(token, "businessPartnerNumber");
//                 //if (token != null)
//                 //{
//                 //var stream = token;
//                 //    var handler = new JwtSecurityTokenHandler();
//                 //    var jsonToken = handler.ReadToken(stream);
//                 //    var tokenS = handler.ReadToken(stream) as JwtSecurityToken;
//                 //    //var employeeBusinessPartnerNumber = tokenS.Claims.First(claim => claim.Type == "employeeBusinessPartnerNumber").Value;
//                 //    var businessPartnerNumber = tokenS.Claims.First(claim => claim.Type == "businessPartnerNumber").Value;
//
//                     // string requestUrl = ApiUrl + "/api/v1/claims/" + 501345176;
//                     string requestUrl = string.Concat(ApiUrl, "/api/v1/claims/", memberBPN);
//                     using (var http = new HttpClient())
//                     {
//                         var response = await http.GetAsync(requestUrl);
//                         var responseStr = await response.Content.ReadAsStringAsync();
//                         findClaimsResponseDto = JsonConvert.DeserializeObject<FindClaimsResponseDto>(responseStr);
//                     }
//                     if (findClaimsResponseDto.StatusCode == 200)
//                     {
//                         return View("Index", findClaimsResponseDto);
//                     }
//                     else
//                     {
//                         //ModelState.AddModelError(string.Empty, findpersonResponse.responseMessage);
//                         return View("Index", findClaimsResponseDto);
//                     }
//                 //}
//                 //else
//                 //{
//                 //    return View("Index", findClaimsResponseDto);
//                 //}
//             }
//             catch (Exception ex)
//             {
//                 return View("Index", findClaimsResponseDto);
//             }
//
//         }
//     }
// }

