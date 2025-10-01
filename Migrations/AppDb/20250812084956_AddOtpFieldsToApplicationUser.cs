using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Migrations.AppDb
{
    /// <inheritdoc />
    public partial class AddOtpFieldsToApplicationUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    BPNumber = table.Column<long>(type: "bigint", nullable: false),
                    Transaction_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Transaction_Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Reference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Scheme = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RunningBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "ActionResponses",
                columns: table => new
                {
                    RowsAffected = table.Column<int>(type: "int", nullable: false),
                    ErrorNumber = table.Column<long>(type: "bigint", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "ActiveEmp",
                columns: table => new
                {
                    SSNNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EmployerBusinessPartnerNumber = table.Column<long>(type: "bigint", nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Firstname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorksNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sex = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fromdate = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActiveEmp", x => x.SSNNumber);
                });

            migrationBuilder.CreateTable(
                name: "ActiveEmps",
                columns: table => new
                {
                    SSNNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Firstname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorksNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sex = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fromdate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RowNum = table.Column<long>(type: "bigint", nullable: false),
                    TotalCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActiveEmps", x => x.SSNNumber);
                });

            migrationBuilder.CreateTable(
                name: "AddEmpReslt",
                columns: table => new
                {
                    BusinessPartnerNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SSN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IDnumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RowsAffected = table.Column<int>(type: "int", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "AnnualContributionStatistics",
                columns: table => new
                {
                    MonthName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Period = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SsrNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Year = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeclaredContributions = table.Column<int>(type: "int", nullable: false),
                    UploadedContributions = table.Column<int>(type: "int", nullable: false),
                    Variance = table.Column<int>(type: "int", nullable: false),
                    VarianceUSD = table.Column<int>(type: "int", nullable: false),
                    VarianceZIG = table.Column<int>(type: "int", nullable: false),
                    DeclaredContributionsUSD = table.Column<int>(type: "int", nullable: false),
                    UploadedContributionsUSD = table.Column<int>(type: "int", nullable: false),
                    DeclaredContributionsZIG = table.Column<int>(type: "int", nullable: false),
                    UploadedContributionsZIG = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Bank",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CodeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bank", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "BaseCurrency",
                columns: table => new
                {
                    BaseCurrency = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Branch",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CodeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "certificateResponses",
                columns: table => new
                {
                    TradeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CertificateNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VerificationCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "CheckP4UploadTOTS",
                columns: table => new
                {
                    Period = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmpCount = table.Column<int>(type: "int", nullable: false),
                    NPSInsurableEarningsTOT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NPSContributionsTOT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BasicWCIFTOT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualInsurableEarningsTOT = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    CityCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.CityCode);
                });

            migrationBuilder.CreateTable(
                name: "Citizenships",
                columns: table => new
                {
                    CitizenshipCode = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CitizenshipDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citizenships", x => x.CitizenshipCode);
                });

            migrationBuilder.CreateTable(
                name: "closingBalanceForEmployer",
                columns: table => new
                {
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "closingBalanceForEmployerClearanceCertificate",
                columns: table => new
                {
                    CurrentMonthBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LastMonthBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OverallBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "CompanyTypes",
                columns: table => new
                {
                    CompanyTypeCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CompanyTypeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyTypes", x => x.CompanyTypeCode);
                });

            migrationBuilder.CreateTable(
                name: "ComplianceCertificateDetails",
                columns: table => new
                {
                    BPNumber = table.Column<long>(type: "bigint", nullable: false),
                    SequenceNumber = table.Column<long>(type: "bigint", nullable: false),
                    VerificationCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumberOfEmployees = table.Column<int>(type: "int", nullable: false),
                    CertificateGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CertificateNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "ContibutionUploadHistories",
                columns: table => new
                {
                    Uploadseq = table.Column<int>(type: "int", nullable: false),
                    EmployerBP = table.Column<long>(type: "bigint", nullable: false),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Period = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUploaded = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UploadStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UploadComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumberOfRows = table.Column<int>(type: "int", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Contributions",
                columns: table => new
                {
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SSNNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Firstname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Period = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NPSInsEarning = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NPSContrib = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualInsEarning = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InsEarningVariance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualContri = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NPSContribVariance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BPNumber = table.Column<long>(type: "bigint", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapturedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCaptured = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "ContributionsHeaders",
                columns: table => new
                {
                    Period = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SsrNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumberOfEmployeesPobs = table.Column<int>(type: "int", nullable: false),
                    NumberOfEmployeesApwcs = table.Column<int>(type: "int", nullable: false),
                    TotalInsurableEarningsPobs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalInsurableEarningsApwcs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ContributionPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaximumInsurableEarnings = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DateCaptured = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectionStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContributionsConversionRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "ContributionsSchedule",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeriodFrom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PeriodTo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InsurableEarnings = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ceiling = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContributionsSchedule", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContributionsUploadTotals",
                columns: table => new
                {
                    Period = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeCount = table.Column<int>(type: "int", nullable: false),
                    InsurableEarningsTotalPOBS = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ContributionsTotalPOBS = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BasicWCIFTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualInsurableEarningsTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "contributionTamplateDtos",
                columns: table => new
                {
                    SSNNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Firstname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorksNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sex = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fromdate = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contributionTamplateDtos", x => x.SSNNumber);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Currencies",
                columns: table => new
                {
                    EntryNo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CurrencyName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currencies", x => x.EntryNo);
                });

            migrationBuilder.CreateTable(
                name: "CurrentEmployees",
                columns: table => new
                {
                    SSNNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Firstname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorksNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sex = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fromdate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RowNum = table.Column<long>(type: "bigint", nullable: false),
                    TotalCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurrentEmployees", x => x.SSNNumber);
                });

            migrationBuilder.CreateTable(
                name: "CurrentEmployers",
                columns: table => new
                {
                    BusinessPartnerNumber = table.Column<long>(type: "bigint", nullable: false),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployerType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WCIFEmployer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LegalName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TradeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MainBusinessActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommencementDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IndustryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IndustryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Verified = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NPSInsurableEarnings = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WCIFWageBill = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActivityStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalNPSEmployees = table.Column<int>(type: "int", nullable: false),
                    TotalWCIFEmployees = table.Column<int>(type: "int", nullable: false),
                    Address1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalAddress1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalAddress2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalAddress3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalAddress4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalTown = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalRegion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobilePhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TelephoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Website = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BranchCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WCIFRate = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "currentP4Results",
                columns: table => new
                {
                    ContributionPeriod = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NumberOfEmployees = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "DatabaseResponses",
                columns: table => new
                {
                    RowsAffected = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "DirectorTypes",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CodeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectorTypes", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "EmailSetting",
                columns: table => new
                {
                    SMTP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SenderEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PortNumber = table.Column<int>(type: "int", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "employeeEmail",
                columns: table => new
                {
                    emailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    firstName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "EmployeeStatementResponses",
                columns: table => new
                {
                    EmploymentPeriod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TradeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Contributions = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MembershipDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CurrentEmployer = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "EmployerDocuments",
                columns: table => new
                {
                    Condition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OptionGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalDocuments = table.Column<int>(type: "int", nullable: false),
                    DocumentTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentTypeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "EmployerEstimateBillRequests",
                columns: table => new
                {
                    SelectedPeriod = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "EmployerEstimateBillResponses",
                columns: table => new
                {
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APWCS = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    POBS = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "EmployerRegistrationDocuments",
                columns: table => new
                {
                    Ssn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Deleted = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BpNumber = table.Column<long>(type: "bigint", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Reference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileContent = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceModule = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileExtension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUploaded = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateVerified = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "EmployerResults",
                columns: table => new
                {
                    RowsAffected = table.Column<int>(type: "int", nullable: false),
                    ErrorNumber = table.Column<int>(type: "int", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Employers",
                columns: table => new
                {
                    BusinessPartnerNumber = table.Column<long>(type: "bigint", nullable: false),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployerType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WCIFEmployer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LegalName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TradeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MainBusinessActivity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommencementDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IndustryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IndustryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Verified = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NPSInsurableEarnings = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WCIFWageBill = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActivityStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalNPSEmployees = table.Column<int>(type: "int", nullable: false),
                    TotalWCIFEmployees = table.Column<int>(type: "int", nullable: false),
                    Address1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalAddress1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalAddress2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalAddress3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalAddress4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalTown = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalRegion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobilePhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TelephoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Website = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BranchCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WCIFRate = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "EmployersNameAndSSR",
                columns: table => new
                {
                    SsrNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TradeName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployersNameAndSSR", x => x.SsrNumber);
                });

            migrationBuilder.CreateTable(
                name: "EmployerTypes",
                columns: table => new
                {
                    EmployerTypeCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EmployerTypeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployerTypes", x => x.EmployerTypeCode);
                });

            migrationBuilder.CreateTable(
                name: "employerViewModels",
                columns: table => new
                {
                    BusinessPartnerNumber = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployerType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LegalName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    TradeName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    MainBusinessActivity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CommencementDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IndustryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VoluntarySSN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WCIFEmployer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NPSInsurableEarnings = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WCIFWageBill = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActivityStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WCIFRate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZoneName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZoneCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchemeType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalNPSEmployees = table.Column<int>(type: "int", nullable: true),
                    TotalWCIFEmployees = table.Column<int>(type: "int", nullable: false),
                    Address1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Address4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    City = table.Column<short>(type: "smallint", nullable: true),
                    RegionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostalAddress1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PostalAddress2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PostalAddress3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostalAddress4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostalTownCode = table.Column<short>(type: "smallint", nullable: false),
                    PostalRegion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCountry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobilePhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TelephoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Website = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BankName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BranchCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employerViewModels", x => x.BusinessPartnerNumber);
                });

            migrationBuilder.CreateTable(
                name: "EmploymentNatures",
                columns: table => new
                {
                    NatureOfEmploymentCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NatureOfEmploymentDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmploymentNatures", x => x.NatureOfEmploymentCode);
                });

            migrationBuilder.CreateTable(
                name: "Employments",
                columns: table => new
                {
                    BPNumber = table.Column<long>(type: "bigint", nullable: false),
                    EmploymentSeq = table.Column<long>(type: "bigint", nullable: false),
                    EmployerBPNumber = table.Column<long>(type: "bigint", nullable: false),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EmploymentEndDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmpId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorksNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Ministry = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Occupation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NatureOfEmployment = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EmploymentStatusDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusOfEmployment = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NatureOfEmploymentDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SalaryOnCommencement = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WorkStation = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "EmploymentsConfirmationDtos",
                columns: table => new
                {
                    MemberIdNumber = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    ReferenceNumber = table.Column<long>(type: "bigint", nullable: false),
                    SSRNumber = table.Column<string>(type: "nvarchar(10)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    Surname = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NameOfEmployer = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(6)", nullable: true),
                    LastSalary = table.Column<decimal>(type: "money", nullable: true),
                    CauseOfClaim = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(150)", nullable: true),
                    CreationSource = table.Column<string>(type: "nvarchar(4)", nullable: true),
                    ConfirmationStatus = table.Column<string>(type: "nvarchar(1)", nullable: true),
                    ConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConfirmationDoneBy = table.Column<string>(type: "nvarchar(150)", nullable: true),
                    Declined = table.Column<string>(type: "nvarchar(1)", nullable: true),
                    DeclinedBy = table.Column<string>(type: "nvarchar(150)", nullable: true),
                    DateDeclined = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SSNNumber = table.Column<string>(type: "nvarchar(10)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "EmploymentStatuses",
                columns: table => new
                {
                    StatusOfEmploymentCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StatusOfEmploymentDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmploymentStatuses", x => x.StatusOfEmploymentCode);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TimeStamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HostMachine = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FormerEmployees",
                columns: table => new
                {
                    SSNNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Firstname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorksNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sex = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fromdate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RowNum = table.Column<long>(type: "bigint", nullable: false),
                    TotalCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Gender",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CodeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gender", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "InActiveEmps",
                columns: table => new
                {
                    SSNNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Firstname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorksNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sex = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fromdate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RowNum = table.Column<long>(type: "bigint", nullable: false),
                    TotalCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Industries",
                columns: table => new
                {
                    IndustryCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IndustryName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Industries", x => x.IndustryCode);
                });

            migrationBuilder.CreateTable(
                name: "insertEERResults",
                columns: table => new
                {
                    BusinessPartnerNumber = table.Column<long>(type: "bigint", nullable: true),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RowsAffected = table.Column<int>(type: "int", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Inspections",
                columns: table => new
                {
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Period = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Year = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Month = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    POBSNumofworkers = table.Column<int>(type: "int", nullable: true),
                    APWCSNumofworkers = table.Column<int>(type: "int", nullable: true),
                    InsurableEarningPOBS = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    POBSContribution = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    POBSSurcharge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    P4sLatePenalty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    InsurableEarningAPWCS = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    APWCSPremiums = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    APWCSPenalty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalForMonth = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    POBSAmtPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    APWCSAmtPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    POBSVariance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    APWCSVariance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DateLastPaidPOBS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateLastPaidAPWCS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    APWCSReceiptNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    POBSBillAdjustment = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    APWCSBillAdjustment = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DateCaptured = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CapturedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastEditedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateLastEdited = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "isValidResult",
                columns: table => new
                {
                    IsValidEmployer = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IsValidEmployee = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsValidPayment = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_isValidResult", x => x.IsValidEmployer);
                });

            migrationBuilder.CreateTable(
                name: "LastPaymentDetails",
                columns: table => new
                {
                    ValidMonths = table.Column<int>(type: "int", nullable: false),
                    DateLastPaid = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EmployerClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumberOfActiveEmployees = table.Column<int>(type: "int", nullable: false),
                    NumberOfUploadedP4Employees = table.Column<int>(type: "int", nullable: false),
                    LastDateOfP4Uploads = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "MaritalStatuses",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CodeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaritalStatuses", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "MaximumInsurablEarnings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ContributionPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaximumInsurableEarnings = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaximumInsurablEarnings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaximumInsurableEarningsResponseDto",
                columns: table => new
                {
                    ContributionPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaximumInsurableEarnings = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Ministries",
                columns: table => new
                {
                    GovernmentMinistryCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GovernmentMinistryDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ministries", x => x.GovernmentMinistryCode);
                });

            migrationBuilder.CreateTable(
                name: "NameAndIDNumber",
                columns: table => new
                {
                    SSNNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BusinessPartnerNumber = table.Column<long>(type: "bigint", nullable: false),
                    IDNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IDType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Nationalities",
                columns: table => new
                {
                    NationalityCode = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NationalityDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nationalities", x => x.NationalityCode);
                });

            migrationBuilder.CreateTable(
                name: "P4Header",
                columns: table => new
                {
                    Period = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumberOfEmployeesPOBS = table.Column<int>(type: "int", nullable: false),
                    NumberOfEmployeesAPWCS = table.Column<int>(type: "int", nullable: false),
                    TotalInsurableEarningsPOBS = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalInsurableEarningsAPWCS = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ContributionPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaximumInsurableEarnings = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DateCaptured = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectionStatus = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    SSRNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ValueDate = table.Column<int>(type: "int", nullable: false),
                    DateCreated = table.Column<int>(type: "int", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Reference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TradeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LotNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BankNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceiptNumber = table.Column<long>(type: "bigint", nullable: false),
                    BankAccount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TimeCreated = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    POBSAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    APWCSAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    POBSContractAccount = table.Column<int>(type: "int", nullable: false),
                    APWCSContractAccount = table.Column<int>(type: "int", nullable: false),
                    UploadBatchNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.SSRNumber);
                });

            migrationBuilder.CreateTable(
                name: "personAddresses",
                columns: table => new
                {
                    Address1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Town = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "PersonBasicDetails",
                columns: table => new
                {
                    SSNNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BusinessPartnerNumber = table.Column<long>(type: "bigint", nullable: false),
                    IDNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IDType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "personEmployments",
                columns: table => new
                {
                    TradeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmploymentStatusDescriptiuon = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "PersonIDAdrresses",
                columns: table => new
                {
                    SSNNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BusinessPartnerNumber = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OtherName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Sex = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaritalStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NationalityCode = table.Column<short>(type: "smallint", nullable: false),
                    CitizenshipCode = table.Column<short>(type: "smallint", nullable: false),
                    TypeOfPerson = table.Column<short>(type: "smallint", nullable: false),
                    Address1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Address4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TownCode = table.Column<short>(type: "smallint", nullable: false),
                    RegionCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    PostalAddress1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PostalAddress2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PostalAddress3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostalAddress4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostalTownCode = table.Column<short>(type: "smallint", nullable: false),
                    PostalRegionCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostalCountryCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    MobilePhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TelephoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IDNumber = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    BirthCertificateNumber = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    PassportNumber = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    DriversLicenceNumber = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "personIDNumbers",
                columns: table => new
                {
                    SSNNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPNumber = table.Column<long>(type: "bigint", nullable: false),
                    IDNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Persons",
                columns: table => new
                {
                    SSNNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessPartnerNumber = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OtherName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sex = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaritalStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NationalityCode = table.Column<int>(type: "int", nullable: false),
                    CitizenshipCode = table.Column<int>(type: "int", nullable: false),
                    TypeOfPerson = table.Column<int>(type: "int", nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmploymentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorksNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Ministry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Occupation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NatureOfEmployment = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StatusOfEmployment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SalaryOnCommencement = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WorkStation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Address1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Address4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TownCode = table.Column<int>(type: "int", nullable: false),
                    RegionCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostalAddress1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PostalAddress2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PostalAddress3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostalAddress4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostalTownCode = table.Column<int>(type: "int", nullable: false),
                    PostalRegionCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostalCountryCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    MobilePhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TelephoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IDNumber = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    BirthCertificateNumber = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    PassportNumber = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    DriversLicenceNumber = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "personSearch",
                columns: table => new
                {
                    criteria = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    searchText = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "POBSContributions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ContributionPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaximumInsurableEarnings = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_POBSContributions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Region",
                columns: table => new
                {
                    code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    codeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Region", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "RelationshipTypes",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CodeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RelationshipTypes", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Schemes",
                columns: table => new
                {
                    SchemeTypeCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchemeTypeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schemes", x => x.SchemeTypeCode);
                });

            migrationBuilder.CreateTable(
                name: "Titles",
                columns: table => new
                {
                    TitleCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TitleDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Titles", x => x.TitleCode);
                });

            migrationBuilder.CreateTable(
                name: "TypesOfPerson",
                columns: table => new
                {
                    PersonTypeCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PersonTypeDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypesOfPerson", x => x.PersonTypeCode);
                });

            migrationBuilder.CreateTable(
                name: "UpdateEmployerViewModels",
                columns: table => new
                {
                    BusinessPartnerNumber = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SSRNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployerType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LegalName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    TradeName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    MainBusinessActivity = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CommencementDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IndustryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VoluntarySSN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WCIFEmployer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NPSInsurableEarnings = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WCIFWageBill = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActivityStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WCIFRate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZoneName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZoneCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchemeType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalNPSEmployees = table.Column<int>(type: "int", nullable: true),
                    TotalWCIFEmployees = table.Column<int>(type: "int", nullable: false),
                    Address1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Address4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    City = table.Column<short>(type: "smallint", nullable: true),
                    RegionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostalAddress1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PostalAddress2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PostalAddress3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostalAddress4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostalTownCode = table.Column<short>(type: "smallint", nullable: false),
                    PostalRegion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCountry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobilePhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TelephoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Website = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BankName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BranchCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UpdateEmployerViewModels", x => x.BusinessPartnerNumber);
                });

            migrationBuilder.CreateTable(
                name: "UpdateEmpReslt",
                columns: table => new
                {
                    BusinessPartnerNumber = table.Column<long>(type: "bigint", nullable: true),
                    SSNNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RowsAffected = table.Column<int>(type: "int", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "UploadResults",
                columns: table => new
                {
                    ContributionsCount = table.Column<int>(type: "int", nullable: false),
                    RowsAffected = table.Column<int>(type: "int", nullable: false),
                    ErrorNumber = table.Column<long>(type: "bigint", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "ValidateP4",
                columns: table => new
                {
                    SystemSSN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonBP = table.Column<long>(type: "bigint", nullable: false),
                    ErrorList = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasErrors = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Accounts");

            migrationBuilder.DropTable(
                name: "ActionResponses");

            migrationBuilder.DropTable(
                name: "ActiveEmp");

            migrationBuilder.DropTable(
                name: "ActiveEmps");

            migrationBuilder.DropTable(
                name: "AddEmpReslt");

            migrationBuilder.DropTable(
                name: "AnnualContributionStatistics");

            migrationBuilder.DropTable(
                name: "Bank");

            migrationBuilder.DropTable(
                name: "BaseCurrency");

            migrationBuilder.DropTable(
                name: "Branch");

            migrationBuilder.DropTable(
                name: "certificateResponses");

            migrationBuilder.DropTable(
                name: "CheckP4UploadTOTS");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "Citizenships");

            migrationBuilder.DropTable(
                name: "closingBalanceForEmployer");

            migrationBuilder.DropTable(
                name: "closingBalanceForEmployerClearanceCertificate");

            migrationBuilder.DropTable(
                name: "CompanyTypes");

            migrationBuilder.DropTable(
                name: "ComplianceCertificateDetails");

            migrationBuilder.DropTable(
                name: "ContibutionUploadHistories");

            migrationBuilder.DropTable(
                name: "Contributions");

            migrationBuilder.DropTable(
                name: "ContributionsHeaders");

            migrationBuilder.DropTable(
                name: "ContributionsSchedule");

            migrationBuilder.DropTable(
                name: "ContributionsUploadTotals");

            migrationBuilder.DropTable(
                name: "contributionTamplateDtos");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropTable(
                name: "Currencies");

            migrationBuilder.DropTable(
                name: "CurrentEmployees");

            migrationBuilder.DropTable(
                name: "CurrentEmployers");

            migrationBuilder.DropTable(
                name: "currentP4Results");

            migrationBuilder.DropTable(
                name: "DatabaseResponses");

            migrationBuilder.DropTable(
                name: "DirectorTypes");

            migrationBuilder.DropTable(
                name: "EmailSetting");

            migrationBuilder.DropTable(
                name: "employeeEmail");

            migrationBuilder.DropTable(
                name: "EmployeeStatementResponses");

            migrationBuilder.DropTable(
                name: "EmployerDocuments");

            migrationBuilder.DropTable(
                name: "EmployerEstimateBillRequests");

            migrationBuilder.DropTable(
                name: "EmployerEstimateBillResponses");

            migrationBuilder.DropTable(
                name: "EmployerRegistrationDocuments");

            migrationBuilder.DropTable(
                name: "EmployerResults");

            migrationBuilder.DropTable(
                name: "Employers");

            migrationBuilder.DropTable(
                name: "EmployersNameAndSSR");

            migrationBuilder.DropTable(
                name: "EmployerTypes");

            migrationBuilder.DropTable(
                name: "employerViewModels");

            migrationBuilder.DropTable(
                name: "EmploymentNatures");

            migrationBuilder.DropTable(
                name: "Employments");

            migrationBuilder.DropTable(
                name: "EmploymentsConfirmationDtos");

            migrationBuilder.DropTable(
                name: "EmploymentStatuses");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "FormerEmployees");

            migrationBuilder.DropTable(
                name: "Gender");

            migrationBuilder.DropTable(
                name: "InActiveEmps");

            migrationBuilder.DropTable(
                name: "Industries");

            migrationBuilder.DropTable(
                name: "insertEERResults");

            migrationBuilder.DropTable(
                name: "Inspections");

            migrationBuilder.DropTable(
                name: "isValidResult");

            migrationBuilder.DropTable(
                name: "LastPaymentDetails");

            migrationBuilder.DropTable(
                name: "MaritalStatuses");

            migrationBuilder.DropTable(
                name: "MaximumInsurablEarnings");

            migrationBuilder.DropTable(
                name: "MaximumInsurableEarningsResponseDto");

            migrationBuilder.DropTable(
                name: "Ministries");

            migrationBuilder.DropTable(
                name: "NameAndIDNumber");

            migrationBuilder.DropTable(
                name: "Nationalities");

            migrationBuilder.DropTable(
                name: "P4Header");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "personAddresses");

            migrationBuilder.DropTable(
                name: "PersonBasicDetails");

            migrationBuilder.DropTable(
                name: "personEmployments");

            migrationBuilder.DropTable(
                name: "PersonIDAdrresses");

            migrationBuilder.DropTable(
                name: "personIDNumbers");

            migrationBuilder.DropTable(
                name: "Persons");

            migrationBuilder.DropTable(
                name: "personSearch");

            migrationBuilder.DropTable(
                name: "POBSContributions");

            migrationBuilder.DropTable(
                name: "Region");

            migrationBuilder.DropTable(
                name: "RelationshipTypes");

            migrationBuilder.DropTable(
                name: "Schemes");

            migrationBuilder.DropTable(
                name: "Titles");

            migrationBuilder.DropTable(
                name: "TypesOfPerson");

            migrationBuilder.DropTable(
                name: "UpdateEmployerViewModels");

            migrationBuilder.DropTable(
                name: "UpdateEmpReslt");

            migrationBuilder.DropTable(
                name: "UploadResults");

            migrationBuilder.DropTable(
                name: "ValidateP4");
        }
    }
}
