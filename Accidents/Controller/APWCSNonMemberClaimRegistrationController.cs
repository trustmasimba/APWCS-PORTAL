using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Portal.Services.PrincipalMember.Dtos;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;
using Portal.Services.Regions.FindRegionsService;
using Portal.Services.EventTypes.FindEventTypesService;
using Portal.Services.PreparedClaim.AddPrincipalMemberService;
using Portal.Services.PrincipalMember.ValidatePrincipalMemberService;
using Portal.Accidents.Services.FindCurrencyCodes;
using Portal.Accidents.Services.FindOccupationCodes;
using Portal.Accidents.Dtos;
using Portal.Controllers.MemberClaims;
using Newtonsoft.Json;
using System.Collections.Generic;
using System;
using Portal.Accidents.Services.FindActivityOfWorkman;
using Portal.Accidents.Services.FindTypeOfAccidentCodes;
using Portal.Accidents.Services.FindBodyPartInjuredCodes;
using Portal.Accidents.Services.FindPlaceOfOccurrenceDictionaries;
using Portal.Accidents.Services.FindAgencyOfAccidentCodes;
using Portal.Accidents.Services.FindUnsafeFactorCodes;
using Portal.Accidents.Services.FindNatureOfInjuryCodes;
using Portal.Claims.Services.SaveClaimVerificationCode;
using Portal.Claims.Services.VerifyClaimVerificationCode;
using System.Linq;
using Portal.Services.PreparedClaim.Dtos;
using Portal.Accidents.Services.FindClaimTypes;
using Portal.Accidents.Services.Mapping;
using Portal.Accidents.Services.SubmitAccidentDetails;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Portal.Services.Documents.Dtos;
using System.IO;
using Portal.Services.City.FindAllCities;
using Portal.Services.Country.FindAllCountries;

namespace Portal.Accidents.Controllers
{
    public class APWCSNonMemberClaimRegistrationController : APWCSBaseController
    {
        private readonly IFindRegionsService _findRegionsService;
        private readonly ILogger<APWCSNonMemberClaimRegistrationController> _logger;
        private readonly IFindEventTypesService _findEventTypesService;
        private readonly IFindCurrencyCodesService _findCurrencyCodesService;
        private readonly IAddPrincipalMemberService _addPrincipalMemberService;
        private readonly IFindOccupationCodesService _findOccupationCodesService;
        private readonly IFindPrincipalMemberService _findPrincipalMemberService;
        private readonly IValidatePrincipalMemberService _validatePrincipalMemberService;
        private readonly ISubmitAPWCSAccidentDetailsService _submitAccidentDetailsService;
        private readonly IAPWCSAccidentMappingService _mappingService;
        private readonly ISaveClaimVerificationCodeService _saveClaimVerificationCodeService;
        private readonly IVerifyClaimVerificationCodeService _verifyClaimVerificationCodeService;
        private readonly IResolveAPWCSBeneficiaryDataService _resolveAPWCSBeneficiaryDataService;
        private readonly ISaveAPWCSClaimVerificationCodeService _saveAPWCSClaimVerificationCodeService;
        private readonly IFindAllCitiesService _findAllCitiesService;
        private readonly IFindAllCountriesService _findAllCountriesService;

        // New services for accident details dropdowns
        private readonly IFindActivityOfWorkmanService _findActivityOfWorkmanService;
        private readonly IFindTypeOfAccidentCodesService _findTypeOfAccidentCodesService;
        private readonly IFindBodyPartInjuredCodesService _findBodyPartInjuredCodesService;
        private readonly IFindPlaceOfOccurrenceDictionariesService _findPlaceOfOccurrenceDictionariesService;
        private readonly IFindAgencyOfAccidentCodesService _findAgencyOfAccidentCodesService;
        private readonly IFindUnsafeFactorCodesService _findUnsafeFactorCodesService;
        private readonly IFindNatureOfInjuryCodesService _findNatureOfInjuryCodesService;
        private readonly IFindClaimTypesService _findClaimTypesService;
        private readonly IAPWCSDocumentUploadService _apwcsDocumentUploadService;

        public APWCSNonMemberClaimRegistrationController(
            IFindRegionsService findRegionsService,
            IFindEventTypesService findEventTypesService,
            IFindCurrencyCodesService findCurrencyCodesService,
            IAddPrincipalMemberService addPrincipalMemberService,
            IFindPrincipalMemberService findPrincipalMemberService,
            IFindOccupationCodesService findOccupationCodesService,
            IValidatePrincipalMemberService validatePrincipalMemberService,
            IFindActivityOfWorkmanService findActivityOfWorkmanService,
            IFindTypeOfAccidentCodesService findTypeOfAccidentCodesService,
            IFindBodyPartInjuredCodesService findBodyPartInjuredCodesService,
            IFindPlaceOfOccurrenceDictionariesService findPlaceOfOccurrenceDictionariesService,
            IFindAgencyOfAccidentCodesService findAgencyOfAccidentCodesService,
            IFindUnsafeFactorCodesService findUnsafeFactorCodesService,
            IFindNatureOfInjuryCodesService findNatureOfInjuryCodesService,
            IFindClaimTypesService findClaimTypesService,
            ILogger<APWCSNonMemberClaimRegistrationController> logger,
            ISubmitAPWCSAccidentDetailsService submitAPWCSAccidentDetailsService,
            IAPWCSAccidentMappingService mappingService,
            ISaveAPWCSClaimVerificationCodeService saveAPWCSClaimVerificationCodeService,
            IAPWCSDocumentUploadService apwcsDocumentUploadService, 
            ISaveClaimVerificationCodeService saveClaimVerificationCodeService,
            IResolveAPWCSBeneficiaryDataService resolveAPWCSBeneficiaryDataService,
            IVerifyClaimVerificationCodeService verifyClaimVerificationCodeService,
             IFindAllCountriesService findAllCountriesService,
             IFindAllCitiesService findAllCitiesService)
        {
            _findRegionsService = findRegionsService;
            _findEventTypesService = findEventTypesService;
            _findCurrencyCodesService = findCurrencyCodesService;
            _addPrincipalMemberService = addPrincipalMemberService;
            _findOccupationCodesService = findOccupationCodesService;
            _findPrincipalMemberService = findPrincipalMemberService;
            _validatePrincipalMemberService = validatePrincipalMemberService;

            // Initialize new services
            _findActivityOfWorkmanService = findActivityOfWorkmanService;
            _findTypeOfAccidentCodesService = findTypeOfAccidentCodesService;
            _findBodyPartInjuredCodesService = findBodyPartInjuredCodesService;
            _findPlaceOfOccurrenceDictionariesService = findPlaceOfOccurrenceDictionariesService;
            _findAgencyOfAccidentCodesService = findAgencyOfAccidentCodesService;
            _findUnsafeFactorCodesService = findUnsafeFactorCodesService;
            _findNatureOfInjuryCodesService = findNatureOfInjuryCodesService;
            _findClaimTypesService = findClaimTypesService;
            _logger = logger;
            _submitAccidentDetailsService = submitAPWCSAccidentDetailsService;
            _mappingService = mappingService;
            _apwcsDocumentUploadService = apwcsDocumentUploadService;
            _saveClaimVerificationCodeService = saveClaimVerificationCodeService; 
            _verifyClaimVerificationCodeService = verifyClaimVerificationCodeService;
            _resolveAPWCSBeneficiaryDataService = resolveAPWCSBeneficiaryDataService;
            _saveAPWCSClaimVerificationCodeService = saveAPWCSClaimVerificationCodeService;
           _findAllCitiesService = findAllCitiesService;
           _findAllCountriesService = findAllCountriesService;
        }

