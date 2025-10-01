using Microsoft.AspNetCore.Mvc;
using Portal.Staff.FactoryInspection.Dtos;
using Portal.Staff.FactoryInspection.Services;
using System.Threading.Tasks;

namespace Portal.Staff.FactoryInspection.Controleers
{
    public class FactoryController : Controller
    {
        private readonly IFactoryService _factoryService;

        public FactoryController(IFactoryService factoryService)
        {
            _factoryService = factoryService;
        }

        /// <summary>
        /// GET /Factory/Search
        /// Renders an empty form where the user can enter either a
        /// Certificate Number or a Business Partner Number.
        /// </summary>
        [HttpGet]
        public IActionResult Search()
        {
            // Return a fresh ViewModel so that the view only shows the two inputs.
            return View(new FactorySearchViewModel());
        }

        /// <summary>
        /// POST /Factory/Search
        /// Binds FactoryCertificateNumber and/or BusinessPartnerNumber from the form.
        /// Calls the service to perform the lookup. If no factory is found or an SP error occurs,
        /// displays a validation summary. Otherwise, repopulates the four output fields.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Search(FactorySearchViewModel model)
        {
            // If both inputs are blank or invalid, ModelState will already contain an error.
            // We'll let the service layer handle the “at least one must be provided” logic.
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Call our service, which handles:
            //  1) Looking up Certificate Number from BP Number if needed
            //  2) Calling FAC.uspFindFactoryByFactoryCertificateNumber
            //  3) Building a single Address string
            var lookupResult = await _factoryService.LookupFactoryAsync(
                model.FactoryCertificateNumber,
                model.BusinessPartnerNumber
            );

            // If the stored procedure itself returned an ErrorNumber ≠ 0, display it:
            if (lookupResult.ErrorNumber.HasValue && lookupResult.ErrorNumber.Value != 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    $"Database Error #{lookupResult.ErrorNumber}: {lookupResult.ErrorMessage}"
                );
                return View(model);
            }

            // If RowsAffected == 0, no matching factory was found:
            if (lookupResult.RowsAffected.HasValue && lookupResult.RowsAffected.Value == 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    lookupResult.ErrorMessage ?? "No factory found matching the given data."
                );
                return View(model);
            }

            // Otherwise, copy the four fields into our posted model so they render in the view:
            model.FactoryName = lookupResult.FactoryName;
            model.Address = lookupResult.Address;
            model.TradingStatus = lookupResult.TradingStatus;
            model.RegistrationYear = lookupResult.RegistrationYear;

            // Render the same view, now with the four output fields filled in read‐only.
            return View(model);
        }
    }
}