using Microsoft.AspNetCore.Mvc;
using Portal.Convertors;
using Portal.Staff.EmployerContributions.Dtos;
using Portal.Staff.EmployerContributions.Services.Find;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portal.Staff.EmployerContributions.Controllers
{
    [ResponseCache(Duration = 120, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class EmployerContributionsController : Controller

    {
        private readonly IPeriodToDateConvertor _periodToDateConvertor;
        private readonly IFindEmployerContributionsService _findEmployerContributionsService;
        private readonly IFindContributionDeclarationsService _findContributionDeclarationsService;
        public EmployerContributionsController(IPeriodToDateConvertor periodToDateConvertor, IFindEmployerContributionsService findEmployerContributionsService,
            IFindContributionDeclarationsService findContributionDeclarationsService)
        {
            _periodToDateConvertor = periodToDateConvertor;
            _findEmployerContributionsService = findEmployerContributionsService;
            _findContributionDeclarationsService = findContributionDeclarationsService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetContributions(GetContributionsViewModel getContributionsViewModel)
        {
            List<ContributionsDto> contributions = new();
            DateTime StartDate = _periodToDateConvertor.ConvertToDate(getContributionsViewModel.PeriodStart, "start");
            DateTime EndDate = _periodToDateConvertor.ConvertToDate(getContributionsViewModel.PeriodEnd, "end");
            if (StartDate == new DateTime(1900, 12, 31))
                ModelState.AddModelError("PeriodStart", "Invalid Starting period.");
            if (EndDate == new DateTime(1900, 12, 31))
                ModelState.AddModelError("PeriodEnd", "Invalid Ending period.");
            if (StartDate > EndDate)
                ModelState.AddModelError("PeriodStart", "Starting period cannot be greater than Ending period.");
            if (ModelState.IsValid)
            {
                GetContributionsReportRequestDto reportRequestDto = new GetContributionsReportRequestDto()
                {
                    SsrNumber = getContributionsViewModel.SsrNumber,
                    BusinessPartnerNumber = getContributionsViewModel.BusinessPartnerNumber,
                    PeriodFrom = StartDate.ToString("yyMM"),
                    PeriodTo = EndDate.ToString("yyMM"),
                    UserName =  string.Empty
                };
                contributions = await _findEmployerContributionsService.GetContributionsReportAsync(reportRequestDto);
            }

            //*

            return View("ContributionsReport", contributions);
        }

        public IActionResult Declarations()
        {
            return View();
        }

        public async Task<IActionResult> GetDeclarations([FromBody] ContributionDeclarationRequestDto contributionDeclarationRequest)
        {
            

            List<ContributionDeclarationDto> declarations = new();
            try
            {
                declarations = await _findContributionDeclarationsService.GetDeclarationsReportAsync(contributionDeclarationRequest);
            }
            catch (Exception)
            {
                //ModelState.AddModelError("", "No records to show");
                //return View("Index")
            }
            return PartialView("_ContributionDeclarationPartial", declarations);
        }

    }
}
