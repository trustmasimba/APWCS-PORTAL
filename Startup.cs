using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using DinkToPdf;
using DinkToPdf.Contracts;
using Fleet.EventLog.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Portal.Accidents.Services.FindAccidentStatusCodes;
using Portal.Accidents.Services.FindActivityOfWorkman;
using Portal.Accidents.Services.FindAgencyOfAccidentCodes;
using Portal.Accidents.Services.FindAllAccidents;
using Portal.Accidents.Services.FindAllEmployerAccidents;
using Portal.Accidents.Services.FindBodyPartInjuredCodes;
using Portal.Accidents.Services.FindClaimTypes;
using Portal.Accidents.Services.FindClassOfCaseCodes;
using Portal.Accidents.Services.FindCurrencyCodes;
using Portal.Accidents.Services.FindInsuranceStatusCodes;
using Portal.Accidents.Services.FindNatureOfInjuryCodes;
using Portal.Accidents.Services.FindOccupationCodes;
using Portal.Accidents.Services.FindPlaceOfOccurrenceDictionaries;
using Portal.Accidents.Services.FindRegionCodes;
using Portal.Accidents.Services.FindThirdPartStatusCodes;
using Portal.Accidents.Services.FindTypeOfAccidentCodes;
using Portal.Accidents.Services.FindUnsafeFactorCodes;
using Portal.Accidents.Services.GetLateSubmissionAmount;
using Portal.Accidents.Services.PrepareAccidentRequestViewModel;
using Portal.Accidents.Services.PrepareAccompanyingDocuments;
using Portal.Accidents.Services.SubmitAccidentDetails;
using Portal.Claims.Services.ClaimSubmissionValidation;
using Portal.Claims.Services.Find;
using Portal.Claims.Services.PrepareNonMemberClaim;
using Portal.Claims.Services.ResolveBeneficiaryData;
using Portal.Claims.Services.SaveClaimantDeclaredEmployments;
using Portal.Claims.Services.SaveClaimVerificationCode;
using Portal.Claims.Services.SaveNonMemberClaim;
using Portal.Claims.Services.VerifyClaimVerificationCode;
using Portal.ComplianceCertificate.Services;
using Portal.Contributions.Services.Find;
using Portal.Contributions.Services.Save;
using Portal.Convertors;
using Portal.E_Commerce.Dtos;
using Portal.E_Commerce.Services;
using Portal.Services.SendEmails;
using Portal.EmployeeSignIn.Services;
using Portal.EmployeeSignIn.Services.Find;
using Portal.EmployerAccident.Services.ValidateEmployerPrincipalMember;
using Portal.EmployerDetails.Services.Find;
using Portal.EmployerDetails.Services.Update;
using Portal.EmployerInspection.Services.Find;
using Portal.EventLog.Services;
using Portal.HttpClients;
using Portal.HttpClients.Settings;
using Portal.ManageEmployments.Services.Find;
using Portal.ManageEmployments.Services.Save;
using Portal.Notifications.Services.Find;
using Portal.Notifications.Services.Save;
using Portal.Notifications.Services.Update;
using Portal.QRCodes.Services.Find;
using Portal.RegisterEmployer.Handlers;
using Portal.RegisterEmployer.Services.Find;
using Portal.RegisterEmployer.Services.Save;
using Portal.RegisterEmployer.Services.ValidateMinimumWage;
using Portal.SelectLists.Services.Find;
using Portal.Services.SendSms;
using Portal.Services.BankBranches.BankBranchHandlerService;
using Portal.Services.BankBranches.FindBankBranchesService;
using Portal.Services.BankBranches.GetBankBranchesDropDownListService;
using Portal.Services.BankDetails.FindBankDetailsService;
using Portal.Services.Banks.FindBanksService;
using Portal.Services.Banks.GetBanksDropDownListService;
using Portal.Services.Benefits.FindBenefitsService;
using Portal.Services.CitiesDropDownElements;
using Portal.Services.Citizenship.FindAllCitizenship;
using Portal.Services.Citizenship.GetCitizenshipDropDownElements;
using Portal.Services.City.FindAllCities;
using Portal.Services.ClaimAddBenefitRequest;
using Portal.Services.ClaimingReasons.FindAllClaimingReasons;
using Portal.Services.ClaimingReasons.GetDropDownSelectList;
using Portal.Services.Claims.CheckDuplicateClaimService;
using Portal.Services.Claims.FindClaimDuplicateByContributorId;
using Portal.Services.Claims.PrepareNonMemberClaimObject;
using Portal.Services.Claims.PrepareNonMemberClaimObjectService;
using Portal.Services.Claims.SaveClaimService;
using Portal.Services.Claims.SaveMemberClaimService;
using Portal.Services.CountriesDropDownElements;
using Portal.Services.Country.FindAllCountries;
using Portal.Services.Currency.FindAllCurrencies;
using Portal.Services.Currency.GetCurrencyDropDownElements;
using Portal.Services.Documents;
using Portal.Services.Documents.Dtos;
using Portal.Services.Documents.FindClaimDocumentNamesService;
using Portal.Services.Documents.GetClaimDocumentsByReason;
using Portal.Services.Documents.PrepareClaimDocumentsService;
using Portal.Services.Documents.PrepareClaimSupportingDocuments;
using Portal.Services.Documents.PrepareMemberClaimDocuments;
using Portal.Services.Documents.PrepareViewDocumentsService;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.Employments.FindAllEmployments;
using Portal.Services.EventTypes.FindEventTypesService;
using Portal.Services.EventTypes.GetEventTypeDescriptionService;
using Portal.Services.FindPersonByIdNumber;
using Portal.Services.Gender.FindAllGenders;
using Portal.Services.Gender.GetGenderDropDownElements;
using Portal.Services.GenerateOtpNumbersService;
using Portal.Services.GetBaseCurrency;
using Portal.Services.GetEmployerClearanceCertificateClosingBalance;
using Portal.Services.GetEmployerClosingBalance;
using Portal.Services.GetMaximumInsurableEarnings;
using Portal.Services.MaritalStatus.FindAllMaritalStatuses;
using Portal.Services.MaritalStatus.GetMaritalStatusesDropDownElements;
using Portal.Services.Nationality.FindAllNationalities;
using Portal.Services.Nationality.GetNationalityDropDownElements;
using Portal.Services.NaturesOfEmployment.FindNatureOfEmploymentService;
using Portal.Services.PayeeRelationshipTypes.FindAllPayeeRelationshipTypes;
using Portal.Services.PayeeRelationshipTypes.GetPayeeRelationshipTypeDropDownElements;
using Portal.Services.PreparedClaim.AddBankDetailsService;
using Portal.Services.PreparedClaim.AddBeneficiaryService;
using Portal.Services.PreparedClaim.AddPrincipalMemberService;
using Portal.Services.PreparedMemberClaimObject;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;
using Portal.Services.PrincipalMember.ValidatePrincipalMemberService;
using Portal.Services.Regions.FindRegionsService;
using Portal.Services.Relationships.GetRelationshipDescriptionService;
using Portal.Services.RelationshipTypes.FindAllRelationshipTypes;
using Portal.Services.RelationshipTypes.GetRelationshipDescriptionService;
using Portal.Services.RelationshipTypes.GetRelationshipTypeDropDownElements;
using Portal.Services.Titles.FindAllTitles;
using Portal.Services.Titles.GetTitlesDropDownList;
using Portal.Staff.EmployeeListing.Services.Find;
using Portal.Staff.EmployerContributions.Services.Find;
using Portal.Staff.EmployerInspections.Services.Find;
using Portal.Staff.EmployerInspections.Services.Save;
using Portal.Staff.EmployerStatement.Services.Find;
using Portal.Staff.FactoryInspection.Services;
using Portal.Staff.WifiRequest.Services.Find;
using Portal.Staff.WifiRequest.Services.Save;
using static Portal.Controllers.AccountController;

