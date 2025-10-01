using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class MemberContributionsController(
    IConverter converter,
    IHttpContextAccessor accessor,
    IOptions<ApplicationSettings> applicationSettingsOptions) : Controller
{
    private readonly ApplicationSettings _applicationSettingsOptions = applicationSettingsOptions.Value;
    private IHttpContextAccessor _accessor = accessor;
    private IConverter _converter = converter;

    private ContributionResponseDto contributionResponse = new();

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> GetContributionsAsync(ContributionRequestDto req)
    {
        string memberApiUrl = _applicationSettingsOptions.MemberApiUrl;
        using (HttpClient http = new())
        {
            string st = Convert.ToDateTime(req.StartDate).ToString("yyyyMMdd");
            string end = Convert.ToDateTime(req.EndDate).ToString("yyyyMMdd");
            req.EndDate = end;
            req.StartDate = st;

            string myContent = JsonConvert.SerializeObject(req);
            byte[] buffer = Encoding.UTF8.GetBytes(myContent);
            ByteArrayContent byteContent = new(buffer);
            byteContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");
            HttpResponseMessage response = await http.PostAsync(memberApiUrl + "/api/v1/contributions", byteContent);
            string responseStr = await response.Content.ReadAsStringAsync();
            contributionResponse = JsonConvert.DeserializeObject<ContributionResponseDto>(responseStr);
        }

        if (contributionResponse.StatusCode == 200) return PartialView("_Contributions", contributionResponse);

        // ModelState.AddModelError(string.Empty, );
        return PartialView("_Contributions", contributionResponse);
    }
}