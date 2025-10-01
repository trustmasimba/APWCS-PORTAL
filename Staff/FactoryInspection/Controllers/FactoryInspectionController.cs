using Microsoft.AspNetCore.Mvc;
using Portal.EmployerInspection.Dtos;
using Portal.Staff.FactoryInspection.Dtos;
using Portal.Staff.FactoryInspection.Services;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Portal.Areas.Identity.Data;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt; // Added for user claims

namespace Portal.Staff.FactoryInspection.Controleers
{
    public class FactoryInspectionController : Controller
    {
        private readonly IFactoryService _factoryService;
        private readonly UserManager<ApplicationUser> _userManager;

        public FactoryInspectionController(IFactoryService factoryService, UserManager<ApplicationUser> userManager)
        {
            _factoryService = factoryService;
            _userManager = userManager;
        }


        // Helper method to get current logged-in username
        private string GetCurrentUsername()
        {
            // Priority: token-based authenticated username from session
            var isVerified = HttpContext.Session.GetString("is_2fa_verified");
            if (isVerified == "true")
            {
                // You can optionally extract from the token as well if needed
                var token = HttpContext.Session.GetString("staff_access_token");
                if (!string.IsNullOrEmpty(token))
                {
                    try
                    {
                        var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);
                        var usernameFromToken = jwtToken.Claims
                            .FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.UniqueName || c.Type == "username" || c.Type == "sub")
                            ?.Value;

                        if (!string.IsNullOrEmpty(usernameFromToken))
                            return usernameFromToken;
                    }
                    catch
                    {
                        // Token invalid — fall back to session
                    }
                }

                // Fallback: use the last known username (e.g., from temp_username)
                var sessionUsername = HttpContext.Session.GetString("temp_username");
                if (!string.IsNullOrEmpty(sessionUsername))
                    return sessionUsername;
            }