// ADD THESE NEW USING STATEMENTS FOR OTP VERIFICATION
using Portal.Services;
using Portal.EmployerSignIn.Services;
using Portal.Accidents.Services.Mapping; // For the new IOtpService

namespace Portal
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("NPDbContextConnection"));
            });

            //services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<AuthDbContext>().AddDefaultTokenProviders();
            CustomAssemblyLoadContext customAssemblyLoadContext = new();
            customAssemblyLoadContext.LoadUnmanagedLibrary(Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox.dll"));
            //context.LoadUnmanagedLibrary(Path.GetFullPath(@"C:\AlternatePath\libwkhtmltox.dll"));
            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
            services.AddMvc();
            services.AddCors(corsOptions => corsOptions.AddPolicy("MyPolicy", builder =>
            {
                builder.WithOrigins("*")
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            }));
            services.AddResponseCaching();
            services.AddSingleton<HttpClient>();
            services.AddControllersWithViews();
            services.AddHttpContextAccessor();
            services.AddRazorPages().AddRazorRuntimeCompilation();
            services.AddHsts(options =>
            {
                options.Preload = true;
                options.IncludeSubDomains = true;
                options.MaxAge = TimeSpan.FromDays(365);
            });

            // UPDATED IDENTITY OPTIONS WITH OTP VERIFICATION SUPPORT
            services.Configure<IdentityOptions>(options =>
            {
                // Lockout settings  
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                //Sign in settings  
                options.SignIn.RequireConfirmedEmail = true;
                options.SignIn.RequireConfirmedPhoneNumber = false;

                //User settings  
                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters =
                    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 -._@+/ '";

                //Password Settings - Enhanced for better security
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredUniqueChars = 1; // Add this for better password quality
            });

            services.Configure<SmsApiSettings>(Configuration.GetSection("SmsApiSettings"));

            services.AddHttpClient<SmsApiHttpClient>()
                .ConfigurePrimaryHttpMessageHandler(s => new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (
                        sender,
                        cert,
                        chain,
                        sslPolicyErrors) => true
                });

            services.Configure<UrlSettings>(Configuration.GetSection("UrlSettings"));
            services.Configure<ApplicationSettings>(Configuration.GetSection("ApplicationSettings"));
            services.Configure<ECommerceApiSettings>(Configuration.GetSection("ECommerceApiSettings"));
            services.Configure<AuthorizationServerSettings>(Configuration.GetSection("AuthorizationServerSettings"));

            services.AddAutoMapper(typeof(Startup));

            // ═══════════════════════════════════════════════════════════════════════════════
            // ░░░  ADD NEW OTP VERIFICATION SERVICE - ADD THIS LINE  ░░░
            // ═══════════════════════════════════════════════════════════════════════════════
            services.AddScoped<IOtpEmployerService, OtpEmployerService>();
            // ═══════════════════════════════════════════════════════════════════════════════

            // Your existing services continue here...
            services.AddScoped<IFindEmployerServices, FindEmployerServices>();
            services.AddScoped<IGetMaximumInsurableEarningsService, GetMaximumInsurableEarningsService>();
            services.AddScoped<IFindSelectListService, FindSelectListService>();
            services.AddScoped<ILogService, LogService>();
            services.AddScoped<IFindClaimDuplicateByContributorIdService, FindClaimDuplicateByContributorIdService>();
            services.AddScoped<IGetBaseCurrencyService, GetBaseCurrencyService>();
            services.AddScoped<IFindLogService, FindLogService>();
            services.AddScoped<ISaveNonMemberClaimService, SaveNonMemberClaimService>();
            services.AddScoped<IUpdateEmployerService, UpdateEmployerService>();
            services.AddScoped<ISaveDirectorService, SaveDirectorService>();
            services.AddScoped<ISaveDirectorOrContactPersonHandler, SaveDirectorOrContactPersonHandler>();
            services.AddScoped<ISaveContactPersonService, SaveContactPersonService>();
            services.AddScoped<ISaveRegistrationDocumentsService, SaveRegistrationDocumentsService>();
            services.AddScoped<ISaveRegistrationDocumentsHandler, SaveRegistrationDocumentsHandler>();
            services.AddScoped<IRegisterEmployerService, RegisterEmployerService>();
            services.AddScoped<IFindDuplicateLegalTradeNameService, FindDuplicateLegalTradeNameService>();
            services.AddScoped<IGetInspectionSheetService, GetInspectionSheetService>();
            services.AddScoped<IPeriodToDateConvertor, PeriodToDateConvertor>();
            services.AddSingleton<ITempDataProvider, CookieTempDataProvider>();
            services.AddSingleton<IFindAllEmploymentsService, FindAllEmploymentsService>();
            services.AddSingleton<IFindAllCountriesService, FindAllCountriesService>();
            services.AddSingleton<IFindAllCitiesService, FindAllCitiesService>();
            services.AddSingleton<IGetRelationshipTypeDropDownElementsService, GetRelationshipTypeDropDownElementsService>();
            services.AddSingleton<IGetDropDownSelectListService, GetDropDownSelectListService>();
            services.AddSingleton<IGetDropDownSelectListService, GetDropDownSelectListService>();
            services.AddSingleton<IFindAllRelationshipTypesService, FindAllRelationshipTypesService>();
            services.AddSingleton<IFindAllClaimingReasonsService, FindAllClaimingReasonsService>();
            services.AddSingleton<IPrepareClaimSupportingDocumentsService, PrepareClaimSupportingDocumentsService>();
            services.AddScoped<IFindContributionsUploadStatisticsService, FindContributionsUploadStatisticsService>();
            services.AddScoped<IFindScheduleOfInsurableEarningsService, FindScheduleOfInsurableEarningsService>();
            services.AddScoped<IFindSchemeRatesService, FindSchemeRatesService>();
            services.AddScoped<IFindContributionsReportService, FindContributionsReportService>();
            services.AddScoped<IFindPeriodDeclarationService, FindPeriodDeclarationService>();
            services.AddScoped<ISavePeriodDeclarationsService, SavePeriodDeclarationsService>();
            services.AddScoped<IFindContributionsService, FindContributionsService>();
            services.AddScoped<IValidateContributionsService, ValidateContributionsService>();
            services.AddScoped<ISaveContributionsService, SaveContributionsService>();
            services.AddScoped<IGetEmployerClearanceCertificateClosingBalanceService, GetEmployerClearanceCertificateClosingBalanceService>();
            services.AddScoped<IFindAllCitizenshipService, FindAllCitizenshipService>();
            services.AddScoped<IFindContributionRatesService, FindContributionRatesService>();
            services.AddScoped<IGetCitizenshipDropDownElementsService, GetCitizenshipDropDownElementsService>();
            services.AddScoped<IFindEmployerRegistrationDocumentsService, FindEmployerRegistrationDocumentsService>();
            services.AddScoped<IGenerateCertificateService, GenerateCertificateService>();
            services.AddScoped<IVerifyComplianceCertificateService, VerifyComplianceCertificateService>();
            services.AddScoped<IGetCurrencyDropDownElementsService, GetCurrencyDropDownElementsService>();
            services.AddScoped<IFindAllCurrenciesService, FindAllCurrenciesService>();
            services.AddScoped<IFindAllMaritalStatusesService, FindAllMaritalStatusesService>();
            services.AddScoped<IFindAllCitiesService, FindAllCitiesService>();
            services.AddScoped<ISaveClaimVerificationCodeService, SaveClaimVerificationCodeService>();
            services.AddScoped<ICountriesDropDownElementsService, CountriesDropDownElementsService>();
            services.AddScoped<IPrepareNonMemberClaimObjectService, PrepareNonMemberClaimObjectService>();
            services.AddScoped<ISaveMemberClaimService, SaveMemberClaimService>();
            services.AddScoped<IFindAllGendersService, FindAllGendersService>();
            services.AddScoped<IPrepareMemberClaimDocumentsService, PrepareMemberClaimDocumentsService>();
            services.AddScoped<IPreparedMemberClaimObjectService, PreparedMemberClaimObjectService>();
            services.AddScoped<IGetClaimDocumentsByReasonService, GetClaimDocumentsByReasonService>();
            services.AddScoped<ICitiesDropDownElementsService, CitiesDropDownElementsService>();
            services.AddScoped<IValidateMinimumWageService, ValidateMinimumWageService>();
            services.AddScoped<IPrepareCheckoutService, PrepareCheckoutService>();
            services.AddScoped<ICheckPaymentStatusService, CheckPaymentStatusService>();
            services.AddScoped<IFindAllNationalitiesService, FindAllNationalitiesService>();
            services.AddScoped<IGetGenderDropDownElementsService, GetGenderDropDownElementsService>();
            services.AddScoped<IGetMaritalStatusesDropDownElementsService, GetMaritalStatusesDropDownElementsService>();
            services.AddScoped<IGetNationalityDropDownElementsService, GetNationalityDropDownElementsService>();
            services.AddScoped<IFindEmployeeService, FindEmployeeService>();
            services.AddScoped<IFindAllPayeeRelationshipTypesService, FindAllPayeeRelationshipTypesService>();
            services.AddScoped<IGetPayeeRelationshipTypeDropDownElementsService, GetPayeeRelationshipTypeDropDownElementsService>();
            services.AddScoped<IFindEmploymentsService, FindEmploymentsService>();
            services.AddScoped<ISaveEmployeeService, SaveEmployeeService>();
            services.AddScoped<ISavePaymentDetailsService, SavePaymentDetailsService>();
            services.AddScoped<IFindEmployeeListingService, FindEmployeeListingService>();
            services.AddSingleton<IFindClaimsService, FindClaimsService>();
            services.AddScoped<IFindCurrencyRateService, FindCurrencyRateService>();
            services.AddSingleton<IPrepareNonMemberClaimService, PrepareNonMemberClaimService>();
            services.AddSingleton<IGetTitlesDropDownElementsService, GetTitlesDropDownElementsService>();
            services.AddSingleton<IFindBanksService, FindBanksService>();
            services.AddSingleton<IGetClaimDocumentNamesByClaimReasonCodeService, GetClaimDocumentNamesByClaimReasonCodeService>();
            services.AddSingleton<ISaveClaimService, SaveClaimService>();
            services.AddSingleton<IMemberLoginService, MemberLoginService>();
            services.AddSingleton<IValidateNonMemberClaimSubmissionService, ValidateNonMemberClaimSubmissionService>();
            services.AddSingleton<IFindRegionsService, FindRegionsService>();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IFindAllTitlesService, FindAllTitlesService>();
            services.AddSingleton<IAddBankDetailsService, AddBankDetailsService>();
            services.AddSingleton<IFindEventTypesService, FindEventTypesService>();
            services.AddSingleton<IFindClaimTypesService, FindClaimTypesService>();
            services.AddSingleton<IAddBeneficiaryService, AddBeneficiaryService>();
            services.AddSingleton<IFindBankDetailsService, FindBankDetailsService>();
            services.AddSingleton<IFindRegionCodesService, FindRegionCodesService>();
            services.AddSingleton<IFindAllAccidentsService, FindAllAccidentsService>();
            services.AddSingleton<IFindBenefitTypesService, FindBenefitTypesService>();
            services.AddSingleton<IFindBankBranchesService, FindBankBranchesService>();
            services.AddSingleton<IBankBranchHandlerService, BankBranchHandlerService>();
            services.AddSingleton<IFindCurrencyCodesService, FindCurrencyCodesService>();
            services.AddSingleton<IAddPrincipalMemberService, AddPrincipalMemberService>();
            services.AddSingleton<IPrepareNonMemberClaimObjectService, PrepareNonMemberClaimObjectService>();
            services.AddSingleton<IFindOccupationCodesService, FindOccupationCodesService>();
            services.AddSingleton<ICheckDuplicateClaimService, CheckDuplicateClaimService>();
            services.AddSingleton<IFindPrincipalMemberService, FindPrincipalMemberService>();
            services.AddSingleton<IGetBanksDropDownListService, GetBanksDropDownListService>();
            services.AddSingleton<IFindClassOfCaseCodesService, FindClassOfCaseCodesService>();
            services.AddSingleton<IPrepareViewDocumentsService, PrepareViewDocumentsService>();
            services.AddSingleton<IFindActivityOfWorkmanService, FindActivityOfWorkmanService>();
            services.AddSingleton<IPrepareClaimDocumentsService, PrepareClaimDocumentsService>();
            services.AddSingleton<IFindUnsafeFactorCodesService, FindUnsafeFactorCodesService>();
            services.AddSingleton<ISubmitAccidentDetailsService, SubmitAccidentDetailsService>();
            services.AddSingleton<IClaimAddBenefitRequestService, ClaimAddBenefitRequestService>();
            services.AddSingleton<IFindClaimDocumentNamesService, FindClaimDocumentNamesService>();
            services.AddSingleton<IFindNatureOfEmploymentService, FindNatureOfEmploymentService>();
            services.AddSingleton<IFindNatureOfEmploymentService, FindNatureOfEmploymentService>();
            services.AddScoped<IValidateEmployerEmployeeService, ValidateEmployerEmployeeService>();
            services.AddScoped<IFindAllEmployerAccidentsService, FindAllEmployerAccidentsService>();
            services.AddSingleton<IGetLateSubmissionAmountService, GetLateSubmissionAmountService>();
            services.AddSingleton<IFindAccidentStatusCodesService, FindAccidentStatusCodesService>();
            services.AddSingleton<IFindTypeOfAccidentCodesService, FindTypeOfAccidentCodesService>();
            services.AddSingleton<IGetEventTypeDescriptionService, GetEventTypeDescriptionService>();
            services.AddSingleton<IValidatePrincipalMemberService, ValidatePrincipalMemberService>();
            services.AddSingleton<IFindNatureOfInjuryCodesService, FindNatureOfInjuryCodesService>();
            services.AddScoped<IGetEmployerClosingBalanceService, GetEmployerClosingBalanceService>();
            services.AddSingleton<IFindInsuranceStatusCodesService, FindInsuranceStatusCodesService>();
            services.AddSingleton<IFindThirdPartStatusCodesService, FindThirdPartStatusCodesService>();
            services.AddSingleton<IFindBodyPartInjuredCodesService, FindBodyPartInjuredCodesService>();
            services.AddSingleton<IFindAgencyOfAccidentCodesService, FindAgencyOfAccidentCodesService>();
            services.AddSingleton<IGetRelationshipDescriptionService, GetRelationshipDescriptionService>();
            services.AddSingleton<IGetBankBranchesDropDownListService, GetBankBranchesDropDownListService>();
            services.AddSingleton<IPrepareAccompanyingDocumentsService, PrepareAccompanyingDocumentsService>();
            services.AddScoped<IPrepareAccidentRequestViewModelService, PrepareAccidentRequestViewModelService>();
            services
                .AddSingleton<IFindPlaceOfOccurrenceDictionariesService, FindPlaceOfOccurrenceDictionariesService>();

            services.AddSingleton<IFindEmployeesService, FindEmployeesService>();
            services.AddScoped<ISaveClaimantDeclaredEmploymentsService, SaveClaimantDeclaredEmploymentsService>();
            services.AddSingleton<IFindPrincipalMemberAjaxService, FindPrincipalMemberAjaxService>();
            services.AddSingleton<IFindStatementValuesService, FindStatementValuesService>();
            services.AddSingleton<IFindEmployerContributionsService, FindEmployerContributionsService>();
            services.AddSingleton<IFindContributionDeclarationsService, FindContributionDeclarationsService>();
            services.AddScoped<IAPWCSDocumentUploadService, APWCSDocumentUploadService>();
            services.AddScoped<IAPWCSAccidentMappingService, APWCSAccidentMappingService>();
            services.AddScoped<ISubmitAPWCSAccidentDetailsService, SubmitAPWCSAccidentDetailsService>();

            // services.AddScoped<ISendOtpService, SendOtpService>();
            services.AddScoped<ISendSmsService, SendSmsService>();
            services.AddScoped<IResolveBeneficiaryDataService, ResolveBeneficiaryDataService>();
            services.AddScoped<IGenerateOtpNumberService, GenerateOtpNumberService>();
            services.AddSingleton<IFindPersonByIdNumberService, FindPersonByIdNumberService>();
            services.AddSingleton<IFindEmployerInspectionsService, FindEmployerInspectionsService>();
            services.AddSingleton<ISaveApprovalDecisionService, SaveApprovalDecisionService>();
            services.AddScoped<IVerifyClaimVerificationCodeService, VerifyClaimVerificationCodeService>();
            services.AddScoped<ISendEmailService, SendEmailService>();
            services.AddScoped<IGetQRCodeService, GetQRCodeService>();
            services.AddScoped<IGetLoggedOnMemberUserService, GetLoggedOnMemberUserService>();
            services.AddScoped<IFindNotificationsService, FindNotificationsService>();
            services.AddScoped<IFactoryService, FactoryService>();
         
           // services.AddSingleton<IConverter, SynchronizedConverter>();
            services.AddScoped<IFactoryCertificateService, FactoryCertificateService>();
            services.AddScoped<IFactoryCertificateDataService, FactoryCertificateDataService>();
            services.AddScoped<IFactorySecurityFeatureService, FactorySecurityFeatureService>();
            services.AddScoped<IFactoryPdfGenerationService, FactoryPdfGenerationService>();

            services.AddScoped<ISaveNotificationService, SaveNotificationService>();
            services.AddScoped<IUpdateNotificationReadStatusService, UpdateNotificationReadStatusService>();
            services.AddScoped<ISaveWifiRequestService, SaveWifiRequestService>();
            services.AddScoped<IFindWifiRequestsService, FindWifiRequestsService>();
            services.AddScoped<IResolveAPWCSBeneficiaryDataService,ResolveAPWCSBeneficiaryDataService>();
            services.AddScoped<ISaveAPWCSClaimVerificationCodeService, SaveAPWCSClaimVerificationCodeService>();




            int sessionTimeout = Configuration.GetValue<int>("ApplicationSettings:SessionTimeout");

            services.ConfigureApplicationCookie(options =>
            {
                options.SlidingExpiration = true;
                options.LoginPath = "/Identity/Account/Login"; // Updated to standard login path
                options.ReturnUrlParameter = "returnUrl"; // Standard parameter name
                options.Events = new CookieAuthenticationEvents();
                options.LogoutPath = "/Identity/Account/Logout";
                options.Cookie.Name = "AspNetCore.Identity.Application";
                options.ExpireTimeSpan = TimeSpan.FromSeconds(sessionTimeout);
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
            });

            services.AddDistributedMemoryCache();
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            services.Configure<DataProtectionTokenProviderOptions>(dataProtectionTokenProviderOptions =>
            {
                dataProtectionTokenProviderOptions.TokenLifespan = TimeSpan.FromHours(3);
            });

            services.AddDataProtection()
                .PersistKeysToFileSystem(new DirectoryInfo(@"C:\temp-keys\")) // Use a persistent location
                .SetApplicationName("Portal"); // Set a consistent application name
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder applicationBuilder, IWebHostEnvironment webHostEnvironment)
        {
            if (webHostEnvironment.IsDevelopment())
            {
                applicationBuilder.UseDeveloperExceptionPage();
                // applicationBuilder.UseExceptionHandler("/Home/Error");
            }
            else
            {
                // applicationBuilder.UseHsts();
                applicationBuilder.UseDeveloperExceptionPage();
                // applicationBuilder.UseExceptionHandler("/Home/Error");
            }

            // ────────────────────────────────────────────────────────────
            // ░░░  NO-CACHE MIDDLEWARE: set headers on every response  ░░░
            // ────────────────────────────────────────────────────────────
            applicationBuilder.Use(async (context, next) =>
            {
                // Register a callback that will fire right before the headers are flushed:
                context.Response.OnStarting(() =>
                {
                    // Overwrite any Cache-Control that might have been set downstream:
                    context.Response.Headers["Cache-Control"] =
                        "no-store, no-cache, must-revalidate, proxy-revalidate";
                    context.Response.Headers["Pragma"] = "no-cache";
                    context.Response.Headers["Expires"] = "0";

                    return Task.CompletedTask;
                });

                await next();
            });
            // ──────────────────────────────────────────────────────────────────

            // ② If you need ResponseCaching for other parts of your app, keep it here.
            //    But it will not override the OnStarting values above, because that ran last.
            applicationBuilder.UseResponseCaching();

            applicationBuilder.UseStaticFiles();
            applicationBuilder.UseCookiePolicy();
            applicationBuilder.UseRouting();
            applicationBuilder.UseCors("MyPolicy");
            applicationBuilder.UseAuthentication();
            applicationBuilder.UseAuthorization();
            applicationBuilder.UseSession();
            applicationBuilder.UseHttpsRedirection();

            applicationBuilder.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    "default",
                    "{controller=Default}/{action=Index}/{id?}");
                endpoints.MapRazorPages();
            });
        }
    }
}