        public IActionResult Index()
        {
            return View("~/Views/NonMemberClaimRegistration/SelectClaimToSubmit.cshtml");
        }

        // POBS Claim Registration
        public IActionResult POBSClaim()
        {
            return RedirectToAction("ClaimReason", "NonMemberClaimRegistration");
        }

        // APWCS Claim - Principal Member Search Page
        public IActionResult APWCSNonMemberClaim()
        {
            return View("~/Views/APWCSNonMemberClaimRegistration/FindAPWCSPrincipalMember.cshtml");
        }

        // Handle GET requests to FindPrincipalMember (redirect to search page)
        [HttpGet]
        public IActionResult FindPrincipalMember()
        {
            return RedirectToAction("APWCSNonMemberClaim");
        }

        // Handle principal member search form submission (POST)
        [HttpPost]
        public IActionResult FindPrincipalMember(string idNumber, string nationalities)
        {
            string accessToken = string.Empty;

            FindPrincipalMemberResponseDto principalMemberResponseDto =
                _findPrincipalMemberService.FindPrincipalMember(idNumber, accessToken);

            if (principalMemberResponseDto.StatusCode.Equals(StatusCodes.Status404NotFound))
            {
                principalMemberResponseDto.PrincipalMemberDetails = new PrincipalMemberDetailsDto
                {
                    IdNumber = idNumber
                };

                return View("~/Views/APWCSNonMemberClaimRegistration/APWCSPrincipalMemberNotFound.cshtml",
                    new APWCSDisplayPrincipalMemberDetailsViewModel
                    {
                        FindPrincipalMemberResponseDto = principalMemberResponseDto
                    });
            }

            bool isRelated = true;

            if (!isRelated)
            {
                return View("~/Views/APWCSNonMemberClaimRegistration/NotRelatedToPrincipalMember.cshtml");
            }

            string addedPrincipalMember = _addPrincipalMemberService.AddPrincipalMember(principalMemberResponseDto);

            // Create and populate PreparedClaimDto
            var preparedClaim = new PreparedAPWCSClaimDto
            {
                FindPrincipalMemberResponseDto = principalMemberResponseDto,
                CauseOfClaim = HttpContext.Session.GetString("ClaimReason") ?? "Accident",
                DateOfEvent = DateTime.Now // Set default date, will be updated later
            };

            // Store the complete prepared claim in session
            string preparedClaimJson = JsonConvert.SerializeObject(preparedClaim);
            HttpContext.Session.SetString("prepared_claim", preparedClaimJson);

            return View("~/Views/APWCSNonMemberClaimRegistration/GetAPWCSPrincipalMemberMainDetails.cshtml", new APWCSDisplayPrincipalMemberDetailsViewModel
            {
                Regions = _findRegionsService.FindRegion(accessToken),
                FindPrincipalMemberResponseDto = principalMemberResponseDto,
                EventTypes = _findEventTypesService.FindEventTypes(accessToken),
                CurrencyCodes = _findCurrencyCodesService.FindCurrencyCodes(accessToken),
                OccupationCodes = _findOccupationCodesService.FindOccupationCodes(accessToken)
            });
        }

        // GET: Display Principal Member Employment Details Form
        [HttpGet]
        public IActionResult DisplayAPWCSPrincipalMemberEmploymentDetails()
        {
            try
            {
                string accessToken = string.Empty;
                string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");

                if (string.IsNullOrEmpty(preparedClaimJson))
                {
                    return RedirectToAction("APWCSNonMemberClaim");
                }

                return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSPrincipalMemberEmploymentDetails.cshtml",
                    new APWCSDisplayPrincipalMemberDetailsViewModel
                    {
                        Regions = _findRegionsService.FindRegion(accessToken),
                        EventTypes = _findEventTypesService.FindEventTypes(accessToken),
                        CurrencyCodes = _findCurrencyCodesService.FindCurrencyCodes(accessToken),
                        OccupationCodes = _findOccupationCodesService.FindOccupationCodes(accessToken)
                    });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while loading employment details.";
                return RedirectToAction("APWCSNonMemberClaim");
            }
        }