            return "Anonymous";
        }



        //// GET: /FactoryInspection/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new FactoryInspectionViewModel
            {
                Defects = await InitializeDefectsFromDatabaseAsync(),
                // Set default inspection date
                InspectionDate = DateTime.Now,
                // Set current user as inspector
                InspectedBy = GetCurrentUsername().ToString(),
            };
            return View(model);
        }

        // POST: /FactoryInspection/Search
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Search(FactoryInspectionViewModel model)
        {
            // 1) Re-fill Defects so checkboxes persist
            var incomingDefects = model.Defects ?? new List<FactoryDefectItemDto>();
            model.Defects = await InitializeDefectsFromDatabaseAsync(incomingDefects);

            // 2) Validate that at least one of the two fields is non-empty
            bool hasFactoryNumber = !string.IsNullOrWhiteSpace(model.FactoryNumber);
            bool hasBusinessPartner = !string.IsNullOrWhiteSpace(model.BusinessPartner);

            if (!hasFactoryNumber && !hasBusinessPartner)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please enter either a Factory Certificate Number or a Business Partner Number."
                );
                return View("Index", model);
            }

            // 3) Attempt to parse BusinessPartner if provided
            long? bpNumber = null;
            if (hasBusinessPartner)
            {
                if (long.TryParse(model.BusinessPartner.Trim(), out var parsedBp))
                {
                    bpNumber = parsedBp;
                }
                else
                {
                    ModelState.AddModelError(
                        nameof(model.BusinessPartner),
                        "Business Partner must be a valid integer."
                    );
                    return View("Index", model);
                }
            }

            // 4) Call the service (using your existing method)
            var lookupResult = await _factoryService.LookupFactoryAsync(
                hasFactoryNumber ? model.FactoryNumber.Trim() : null,
                bpNumber
            );

            // 5) Handle SP errors
            if (lookupResult.ErrorNumber.HasValue && lookupResult.ErrorNumber.Value != 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    $"Database error #{lookupResult.ErrorNumber}: {lookupResult.ErrorMessage}"
                );
                return View("Index", model);
            }

            // 6) If no rows found
            if (lookupResult.RowsAffected.GetValueOrDefault(0) == 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    lookupResult.ErrorMessage ?? "No factory found matching the given criteria."
                );
                return View("Index", model);
            }

            // 7) Populate the result fields
            model.FactoryName = lookupResult.FactoryName;
            model.Address = lookupResult.Address;
            model.TradingStatus = lookupResult.TradingStatus;
            model.RegistrationYear = lookupResult.RegistrationYear;

            // 8) Set both keys:
            model.FactoryNumber = lookupResult.FactoryCertificateNumber;
            model.BusinessPartner = lookupResult.BusinessPartnerNumber?.ToString() ?? "";

            // 9) AUTO-POPULATE INSPECTED BY WITH CURRENT USER
            model.InspectedBy = GetCurrentUsername().ToString();

            // 10) Set current date as default inspection date if not already set
            if (!model.InspectionDate.HasValue)
            {
                model.InspectionDate = DateTime.Now;
            }

            // 11) Remove stale ModelState entries so HTML helpers re-render new values
            ModelState.Remove(nameof(model.Address));
            ModelState.Remove(nameof(model.FactoryName));
            ModelState.Remove(nameof(model.TradingStatus));
            ModelState.Remove(nameof(model.RegistrationYear));
            ModelState.Remove(nameof(model.FactoryNumber));
            ModelState.Remove(nameof(model.BusinessPartner));
            ModelState.Remove(nameof(model.InspectedBy)); // Added this line

            return View("Index", model);
        }

        // POST: /FactoryInspection/SendForApproval
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendForApproval(FactoryInspectionViewModel model)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(model.FactoryNumber))
                {
                    ModelState.AddModelError(string.Empty, "Please search for a factory first.");
                    model.Defects = await InitializeDefectsFromDatabaseAsync(model.Defects);
                    return View("Index", model);
                }

                // Handle document uploads - validate first
                if (model.DocumentFiles != null && model.DocumentFiles.Any())
                {
                    for (int i = 0; i < model.DocumentFiles.Count; i++)
                    {
                        var file = model.DocumentFiles[i];
                        if (file != null && file.Length > 0)
                        {
                            // Validate file size (5MB max)
                            if (file.Length > 5 * 1024 * 1024)
                            {
                                ModelState.AddModelError(string.Empty, $"File '{file.FileName}' exceeds 5MB limit.");
                                model.Defects = await InitializeDefectsFromDatabaseAsync(model.Defects);
                                return View("Index", model);
                            }

                            // Validate file type - FIXED Contains issue
                            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };
                            var fileExtension = Path.GetExtension(file.FileName).ToLower();
                            if (!allowedExtensions.Contains(fileExtension))
                            {
                                ModelState.AddModelError(string.Empty, $"File '{file.FileName}' has an unsupported format.");
                                model.Defects = await InitializeDefectsFromDatabaseAsync(model.Defects);
                                return View("Index", model);
                            }
                        }
                    }
                }

                // Get selected defect IDs
                var selectedDefectIds = model.Defects?.Where(d => d.IsChecked)
                                                   .Select(d => d.DefectId.ToString())
                                                   .ToList() ?? new List<string>();

                var defectIdsString = selectedDefectIds.Count > 0 ? string.Join(",", selectedDefectIds) : null;

                // Parse RegistrationYear to int if it's a string - Fixed conversion
                int? registrationYearInt = null;
                if (!string.IsNullOrEmpty(model.RegistrationYear) && int.TryParse(model.RegistrationYear, out var year))
                {
                    registrationYearInt = year;
                }

                // Call the main insertion procedure
                var result = await _factoryService.InsertInspectionFromPortalAsync(new FactoryInspectionRequestDto
                {
                    FactoryNumber = model.FactoryNumber,
                    BusinessPartner = model.BusinessPartner,
                    FactoryAddress = model.Address,
                    FactoryName = model.FactoryName,
                    TradingStatus = model.TradingStatus,
                    RegistrationYear = registrationYearInt,
                    ContactName = model.ContactName,
                    EmailAddress = model.EmailAddress,
                    PhoneNumber = model.PhoneNumber,
                    InspectionDate = model.InspectionDate ?? DateTime.Now,
                    InspectedBy = model.InspectedBy, // This will now be the current logged-in user
                    NextInspectionDate = model.NextInspectionDate,
                    Currency = model.Currency ?? "ZWL",
                    Amount = model.CurrencyAmount ?? 0, // Using CurrencyAmount from your view
                    RegistrationFee = model.RegistrationFee ?? 0,
                    ReceiptNumber = model.ReceiptNumber,
                    ComplianceStatus = model.ComplianceStatus ?? "Pending",
                    DefectIds = defectIdsString,

                    // Ablution Facilities - Updated structure
                    AblutionFromDate = model.AblutionFromDate,
                    AblutionToDate = model.AblutionToDate,
                    AblutionComments = model.AblutionComments,

                    // Number of Employees
                    MaleManagement = model.MaleManagement,
                    FemaleManagement = model.FemaleManagement,
                    MaleStaff = model.MaleStaff,
                    FemaleStaff = model.FemaleStaff,

                    // Toilet Facilities - Management
                    MgmtUrinals = model.MgmtUrinals,
                    MgmtWashBasins = model.MgmtWashBasins,
                    MgmtShower = model.MgmtShower,
                    MgmtWaterCistern = model.MgmtWaterCistern,

                    // Toilet Facilities - Staff
                    StaffUrinals = model.StaffUrinals,
                    StaffWashBasins = model.StaffWashBasins,
                    StaffShower = model.StaffShower,
                    StaffWaterCistern = model.StaffWaterCistern,

                    // Lockers/Change/Meal/Rest Room - Management
                    MgmtChangeRoom = model.MgmtChangeRoom,
                    MgmtLockers = model.MgmtLockers,
                    MgmtMealRooms = model.MgmtMealRooms,
                    MgmtRestRooms = model.MgmtRestRooms,

                    // Lockers/Change/Meal/Rest Room - Staff
                    StaffChangeRoom = model.StaffChangeRoom,
                    StaffLockers = model.StaffLockers,
                    StaffMealRooms = model.StaffMealRooms,
                    StaffRestRooms = model.StaffRestRooms,

                    AblutionSeq = model.AblutionSeq,

                    // Notes on Findings
                    GeneralFindings = model.GeneralFindings,
                    SafetyObservations = model.SafetyObservations,
                    ComplianceNotes = model.ComplianceNotes,
                    RecommendedActions = model.RecommendedActions,
                    TimelineForCorrections = model.TimelineForCorrections,

                    // Documents (store file paths and names)
                    CertificatesCopied = model.CertificatesCopied,
                    DocumentsVerified = model.DocumentsVerified,
                    PhotosTaken = model.PhotosTaken,
                    AdditionalDocuments = model.AdditionalDocuments
                });

                if (result.IsSuccess)
                {
                    var currentUser = GetCurrentUsername().ToString(); // Use our helper method instead

                    // Store ablution facility data separately
                    var ablutionInserted = await _factoryService.InsertAblutionFacilityFromUIAsync(
                        new FactoryInspectionRequestDto
                        {
                            BusinessPartner = model.BusinessPartner,
                            AblutionFromDate = model.AblutionFromDate,
                            AblutionToDate = model.AblutionToDate,
                            AblutionComments = model.AblutionComments,
                            MaleManagement = model.MaleManagement,
                            FemaleManagement = model.FemaleManagement,
                            MaleStaff = model.MaleStaff,
                            FemaleStaff = model.FemaleStaff,
                            MgmtUrinals = model.MgmtUrinals,
                            MgmtWashBasins = model.MgmtWashBasins,
                            MgmtShower = model.MgmtShower,
                            MgmtWaterCistern = model.MgmtWaterCistern,
                            StaffUrinals = model.StaffUrinals,
                            StaffWashBasins = model.StaffWashBasins,
                            StaffShower = model.StaffShower,
                            StaffWaterCistern = model.StaffWaterCistern,
                            MgmtChangeRoom = model.MgmtChangeRoom,
                            MgmtLockers = model.MgmtLockers,
                            MgmtMealRooms = model.MgmtMealRooms,
                            MgmtRestRooms = model.MgmtRestRooms,
                            StaffChangeRoom = model.StaffChangeRoom,
                            StaffLockers = model.StaffLockers,
                            StaffMealRooms = model.StaffMealRooms,
                            StaffRestRooms = model.StaffRestRooms,
                            AblutionSeq = model.AblutionSeq
                        },
                        currentUser
                    );

                    // Store uploaded documents in InspectionDocuments if inspection was successful
                    if (model.DocumentFiles != null && model.DocumentFiles.Any() && result.InspectionId.HasValue)
                    {
                        var documentsStored = await _factoryService.StoreInspectionDocumentsAsync(
                            result.InspectionId.Value,
                            model.FactoryNumber,
                            model.BusinessPartner,
                            model.DocumentFiles,
                            model.DocumentNames,
                            currentUser
                        );

                        if (!documentsStored)
                        {
                            TempData["Success"] = $"Inspection submitted successfully (ID: {result.InspectionId}), but some documents failed to upload.";
                        }
                        else if (!ablutionInserted)
                        {
                            TempData["Success"] = $"Inspection and documents submitted successfully (ID: {result.InspectionId}), but ablution data failed to update.";
                        }
                        else
                        {
                            TempData["Success"] = $"Inspection, documents, and ablution data submitted successfully. Inspection ID: {result.InspectionId}";
                        }
                    }
                    else
                    {
                        if (!ablutionInserted)
                        {
                            TempData["Success"] = $"Inspection submitted successfully (ID: {result.InspectionId}), but ablution data failed to update.";
                        }
                        else
                        {
                            TempData["Success"] = $"Inspection and ablution data submitted successfully. Inspection ID: {result.InspectionId}";
                        }
                    }

                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "An error occurred while saving the inspection.");
                    model.Defects = await InitializeDefectsFromDatabaseAsync(model.Defects);
                    return View("Index", model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
                model.Defects = await InitializeDefectsFromDatabaseAsync(model.Defects);
                return View("Index", model);
            }
        }


        private async Task<List<FactoryDefectItemDto>> InitializeDefectsFromDatabaseAsync(List<FactoryDefectItemDto> existing = null)
        {
            try
            {
                // Get defects from database via service using FAC.uspManageDefects
                var defectsFromAPI = await _factoryService.GetActiveDefectsAsync();

                if (existing == null || existing.Count == 0)
                    return defectsFromAPI;

                // Preserve checkbox states from existing defects
                foreach (var defect in defectsFromAPI)
                {
                    var match = existing.FirstOrDefault(x => x.DefectId == defect.DefectId);
                    if (match != null)
                    {
                        defect.IsChecked = match.IsChecked;
                    }
                }

                return defectsFromAPI;
            }
            catch (Exception ex)
            {
                // Log the exception (you might want to inject ILogger)
                throw new ApplicationException("Failed to load defects from database", ex);
            }
        }

        // GET: /FactoryInspection/GetAblutionData
        [HttpGet]
        public async Task<IActionResult> GetAblutionData(string factoryNumber, string businessPartner)
        {
            try
            {
                var ablutionData = await _factoryService.GetAblutionDataAsync(factoryNumber, businessPartner);

                return Json(new
                {
                    success = true,
                    ablutionData = new
                    {
                        maleManagement = ablutionData.MaleManagement,
                        femaleManagement = ablutionData.FemaleManagement,
                        maleStaff = ablutionData.MaleStaff,
                        femaleStaff = ablutionData.FemaleStaff,
                        mgmtUrinals = ablutionData.MgmtUrinals,
                        mgmtWashBasins = ablutionData.MgmtWashBasins,
                        mgmtShower = ablutionData.MgmtShower,
                        mgmtWaterCistern = ablutionData.MgmtWaterCistern,
                        staffUrinals = ablutionData.StaffUrinals,
                        staffWashBasins = ablutionData.StaffWashBasins,
                        staffShower = ablutionData.StaffShower,
                        staffWaterCistern = ablutionData.StaffWaterCistern,
                        mgmtChangeRoom = ablutionData.MgmtChangeRoom,
                        mgmtLockers = ablutionData.MgmtLockers,
                        mgmtMealRooms = ablutionData.MgmtMealRooms,
                        mgmtRestRooms = ablutionData.MgmtRestRooms,
                        staffChangeRoom = ablutionData.StaffChangeRoom,
                        staffLockers = ablutionData.StaffLockers,
                        staffMealRooms = ablutionData.StaffMealRooms,
                        staffRestRooms = ablutionData.StaffRestRooms,
                        fromDate = ablutionData.FromDate?.ToString("yyyy-MM-dd"),
                        toDate = ablutionData.ToDate?.ToString("yyyy-MM-dd"),
                        comments = ablutionData.Comments
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: /FactoryInspection/GetCurrentUser - Added for AJAX calls
        [HttpGet]
        public IActionResult GetCurrentUser()
        {
            return Json(new { username = GetCurrentUsername() });
        }

        // GET: /FactoryInspection/DownloadInspectionDocument
        [HttpGet]
        public async Task<IActionResult> DownloadInspectionDocument(int documentId)
        {
            try
            {
                var document = await _factoryService.GetDocumentForDownloadAsync(documentId);

                if (document == null)
                {
                    return NotFound("Document not found");
                }

                return File(document.FileContent, document.ContentType, document.OriginalFileName);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error downloading document: {ex.Message}");
            }
        }

        // GET: /FactoryInspection/GetInspectionDocumentsList
        [HttpGet]
        public async Task<IActionResult> GetInspectionDocumentsList(int inspectionId)
        {
            try
            {
                var documents = await _factoryService.GetInspectionDocumentsAsync(inspectionId);

                return Json(new
                {
                    success = true,
                    documents = documents.Select(d => new
                    {
                        documentId = d.DocumentId,
                        documentName = d.DocumentName,
                        originalFileName = d.OriginalFileName,
                        fileSize = d.FileSizeFormatted,
                        fileExtension = d.FileExtension,
                        documentType = d.DocumentType,
                        isVerified = d.IsVerified,
                        uploadedBy = d.UploadedBy,
                        dateUploaded = d.DateUploaded.ToString("yyyy-MM-dd HH:mm")
                    })
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}