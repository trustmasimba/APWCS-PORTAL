using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Portal.Areas.Identity.Data;
using Portal.EmploymentsConfirmation.Models;
using Portal.EmploymentsConfirmation.Services;
using Portal.Services.Currency.GetCurrencyDropDownElements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.EmploymentsConfirmation.Controllers
{
    [Route("EmploymentsConfirmation")]
    public class EmploymentsConfirmationController : Controller
    {
        private readonly IEmploymentsConfirmationServices _employmentService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IGetCurrencyDropDownElementsService _currencyService;

        public EmploymentsConfirmationController(
            IEmploymentsConfirmationServices employmentService,
            UserManager<ApplicationUser> userManager,
            IGetCurrencyDropDownElementsService currencyService)
        {
            _employmentService = employmentService;
            _userManager = userManager;
            _currencyService = currencyService;
        }

        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            var model = new EmploymentsConfirmationViewModel();

            try
            {
                var currentUser = await _userManager.GetUserAsync(HttpContext.User);

                if (currentUser != null && !string.IsNullOrEmpty(currentUser.SSRNumber))
                {
                    model.SSRNumber = currentUser.SSRNumber;
                    model.EmploymentsConfirmationRecords = await _employmentService.GetPendingEmploymentsConfirmationBySSRNumberAsync(currentUser.SSRNumber);
                }
                else
                {
                    TempData["Error"] = "SSR Number not found for the current user.";
                }

                // Load currencies from database
                try
                {
                    model.Currencies = _currencyService.GetCurrencyDropDownElements();

                    // Set the first currency as selected by default (if any currencies exist)
                    if (model.Currencies.Any())
                    {
                        model.Currencies.First().Selected = true;
                    }
                }
                catch (Exception currencyEx)
                {
                    // Log the currency error but don't break the page
                    // Add fallback currencies if service fails
                    model.Currencies = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
                    {
                        new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Text = "USD", Value = "USD", Selected = true },
                        new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Text = "ZWL", Value = "ZWL" },
                        new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Text = "EUR", Value = "EUR" },
                        new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Text = "GBP", Value = "GBP" }
                    };

                    TempData["Warning"] = "Unable to load currencies from database. Using default options.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while fetching employment records.";

                // Ensure currencies are still loaded even if main data fails
                try
                {
                    model.Currencies = _currencyService.GetCurrencyDropDownElements();
                    if (model.Currencies.Any())
                    {
                        model.Currencies.First().Selected = true;
                    }
                }
                catch
                {
                    // Use fallback currencies
                    model.Currencies = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>
                    {
                        new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Text = "USD", Value = "USD", Selected = true },
                        new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Text = "ZWL", Value = "ZWL" },
                        new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Text = "EUR", Value = "EUR" },
                        new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Text = "GBP", Value = "GBP" }
                    };
                }
            }

            return View(model);
        }

        [HttpPost]
        [Route("AddEmployment")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEmployment(EmploymentsConfirmationModel model)
        {
            try
            {
                if (model == null)
                {
                    TempData["Error"] = "No data received. Please try again.";
                    return RedirectToAction("Index");
                }

                if (!ModelState.IsValid)
                {
                    TempData["Error"] = "Please fill in all required fields correctly.";
                    return RedirectToAction("Index");
                }

                var currentUser = await _userManager.GetUserAsync(HttpContext.User);
                if (currentUser == null || string.IsNullOrEmpty(currentUser.SSRNumber))
                {
                    TempData["Error"] = "User information not found.";
                    return RedirectToAction("Index");
                }

                model.SSRNumber = currentUser.SSRNumber;

                // Data cleanup and validation
                model.UserName = (User.Identity.Name ?? "System").Trim();
                if (model.UserName.Length > 120) model.UserName = model.UserName.Substring(0, 120);

                model.CreationSource = "PORTAL";

                model.MemberIdNumber = (model.MemberIdNumber ?? "").Trim();
                if (model.MemberIdNumber.Length > 50) model.MemberIdNumber = model.MemberIdNumber.Substring(0, 50);

                model.SSNNumber = (model.SSNNumber ?? model.MemberIdNumber ?? "N/A").Trim();
                if (model.SSNNumber.Length > 20) model.SSNNumber = model.SSNNumber.Substring(0, 20);

                model.Firstname = (model.Firstname ?? "Portal").Trim();
                if (model.Firstname.Length > 100) model.Firstname = model.Firstname.Substring(0, 100);

                model.Surname = (model.Surname ?? "User").Trim();
                if (model.Surname.Length > 100) model.Surname = model.Surname.Substring(0, 100);

                model.NameOfEmployer = (model.NameOfEmployer ?? "").Trim();
                if (model.NameOfEmployer.Length > 100) model.NameOfEmployer = model.NameOfEmployer.Substring(0, 100);

                model.Currency = (model.Currency ?? "").Trim();
                if (model.Currency.Length > 6) model.Currency = model.Currency.Substring(0, 6);

                model.CauseOfClaim = (model.CauseOfClaim ?? "Employment Confirmation").Trim();
                if (model.CauseOfClaim.Length > 50) model.CauseOfClaim = model.CauseOfClaim.Substring(0, 50);

                if (!model.DateOfBirth.HasValue)
                {
                    model.DateOfBirth = new DateTime(1900, 1, 1);
                }

                // Final validation
                if (string.IsNullOrEmpty(model.MemberIdNumber) ||
                    string.IsNullOrEmpty(model.Currency) ||
                    !model.LastSalary.HasValue ||
                    model.LastSalary <= 0 ||
                    !model.FromDate.HasValue)
                {
                    TempData["Error"] = "Please fill in all required fields (Member ID, Currency, Last Salary, and Start Date).";
                    return RedirectToAction("Index");
                }

                if (model.LastSalary > 999999999.99m)
                {
                    TempData["Error"] = "Last salary amount is too large.";
                    return RedirectToAction("Index");
                }

                if (model.ToDate.HasValue && model.FromDate.HasValue && model.ToDate < model.FromDate)
                {
                    TempData["Error"] = "Employment end date cannot be before start date.";
                    return RedirectToAction("Index");
                }

                var result = await _employmentService.UpdateEmploymentsConfirmationAsync(model);

                if (result.Success)
                {
                    TempData["Success"] = "Employment confirmation added successfully!";
                }
                else
                {
                    if (result.ErrorMessage?.Contains("already declared") == true)
                    {
                        TempData["Error"] = "This employment period has already been declared and is awaiting approval. Please check your pending confirmations.";
                    }
                    else
                    {
                        TempData["Error"] = $"Error adding employment confirmation: {result.ErrorMessage}";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [Route("UpdateEmploymentConfirmation")]
        public async Task<IActionResult> UpdateEmploymentConfirmation([FromBody] EmploymentsConfirmationModel model)
        {
            try
            {
                var currentUser = await _userManager.GetUserAsync(HttpContext.User);
                if (currentUser == null || string.IsNullOrEmpty(currentUser.SSRNumber))
                {
                    return Json(new { success = false, errorMessage = "User information not found." });
                }

                model.SSRNumber = currentUser.SSRNumber;
                model.UserName = User.Identity.Name ?? "System";
                model.CreationSource = "PORTAL";

                model.SSNNumber = model.SSNNumber ?? model.MemberIdNumber ?? "N/A";
                model.Firstname = model.Firstname ?? "Portal";
                model.Surname = model.Surname ?? "User";
                model.CauseOfClaim = model.CauseOfClaim ?? "Employment Confirmation";

                if (!model.DateOfBirth.HasValue)
                {
                    model.DateOfBirth = new DateTime(1900, 1, 1);
                }

                var result = await _employmentService.UpdateEmploymentsConfirmationAsync(model);

                return Json(new
                {
                    success = result.Success,
                    errorMessage = result.ErrorMessage,
                    rowsAffected = result.RowsAffected
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, errorMessage = ex.Message });
            }
        }

        [HttpPost]
        [Route("RejectEmploymentConfirmation")]
        public async Task<IActionResult> RejectEmploymentConfirmation([FromBody] RejectEmploymentModel model)
        {
            try
            {
                if (model == null)
                {
                    return Json(new { success = false, errorMessage = "No data received." });
                }

                var currentUser = await _userManager.GetUserAsync(HttpContext.User);
                if (currentUser == null || string.IsNullOrEmpty(currentUser.SSRNumber))
                {
                    return Json(new { success = false, errorMessage = "User information not found." });
                }

                // Validate required fields
                if (string.IsNullOrEmpty(model.MemberIdNumber))
                {
                    return Json(new { success = false, errorMessage = "Member ID Number is required." });
                }

                if (string.IsNullOrEmpty(model.NameOfEmployer))
                {
                    return Json(new { success = false, errorMessage = "Employer name is required." });
                }

                if (!model.FromDate.HasValue)
                {
                    return Json(new { success = false, errorMessage = "Employment start date is required." });
                }

                // Call the service to decline the employment confirmation with reference number
                var result = await _employmentService.DeclineEmploymentConfirmationAsync(
                    model.ReferenceNumber,           // long? referenceNumber (first parameter)
                    model.MemberIdNumber,            // string memberIdNumber
                    model.NameOfEmployer,            // string nameOfEmployer
                    model.FromDate.Value,            // DateTime fromDate
                    currentUser.SSRNumber,           // string ssrNumber
                    User.Identity.Name ?? "System"   // string userName
                );

                if (result.Success)
                {
                    return Json(new
                    {
                        success = true,
                        message = result.ErrorMessage ?? "Employment confirmation declined successfully.",
                        rowsAffected = result.RowsAffected
                    });
                }
                else
                {
                    return Json(new
                    {
                        success = false,
                        errorMessage = result.ErrorMessage ?? "Failed to decline employment confirmation.",
                        errorNumber = result.ErrorNumber
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, errorMessage = $"An error occurred: {ex.Message}" });
            }
        }
    }
}