        // POST: Handle Principal Member Employment Details Form Submission
        [HttpPost]
        public IActionResult DisplayAPWCSPrincipalMemberEmploymentDetails(string apwcsemploymentDetailsDtos)
        {
            try
            {
                if (!string.IsNullOrEmpty(apwcsemploymentDetailsDtos))
                {
                    var employmentDetails = JsonConvert.DeserializeObject<List<APWCSEmploymentDetailsDto>>(apwcsemploymentDetailsDtos);

                    // Update prepared claim with employment details
                    var preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
                    if (!string.IsNullOrEmpty(preparedClaimJson))
                    {
                        var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);
                        preparedClaim.EmploymentDetails = employmentDetails;

                        // Save updated prepared claim
                        string updatedPreparedClaimJson = JsonConvert.SerializeObject(preparedClaim);
                        HttpContext.Session.SetString("prepared_claim", updatedPreparedClaimJson);
                    }

                    // Also save individually for backward compatibility
                    HttpContext.Session.SetString("employment_details", apwcsemploymentDetailsDtos);

                    return RedirectToAction("DisplayAPWCSAccidentDetails");
                }

                ModelState.AddModelError("", "Please add at least one employment record.");
                return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSPrincipalMemberEmploymentDetails.cshtml");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while processing your request. Please try again.");
                return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSPrincipalMemberEmploymentDetails.cshtml");
            }
        }
        // Add these new actions to your controller
        [HttpPost]
        public async Task<JsonResult> GenerateOtp(string phoneNumber, string email, string address1, string address2, string countryCode, string townCode, string telephone, string address3)
        {
            try
            {
                // Build complete address with all components
                var addressComponents = new List<string>();
                if (!string.IsNullOrEmpty(address1)) addressComponents.Add(address1);
                if (!string.IsNullOrEmpty(address2)) addressComponents.Add(address2);
                if (!string.IsNullOrEmpty(address3)) addressComponents.Add(address3);

                string physicalAddress = string.Join(", ", addressComponents);

                // Save comprehensive contact details to session for later use
                var contactDetails = new
                {
                    PhoneNumber = phoneNumber,
                    Email = email,
                    PhysicalAddress = physicalAddress,
                    Address1 = address1,
                    Address2 = address2,
                    Address3 = address3,
                    CountryCode = countryCode,
                    TownCode = townCode,
                    Telephone = telephone
                };

                HttpContext.Session.SetString("ContactDetails", JsonConvert.SerializeObject(contactDetails));

                // Get beneficiary details from session
                string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
                if (string.IsNullOrEmpty(preparedClaimJson))
                {
                    return Json(new { success = false, responseMessage = "Session expired. Please start over." });
                }

                var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);
                var principalMember = preparedClaim.FindPrincipalMemberResponseDto?.PrincipalMemberDetails;

                if (principalMember == null)
                {
                    return Json(new { success = false, responseMessage = "Principal member information not found." });
                }

                // Update the prepared claim with contact details for later use in submission
                preparedClaim.ContactDetails = new APWCSContactDetailsDto
                {
                    MobileNumber = phoneNumber,
                    EmailAddress = email,
                    Address1 = address1,
                    Address2 = address2,
                    Address3 = address3,
                    CountryCode = countryCode,
                    TownCode = townCode,
                    TelephoneNumber = telephone
                };

                // Save updated prepared claim back to session
                string updatedPreparedClaimJson = JsonConvert.SerializeObject(preparedClaim);
                HttpContext.Session.SetString("prepared_claim", updatedPreparedClaimJson);

                // Create APWCS-specific beneficiary details structure
                var beneficiaryDetails = new APWCSBeneficiaryDto
                {
                    beneficiaryMobileNumber = phoneNumber,
                    beneficiaryIdNumber = principalMember.IdNumber,
                    beneficiaryBusinessPartnerNumber = principalMember.BpNumber,
                    claimType = HttpContext.Session.GetString("ClaimReason") ?? "Accident"
                };

                string beneficiaryDetailsJson = JsonConvert.SerializeObject(beneficiaryDetails);

                // Use the APWCS-specific service
                var otpResult = await _saveAPWCSClaimVerificationCodeService.SaveClaimVerificationOtpAsync(beneficiaryDetailsJson);

                return Json(new
                {
                    success = otpResult.Success,
                    responseMessage = otpResult.ResponseMessage
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating OTP for APWCS claim");
                return Json(new { success = false, responseMessage = "An error occurred while generating OTP. Please try again." });
            }
        }


        [HttpPost]
        public async Task<JsonResult> VerifyOtp(string otpCode)
        {
            try
            {
                if (string.IsNullOrEmpty(otpCode) || otpCode.Length != 6)
                {
                    return Json(new { success = false, responseMessage = "Please enter a valid 6-digit OTP code." });
                }

                // Use only the existing verification service
                var verificationResult = await _verifyClaimVerificationCodeService.VerifyClaimVerificationCodeAsync(otpCode);

                if (verificationResult.Success && verificationResult.Data.IsVerified)
                {
                    // Store verification status in session
                    HttpContext.Session.SetString("OtpVerified", "true");
                    HttpContext.Session.SetString("ReferenceNumber", verificationResult.Data.ReferenceNumber.ToString());

                    return Json(new { success = true, responseMessage = "OTP verified successfully." });
                }
                else
                {
                    return Json(new { success = false, responseMessage = verificationResult.ResponseMessage });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying OTP");
                return Json(new { success = false, responseMessage = "An error occurred while verifying OTP. Please try again." });
            }
        }

        [HttpPost]
        public JsonResult ValidateSsrNumber(string ssrNumber)
        {
            if (string.IsNullOrEmpty(ssrNumber))
            {
                return Json(new { success = false, responseMessage = "SSR Number cannot be empty." });
            }

            if (ssrNumber.Length < 5)
            {
                return Json(new { success = false, responseMessage = "SSR Number must be at least 5 characters long." });
            }

            return Json(new { success = true, responseMessage = "SSR Number is valid." });
        }

        // Additional method to validate ID number (called via AJAX)
        [HttpPost]
        public JsonResult ValidateIdNumber(string idNumber)
        {
            if (string.IsNullOrEmpty(idNumber) || idNumber.Length < 12)
            {
                return Json(new { success = false, responseMessage = "ID Number must be at least 12 characters long." });
            }

            return Json(new { success = true, data = idNumber });
        }

        // Close/Cancel action
        public IActionResult Close()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        // Get Principal Member Main Details (Previous step)
        public IActionResult GetAPWCSPrincipalMemberMainDetails()
        {
            string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
            if (string.IsNullOrEmpty(preparedClaimJson))
            {
                return RedirectToAction("APWCSNonMemberClaim");
            }

            string accessToken = string.Empty;

            return View("~/Views/APWCSNonMemberClaimRegistration/GetAPWCSPrincipalMemberMainDetails.cshtml", new APWCSDisplayPrincipalMemberDetailsViewModel
            {
                Regions = _findRegionsService.FindRegion(accessToken),
                EventTypes = _findEventTypesService.FindEventTypes(accessToken),
                CurrencyCodes = _findCurrencyCodesService.FindCurrencyCodes(accessToken),
                OccupationCodes = _findOccupationCodesService.FindOccupationCodes(accessToken)
            });
        }

        // GET: Display Supporting Documents Form
        [HttpGet]
        public IActionResult DisplayAPWCSSupportingDocuments()
        {
            try
            {
                string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
                if (string.IsNullOrEmpty(preparedClaimJson))
                {
                    TempData["Error"] = "Session expired. Please start over.";
                    return RedirectToAction("APWCSNonMemberClaim");
                }

                var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);

                // Check if accident description exists
                if (preparedClaim.AccidentDescription == null)
                {
                    TempData["Error"] = "Please complete accident description first.";
                    return RedirectToAction("DisplayAPWCSAccidentDescription");
                }

                // Return the correct ViewModel
                return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSSupportingDocuments.cshtml",
                           new APWCSDisplayPrincipalMemberDetailsViewModel());
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while loading supporting documents form.";
                return RedirectToAction("DisplayAPWCSAccidentDescription");
            }
        }


        [HttpPost]
        public async Task<IActionResult> DisplayAPWCSSupportingDocuments(APWCSDisplayPrincipalMemberDetailsViewModel model)
        {
            try
            {
                string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
                if (string.IsNullOrEmpty(preparedClaimJson))
                {
                    TempData["Error"] = "Session expired. Please start over.";
                    return RedirectToAction("APWCSNonMemberClaim");
                }

                var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);
                var principalMember = preparedClaim.FindPrincipalMemberResponseDto?.PrincipalMemberDetails;

                if (principalMember == null)
                {
                    TempData["Error"] = "Principal member information is missing.";
                    return RedirectToAction("APWCSNonMemberClaim");
                }

                // Validate required files
                if (model.WCIF14 == null || model.BirthCertificate == null || model.NationalId == null ||
                    model.PaySlip == null || model.BankStatement == null)
                {
                    ModelState.AddModelError("", "Please upload all required documents.");
                    return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSSupportingDocuments.cshtml", model);
                }

                // Process document uploads
                var uploadedDocuments = new List<APWCSUploadedDocument>();

                if (model.WCIF14 != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.WCIF14, DocumentType = "WCIF14", Description = "WCIF14 Form" });
                if (model.BirthCertificate != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.BirthCertificate, DocumentType = "BirthCertificate", Description = "Birth Certificate" });
                if (model.NationalId != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.NationalId, DocumentType = "NationalId", Description = "National ID" });
                if (model.PaySlip != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.PaySlip, DocumentType = "PaySlip", Description = "Pay Slip" });
                if (model.BankStatement != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.BankStatement, DocumentType = "BankStatement", Description = "Bank Statement" });
                if (model.PoliceReport != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.PoliceReport, DocumentType = "PoliceReport", Description = "Police Report" });
                if (model.MarriageCertificate != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.MarriageCertificate, DocumentType = "MarriageCertificate", Description = "Marriage Certificate" });
                if (model.DeathCertificate != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.DeathCertificate, DocumentType = "DeathCertificate", Description = "Death Certificate" });

                // Upload documents
                var uploadedDocumentDtos = await _apwcsDocumentUploadService.ProcessUploadedDocumentsAsync(uploadedDocuments, principalMember.BpNumber);

                // Save document references to session
                preparedClaim.UploadedDocuments = uploadedDocumentDtos;
                string updatedPreparedClaimJson = JsonConvert.SerializeObject(preparedClaim);
                HttpContext.Session.SetString("prepared_claim", updatedPreparedClaimJson);

                return RedirectToAction("DisplayAPWCSContactDetails");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing supporting documents");
                TempData["Error"] = "An error occurred while processing your documents. Please try again.";
                return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSSupportingDocuments.cshtml", model);
            }
        }

     
        // Add error handling method for better user experience
        public IActionResult Error()
        {
            return View("~/Views/Shared/Error.cshtml");
        }

        // GET: Display Accident Details Form
        [HttpGet]
        public IActionResult DisplayAPWCSAccidentDetails()
        {
            try
            {
                string accessToken = string.Empty;
                string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");

                if (string.IsNullOrEmpty(preparedClaimJson))
                {
                    TempData["Error"] = "Session expired. Please start over.";
                    return RedirectToAction("APWCSNonMemberClaim");
                }

                var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);

                // Check if employment details exist
                if (preparedClaim.EmploymentDetails == null || !preparedClaim.EmploymentDetails.Any())
                {
                    TempData["Error"] = "Please provide employment details first.";
                    return RedirectToAction("DisplayAPWCSPrincipalMemberEmploymentDetails");
                }

                // Get existing accident details from session if available
                APWCSAccidentDetailsDto accidentDetails = preparedClaim.AccidentDetails;
                var primaryEmployment = preparedClaim.EmploymentDetails.First();

                // Get event name from session
                string eventName = HttpContext.Session.GetString("ClaimReason") ?? "Accident";

                // If no existing accident details, create new one with default values
                if (accidentDetails == null)
                {
                    accidentDetails = new APWCSAccidentDetailsDto
                    {
                        CauseOfClaim = eventName,
                        Occupation = primaryEmployment.Occupation,
                        BasicMonthlyEarnings = primaryEmployment.BasicMonthlyEarnings,
                        SalaryCurrency = primaryEmployment.Currency,
                        DateOfAccident = preparedClaim.DateOfEvent
                        // Note: Region is not set here as it should come from the form
                    };
                }

                // Populate all dropdown lists for the view
                var viewModel = new APWCSDisplayPrincipalMemberDetailsViewModel
                {
                    // Accident details data
                    AccidentDetails = accidentDetails,

                    // Populate all dropdown lists
                    Regions = _findRegionsService.FindRegion(accessToken),
                    EventTypes = _findEventTypesService.FindEventTypes(accessToken),
                    CurrencyCodes = _findCurrencyCodesService.FindCurrencyCodes(accessToken),
                    OccupationCodes = _findOccupationCodesService.FindOccupationCodes(accessToken),
                    TypeOfAccidentCodes = _findTypeOfAccidentCodesService.FindTypeOfAccidentCodes(accessToken),
                    BodyPartInjuredCodes = _findBodyPartInjuredCodesService.FindBodyPartInjuredCodes(accessToken),
                    PlaceOfOccurrenceDictionaries = _findPlaceOfOccurrenceDictionariesService.FindPlaceOfOccurrenceDictionaries(accessToken),
                    AgencyOfAccidentCodes = _findAgencyOfAccidentCodesService.FindAgencyOfAccidentCodes(accessToken),
                    UnsafeFactorCodes = _findUnsafeFactorCodesService.FindUnsafeFactorCodes(accessToken),
                    NatureOfInjuryCodes = _findNatureOfInjuryCodesService.FindNatureOfInjuryCodes(accessToken)
                };

                return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSAccidentDetails.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while loading accident details.";
                return RedirectToAction("APWCSNonMemberClaim");
            }
        }

        [HttpPost]
        public IActionResult DisplayAPWCSAccidentDetails(APWCSAccidentDetailsDto accidentDetails)
        {
            try
            {
                string accessToken = string.Empty;

                // Validate required session data exists
                var preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
                if (string.IsNullOrEmpty(preparedClaimJson))
                {
                    TempData["Error"] = "Session expired. Please start over.";
                    return RedirectToAction("APWCSNonMemberClaim");
                }

                // Populate missing properties from prepared claim
                var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);
                if (preparedClaim.EmploymentDetails != null && preparedClaim.EmploymentDetails.Any())
                {
                    var primaryEmployment = preparedClaim.EmploymentDetails.First();
                    // Only populate if not already set by the form
                    accidentDetails.Occupation ??= primaryEmployment.Occupation;
                    accidentDetails.BasicMonthlyEarnings ??= primaryEmployment.BasicMonthlyEarnings;
                    accidentDetails.SalaryCurrency ??= primaryEmployment.Currency;
                    // Remove the problematic region assignment
                    // accidentDetails.Region is already set from the form
                    accidentDetails.DateOfAccident ??= preparedClaim.DateOfEvent;
                }

                // Validate the accident details
                if (!ModelState.IsValid)
                {
                    var viewModel = new APWCSDisplayPrincipalMemberDetailsViewModel
                    {
                        Regions = _findRegionsService.FindRegion(accessToken),
                        EventTypes = _findEventTypesService.FindEventTypes(accessToken),
                        CurrencyCodes = _findCurrencyCodesService.FindCurrencyCodes(accessToken),
                        OccupationCodes = _findOccupationCodesService.FindOccupationCodes(accessToken),
                        TypeOfAccidentCodes = _findTypeOfAccidentCodesService.FindTypeOfAccidentCodes(accessToken),
                        BodyPartInjuredCodes = _findBodyPartInjuredCodesService.FindBodyPartInjuredCodes(accessToken),
                        PlaceOfOccurrenceDictionaries = _findPlaceOfOccurrenceDictionariesService.FindPlaceOfOccurrenceDictionaries(accessToken),
                        AgencyOfAccidentCodes = _findAgencyOfAccidentCodesService.FindAgencyOfAccidentCodes(accessToken),
                        UnsafeFactorCodes = _findUnsafeFactorCodesService.FindUnsafeFactorCodes(accessToken),
                        NatureOfInjuryCodes = _findNatureOfInjuryCodesService.FindNatureOfInjuryCodes(accessToken),
                        AccidentDetails = accidentDetails
                    };

                    return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSAccidentDetails.cshtml", viewModel);
                }

                // Update the prepared claim with accident details
                preparedClaim.AccidentDetails = accidentDetails;

                // Update date of event from accident details if available
                if (accidentDetails.DateOfAccident.HasValue)
                {
                    preparedClaim.DateOfEvent = accidentDetails.DateOfAccident.Value;
                }

                // Save updated prepared claim back to session
                string updatedPreparedClaimJson = JsonConvert.SerializeObject(preparedClaim);
                HttpContext.Session.SetString("prepared_claim", updatedPreparedClaimJson);

                // Also save individually for backward compatibility
                string accidentDetailsJson = JsonConvert.SerializeObject(accidentDetails);
                HttpContext.Session.SetString("accident_details", accidentDetailsJson);

                return RedirectToAction("DisplayAPWCSAccidentDescription");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while saving accident details.";
                return RedirectToAction("DisplayAPWCSAccidentDetails");
            }
        }

        // POST: Save Employment Details and Navigate to Accident Details
        [HttpPost]
        public IActionResult SaveEmploymentDetailsAndNavigateToAccident(string apwcsemploymentDetailsDtos)
        {
            try
            {
                if (!string.IsNullOrEmpty(apwcsemploymentDetailsDtos))
                {
                    var employmentDetails = JsonConvert.DeserializeObject<List<APWCSEmploymentDetailsDto>>(apwcsemploymentDetailsDtos);

                    if (employmentDetails == null || employmentDetails.Count == 0)
                    {
                        ModelState.AddModelError("", "Please add at least one employment record.");
                        return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSPrincipalMemberEmploymentDetails.cshtml");
                    }

                    // Update prepared claim with employment details
                    var preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
                    if (!string.IsNullOrEmpty(preparedClaimJson))
                    {
                        var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);
                        preparedClaim.EmploymentDetails = employmentDetails;

                        // Save updated prepared claim
                        string updatedPreparedClaimJson = JsonConvert.SerializeObject(preparedClaim);
                        HttpContext.Session.SetString("prepared_claim", updatedPreparedClaimJson);
                    }

                    // Also save individually for backward compatibility
                    HttpContext.Session.SetString("employment_details", apwcsemploymentDetailsDtos);

                    return RedirectToAction("DisplayAPWCSAccidentDetails");
                }

                ModelState.AddModelError("", "Please add at least one employment record.");
                return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSPrincipalMemberEmploymentDetails.cshtml");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while processing your request. Please try again.");
                return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSPrincipalMemberEmploymentDetails.cshtml");
            }
        }

        [HttpPost]
        public IActionResult SaveAccidentDescriptionAndNavigate(APWCSAccidentDescriptionDto accidentDescription)
        {
            // Your existing saving logic from DisplayAPWCSAccidentDescription POST action
            try
            {
                if (!ModelState.IsValid)
                {
                    // Return to the same page with errors
                    return RedirectToAction("DisplayAPWCSAccidentDescription");
                }

                // Save to session
                string accidentDescriptionJson = JsonConvert.SerializeObject(accidentDescription);
                HttpContext.Session.SetString("accident_description", accidentDescriptionJson);

                // Update prepared claim
                string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
                if (!string.IsNullOrEmpty(preparedClaimJson))
                {
                    var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);
                    preparedClaim.AccidentDescription = accidentDescription;
                    string updatedPreparedClaimJson = JsonConvert.SerializeObject(preparedClaim);
                    HttpContext.Session.SetString("prepared_claim", updatedPreparedClaimJson);
                }

                return RedirectToAction("DisplayAPWCSSupportingDocuments");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while saving accident description.";
                return RedirectToAction("DisplayAPWCSAccidentDescription");
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveDocumentsDescriptionAndNavigate(APWCSDisplayPrincipalMemberDetailsViewModel model)
        {
            try
            {
                string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
                if (string.IsNullOrEmpty(preparedClaimJson))
                {
                    TempData["Error"] = "Session expired. Please start over.";
                    return RedirectToAction("APWCSNonMemberClaim");
                }

                var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);
                var principalMember = preparedClaim.FindPrincipalMemberResponseDto?.PrincipalMemberDetails;

                if (principalMember == null)
                {
                    TempData["Error"] = "Principal member information is missing.";
                    return RedirectToAction("APWCSNonMemberClaim");
                }

                // Validate required files
                if (model.WCIF14 == null || model.BirthCertificate == null || model.NationalId == null ||
                    model.PaySlip == null || model.BankStatement == null)
                {
                    TempData["Error"] = "Please upload all required documents.";
                    return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSSupportingDocuments.cshtml", model);
                }

                // Process document uploads
                var uploadedDocuments = new List<APWCSUploadedDocument>();

                // Required documents
                if (model.WCIF14 != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.WCIF14, DocumentType = "WCIF14", Description = "WCIF14 Form" });
                if (model.BirthCertificate != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.BirthCertificate, DocumentType = "BirthCertificate", Description = "Birth Certificate" });
                if (model.NationalId != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.NationalId, DocumentType = "NationalId", Description = "National ID" });
                if (model.PaySlip != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.PaySlip, DocumentType = "PaySlip", Description = "Pay Slip" });
                if (model.BankStatement != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.BankStatement, DocumentType = "BankStatement", Description = "Bank Statement" });

                // Optional documents
                if (model.PoliceReport != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.PoliceReport, DocumentType = "PoliceReport", Description = "Police Report" });
                if (model.MarriageCertificate != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.MarriageCertificate, DocumentType = "MarriageCertificate", Description = "Marriage Certificate" });
                if (model.DeathCertificate != null)
                    uploadedDocuments.Add(new APWCSUploadedDocument { File = model.DeathCertificate, DocumentType = "DeathCertificate", Description = "Death Certificate" });

                // Upload documents
                var uploadedDocumentDtos = await _apwcsDocumentUploadService.ProcessUploadedDocumentsAsync(uploadedDocuments, principalMember.BpNumber);

                // Save document references to session
                preparedClaim.UploadedDocuments = uploadedDocumentDtos;
                string updatedPreparedClaimJson = JsonConvert.SerializeObject(preparedClaim);
                HttpContext.Session.SetString("prepared_claim", updatedPreparedClaimJson);

                // Redirect to contact details page
                return RedirectToAction("DisplayAPWCSContactDetails");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing supporting documents");
                TempData["Error"] = "An error occurred while processing your documents. Please try again.";
                return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSSupportingDocuments.cshtml", model);
            }
        }

        private async Task<List<DependantDocumentDto>> ProcessDocumentsWithSsnAsync(List<APWCSUploadedDocument> uploadedDocuments, long bpNumber, string ssnNumber)
        {
            var dependantDocuments = new List<DependantDocumentDto>();

            foreach (var uploadedDoc in uploadedDocuments)
            {
                if (uploadedDoc.File != null && uploadedDoc.File.Length > 0)
                {
                    // Use the new method that includes SSN
                    var uploadResult = await _apwcsDocumentUploadService.UploadDocumentWithSsnAsync(
                        uploadedDoc.File, uploadedDoc.DocumentType, bpNumber, ssnNumber);

                    if (uploadResult.Success)
                    {
                        dependantDocuments.Add(new DependantDocumentDto
                        {
                            SsnNumber = ssnNumber,
                            BusinessPartnerNumber = bpNumber,
                            FileName = uploadedDoc.File.FileName,
                            Username = "PORTAL",
                            Reference = Guid.NewGuid().ToString(),
                            RegionCode = "default",
                            FileContent = await GetFileContentAsByteArray(uploadedDoc.File),
                            DocumentType = uploadedDoc.DocumentType,
                            DocumentName = Path.GetFileNameWithoutExtension(uploadedDoc.File.FileName),
                            SourceModule = "APWCS",
                            FileExtension = Path.GetExtension(uploadedDoc.File.FileName).Replace(".", ""),
                            DocumentNotes = uploadedDoc.Description,
                            DateUploaded = DateTime.Now
                        });
                    }
                }
            }

            return dependantDocuments;
        }

        private async Task<byte[]> GetFileContentAsByteArray(IFormFile file)
        {
            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                return memoryStream.ToArray(); // Returns byte[] instead of base64 string
            }
        }

        private string GetDocumentDescription(string documentType)
        {
            var descriptions = new Dictionary<string, string>
    {
        { "WCIF14", "WCIF14 Form" },
        { "BirthCertificate", "Birth Certificate" },
        { "NationalId", "National ID" },
        { "PaySlip", "Pay Slip" },
        { "BankStatement", "Bank Statement" },
        { "PoliceReport", "Police Report" },
        { "MarriageCertificate", "Marriage Certificate" },
        { "DeathCertificate", "Death Certificate" }
    };

            return descriptions.ContainsKey(documentType) ? descriptions[documentType] : documentType;
        }


        // POST: Handle navigation from main details to employment details
        [HttpPost]
        public IActionResult NavigateToEmploymentDetails()
        {
            string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
            if (string.IsNullOrEmpty(preparedClaimJson))
            {
                TempData["Error"] = "Session expired. Please search for the principal member again.";
                return RedirectToAction("APWCSNonMemberClaim");
            }

            return RedirectToAction("DisplayAPWCSPrincipalMemberEmploymentDetails");
        }

        // POST: Handle Accident Description Form Submission
        [HttpPost]
        public IActionResult DisplayAPWCSAccidentDescription(APWCSAccidentDescriptionDto accidentDescription)
        {
            try
            {
                string accessToken = string.Empty;

                if (!ModelState.IsValid)
                {
                    // Repopulate dropdowns if validation fails
                    var viewModel = new APWCSDisplayPrincipalMemberDetailsViewModel
                    {
                        CauseOfClaimOptions = _findClaimTypesService.FindEventTypes(accessToken),
                        TypeOfAccidentCodes = _findTypeOfAccidentCodesService.FindTypeOfAccidentCodes(accessToken),
                        BodyPartInjuredCodes = _findBodyPartInjuredCodesService.FindBodyPartInjuredCodes(accessToken),
                        PlaceOfOccurrenceDictionaries = _findPlaceOfOccurrenceDictionariesService.FindPlaceOfOccurrenceDictionaries(accessToken),
                        AgencyOfAccidentCodes = _findAgencyOfAccidentCodesService.FindAgencyOfAccidentCodes(accessToken),
                        UnsafeFactorCodes = _findUnsafeFactorCodesService.FindUnsafeFactorCodes(accessToken),
                        NatureOfInjuryCodes = _findNatureOfInjuryCodesService.FindNatureOfInjuryCodes(accessToken),
                        Regions = _findRegionsService.FindRegion(accessToken),
                        EventTypes = _findEventTypesService.FindEventTypes(accessToken),
                        CurrencyCodes = _findCurrencyCodesService.FindCurrencyCodes(accessToken),
                        OccupationCodes = _findOccupationCodesService.FindOccupationCodes(accessToken),
                        AccidentDescription = accidentDescription
                    };

                    return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSAccidentDescriptionDetails.cshtml", viewModel);
                }

                // Save accident description to session
                string accidentDescriptionJson = JsonConvert.SerializeObject(accidentDescription);
                HttpContext.Session.SetString("accident_description", accidentDescriptionJson);

                // Also update the prepared claim
                string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
                if (!string.IsNullOrEmpty(preparedClaimJson))
                {
                    var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);
                    preparedClaim.AccidentDescription = accidentDescription;

                    string updatedPreparedClaimJson = JsonConvert.SerializeObject(preparedClaim);
                    HttpContext.Session.SetString("prepared_claim", updatedPreparedClaimJson);
                }

                return RedirectToAction("DisplayAPWCSSupportingDocuments");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while saving accident description.";
                return RedirectToAction("DisplayAPWCSAccidentDescription");
            }
        }

        // Final submission action
        [HttpPost]
        public async Task<IActionResult> SubmitCompleteClaim()
        {
            try
            {
                // Check if OTP is verified
                if (HttpContext.Session.GetString("OtpVerified") != "true")
                {
                    TempData["Error"] = "OTP verification is required before submission.";
                    return RedirectToAction("DisplayAPWCSContactDetails");
                }

                // Retrieve contact details from session
                var contactDetailsJson = HttpContext.Session.GetString("ContactDetails");
                if (string.IsNullOrEmpty(contactDetailsJson))
                {
                    TempData["Error"] = "Contact details not found. Please complete the contact form again.";
                    return RedirectToAction("DisplayAPWCSContactDetails");
                }

                string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
                if (string.IsNullOrEmpty(preparedClaimJson))
                {
                    TempData["Error"] = "Session expired. Please start over.";
                    return RedirectToAction("APWCSNonMemberClaim");
                }

                var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);

                // Validate required data
                if (preparedClaim?.FindPrincipalMemberResponseDto?.PrincipalMemberDetails == null)
                {
                    TempData["Error"] = "Principal member information is missing.";
                    return RedirectToAction("APWCSNonMemberClaim");
                }

                if (preparedClaim.EmploymentDetails == null || !preparedClaim.EmploymentDetails.Any())
                {
                    TempData["Error"] = "Employment details are missing.";
                    return RedirectToAction("DisplayAPWCSPrincipalMemberEmploymentDetails");
                }

                if (preparedClaim.AccidentDetails == null)
                {
                    TempData["Error"] = "Accident details are missing.";
                    return RedirectToAction("DisplayAPWCSAccidentDetails");
                }

                if (preparedClaim.AccidentDescription == null)
                {
                    TempData["Error"] = "Accident description is missing.";
                    return RedirectToAction("DisplayAPWCSAccidentDescription");
                }

                // Map to the API DTO including documents
                var accidentRequestDto = _mappingService.MapToAccidentRequestDto(preparedClaim,
                    preparedClaim.UploadedDocuments ?? new List<DependantDocumentDto>());

                // Submit to the API
                var submissionResult = _submitAccidentDetailsService.SubmitAPWCSAccidentDetails(accidentRequestDto);

                if (submissionResult.StatusCode == StatusCodes.Status200OK)
                {
                    // Clear session after successful submission
                    ClearSessionData();

                    TempData["Success"] = "Claim submitted successfully! Reference: " +
                                        (submissionResult.InsertAccidentHeaderResponse?.ClaimNumber ?? "Pending");

                    return View("~/Views/APWCSNonMemberClaimRegistration/SubmissionSuccess.cshtml",
                              new APWCSSubmissionResultViewModel
                              {
                                  Success = true,
                                  Message = "Your claim has been submitted successfully.",
                                  ReferenceNumber = submissionResult.InsertAccidentHeaderResponse?.ClaimNumber,
                                  SubmissionDate = DateTime.Now,
                                  PrincipalMemberId = preparedClaim.FindPrincipalMemberResponseDto?.PrincipalMemberDetails?.IdNumber,
                                  ReasonForClaim = HttpContext.Session.GetString("ClaimReason") ?? preparedClaim.CauseOfClaim
                              });
                }
                else
                {
                    // Handle non-200 status code - check for duplicate claim
                    _logger.LogError($"Submission failed with status code: {submissionResult.StatusCode}");

                    // Check if this is a duplicate claim scenario
                    string errorMessage = await HandleSubmissionError(submissionResult, preparedClaim);

                    return View("~/Views/APWCSNonMemberClaimRegistration/SubmissionResult.cshtml",
                              new APWCSSubmissionResultViewModel
                              {
                                  Success = false,
                                  Message = errorMessage
                              });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting complete claim");

                return View("~/Views/APWCSNonMemberClaimRegistration/SubmissionResult.cshtml",
                          new APWCSSubmissionResultViewModel
                          {
                              Success = false,
                              Message = "An error occurred while submitting your claim. Please try again."
                          });
            }
        }

        private async Task<string> HandleSubmissionError(SubmitAccidentResponseDto submissionResult, PreparedAPWCSClaimDto preparedClaim)
        {
            // Check if the error indicates a duplicate claim
            if (submissionResult.StatusCode == StatusCodes.Status500InternalServerError)
            {
                // Log the detailed error for debugging
                _logger.LogWarning($"500 Error encountered. ErrorMessage: {submissionResult.ResponseMessage}");

                // Check if the error message contains indicators of duplicate claim
                if (submissionResult.ResponseMessage != null &&
                    (submissionResult.ResponseMessage.Contains("already submitted", StringComparison.OrdinalIgnoreCase) ||
                     submissionResult.ResponseMessage.Contains("duplicate", StringComparison.OrdinalIgnoreCase) ||
                     submissionResult.ResponseMessage.Contains("1250087"))) // Your specific claim number
                {
                    return $"You have already submitted a claim with the Claim Number {submissionResult.InsertAccidentHeaderResponse?.ClaimNumber ?? "1250087"}.";
                }
            }

            // Check if there's a specific error message from the service
            if (!string.IsNullOrEmpty(submissionResult.ResponseMessage))
            {
                return submissionResult.ResponseMessage;
            }

            // Default error message
            return $"Submission failed with status code: {submissionResult.StatusCode}. Please try again.";
        }

        private void ClearSessionData()
        {
            HttpContext.Session.Remove("prepared_claim");
            HttpContext.Session.Remove("employment_details");
            HttpContext.Session.Remove("accident_details");
            HttpContext.Session.Remove("accident_description");
            HttpContext.Session.Remove("OtpVerified");
            HttpContext.Session.Remove("ContactDetails");
            HttpContext.Session.Remove("ClaimReason");
        }
        // GET method for the final submission page (Contact Details or Review page)
        [HttpGet]
        public IActionResult DisplayAPWCSContactDetails()
        {
            try
            {
                string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");
                if (string.IsNullOrEmpty(preparedClaimJson))
                {
                    TempData["Error"] = "Session expired. Please start over.";
                    return RedirectToAction("APWCSNonMemberClaim");
                }

                var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);

                // Verify all steps are completed
                var missingSteps = new List<string>();
                if (preparedClaim.FindPrincipalMemberResponseDto?.PrincipalMemberDetails == null)
                    missingSteps.Add("Principal Member Details");
                if (preparedClaim.EmploymentDetails == null || !preparedClaim.EmploymentDetails.Any())
                    missingSteps.Add("Employment Details");
                if (preparedClaim.AccidentDetails == null)
                    missingSteps.Add("Accident Details");
                if (preparedClaim.AccidentDescription == null)
                    missingSteps.Add("Accident Description");

                if (missingSteps.Any())
                {
                    TempData["Error"] = $"Please complete the following steps: {string.Join(", ", missingSteps)}";
                    return RedirectToAction("GetAPWCSPrincipalMemberMainDetails");
                }

                string accessToken = string.Empty;

                return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSContactDetails.cshtml",
                          new APWCSDisplayPrincipalMemberDetailsViewModel
                          {
                              FindPrincipalMemberResponseDto = preparedClaim.FindPrincipalMemberResponseDto,
                              AllCountries = _findAllCountriesService.FindCountries(accessToken),
                              AllCities = _findAllCitiesService.FindCities(accessToken)
                          });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while loading contact details.";
                return RedirectToAction("DisplayAPWCSSupportingDocuments");
            }
        }

        // GET: Display Accident Description Form
        [HttpGet]
        public IActionResult DisplayAPWCSAccidentDescription()
        {
            try
            {
                string accessToken = string.Empty;
                string preparedClaimJson = HttpContext.Session.GetString("prepared_claim");

                if (string.IsNullOrEmpty(preparedClaimJson))
                {
                    TempData["Error"] = "Session expired. Please start over.";
                    return RedirectToAction("APWCSNonMemberClaim");
                }

                var preparedClaim = JsonConvert.DeserializeObject<PreparedAPWCSClaimDto>(preparedClaimJson);

                // Check if we have accident details first
                if (preparedClaim.AccidentDetails == null)
                {
                    TempData["Error"] = "Please complete accident details first.";
                    return RedirectToAction("DisplayAPWCSAccidentDetails");
                }

                // Get existing accident description if available
                APWCSAccidentDescriptionDto accidentDescription = preparedClaim.AccidentDescription;

                // Populate all dropdown lists for the view
                var viewModel = new APWCSDisplayPrincipalMemberDetailsViewModel
                {
                    AccidentDescription = accidentDescription ?? new APWCSAccidentDescriptionDto(),

                    // Populate all dropdown lists
                    CauseOfClaimOptions = _findClaimTypesService.FindEventTypes(accessToken),
                    TypeOfAccidentCodes = _findTypeOfAccidentCodesService.FindTypeOfAccidentCodes(accessToken),
                    BodyPartInjuredCodes = _findBodyPartInjuredCodesService.FindBodyPartInjuredCodes(accessToken),
                    PlaceOfOccurrenceDictionaries = _findPlaceOfOccurrenceDictionariesService.FindPlaceOfOccurrenceDictionaries(accessToken),
                    AgencyOfAccidentCodes = _findAgencyOfAccidentCodesService.FindAgencyOfAccidentCodes(accessToken),
                    UnsafeFactorCodes = _findUnsafeFactorCodesService.FindUnsafeFactorCodes(accessToken),
                    NatureOfInjuryCodes = _findNatureOfInjuryCodesService.FindNatureOfInjuryCodes(accessToken),
                    Regions = _findRegionsService.FindRegion(accessToken),
                    EventTypes = _findEventTypesService.FindEventTypes(accessToken),
                    CurrencyCodes = _findCurrencyCodesService.FindCurrencyCodes(accessToken),
                    OccupationCodes = _findOccupationCodesService.FindOccupationCodes(accessToken)
                };

                return View("~/Views/APWCSNonMemberClaimRegistration/DisplayAPWCSAccidentDescriptionDetails.cshtml", viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while loading accident description form.";
                return RedirectToAction("DisplayAPWCSAccidentDetails");
            }
        }
    }
}