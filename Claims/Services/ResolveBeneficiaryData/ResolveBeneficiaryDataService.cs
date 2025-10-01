using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Portal.Claims.Dtos;
using Portal.Claims.Enums;
using Portal.Services.PrincipalMember.Dtos;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Portal.Claims.Services.ResolveBeneficiaryData;

public class ResolveBeneficiaryDataService(
    IHttpContextAccessor httpContextAccessor,
    ILogger<ResolveBeneficiaryDataService> logger) : IResolveBeneficiaryDataService
{
    public ResolvedBeneficiaryResponse ResolveBeneficiaryData(string beneficiaryDetails)
    {
        List<BeneficiaryPersonDto> beneficiaryPersonDtos = [];
        HttpContext httpContext = httpContextAccessor.HttpContext;
        Root root = JsonSerializer.Deserialize<Root>(beneficiaryDetails);
        List<BeneficiaryBankDetailsRequestDto> beneficiaryBankDetailsRequestDtos = [];

        if (httpContext is null)
        {
            throw new ArgumentNullException(nameof(beneficiaryDetails));
        }

        bool isFirstRecord = true;
        string beneficiaryIdNumber = string.Empty;
        string beneficiaryMobileNumber = string.Empty;
        int numberOfBeneficiaries = root.SubmissionData.Count;

        foreach (SubmissionData submissionData in root.SubmissionData)
        {
            Bank bank = submissionData.Bank;
            UsdBank usdBank = submissionData.UsdBank;
            Contact contact = submissionData.Contact;
            Personal personal = submissionData.Personal;

            try
            {
                beneficiaryBankDetailsRequestDtos =
                [
                    new()
                    {
                        UserId = 0,
                        SchemeType = "POBS",
                        NPDGUID = Guid.Empty,
                        LastUpdatedByUserId = 0,
                        BusinessPartnerNumber = 0,
                        DateCaptured = DateTime.Now,
                        IdNumber = personal.IdNumber,
                        DateLastUpdated = DateTime.Now,
                        Username = contact.EmailAddress,
                        AccountCurrency = bank.Currency,
                        BankCode = GetCode(bank.BankCode),
                        AccountNumber = bank.AccountNumber,
                        BranchCode = GetCode(bank.BranchCode),
                        CalculationReference = 0
                    },
                    new()
                    {
                        UserId = 0,
                        SchemeType = "POBS",
                        NPDGUID = Guid.Empty,
                        LastUpdatedByUserId = 0,
                        BusinessPartnerNumber = 0,
                        DateCaptured = DateTime.Now,
                        IdNumber = personal.IdNumber,
                        DateLastUpdated = DateTime.Now,
                        Username = contact.EmailAddress,
                        AccountCurrency = usdBank.UsdCurrency,
                        BankCode = GetCode(usdBank.UsdBankCode),
                        AccountNumber = usdBank.UsdAccountNumber,
                        BranchCode = GetCode(usdBank.UsdBranchCode),
                        CalculationReference = 0
                    }
                ];

                BeneficiaryPersonDto beneficiaryPersonDto = HasMaskedProperties(personal) && numberOfBeneficiaries == 1
                    ? CreateBeneficiary(submissionData)
                    : new()
                    {
                        SsnNumber = string.Empty,
                        BusinessPartnerNumber = 0,
                        CalculationReference = 0,
                        EmployerBusinessPartnerNumber = 0,
                        Title = personal.Title,
                        FirstName = personal.FirstName,
                        Surname = personal.LastName,
                        OtherName = string.Empty,
                        Sex = GetCode(personal.Gender),
                        CreationSource = "Portal",
                        BirthDate = ConvertStringToDateTime(personal.DateOfBirth),
                        DeathDate = new DateTime(9999,
                            12,
                            31),
                        MaritalStatusCode = GetCode(personal.MaritalStatusCode),
                        NationalityCode = GetCode(personal.NationalityCode),
                        CitizenshipCode = GetCode(personal.CitizenshipCode),
                        BirthDateComment = string.Empty,
                        EmploymentDateComment = string.Empty,
                        TypeOfPerson = GetCode(personal.RelationshipType)
                            .Equals("CLD")
                            ? "CHILD"
                            : "BENEFICIARY",
                        FromDate = new DateTime(9999,
                            12,
                            31),
                        ToDate = new DateTime(9999,
                            12,
                            31),
                        AddressValidFromDate = new DateTime(9999,
                            12,
                            31),
                        AddressValidToDate = new DateTime(9999,
                            12,
                            31),
                        EmploymentType = "0",
                        WorksNumber = string.Empty,
                        Ministry = string.Empty,
                        Occupation = string.Empty,
                        NatureOfEmployment = "0",
                        StatusOfEmployment = "0",
                        Suffix = string.Empty,
                        SalaryOnCommencement = 0,
                        WorkStation = string.Empty,
                        Address1 = contact.Address1,
                        Address2 = contact.Address2,
                        Address3 = contact.Address3,
                        Address4 = string.Empty,
                        TownCode = GetCode(contact.TownCode),
                        RegionCode = "0",
                        CountryCode = GetCode(contact.CountryCode),
                        PostalAddress1 = contact.Address1,
                        PostalAddress2 = contact.Address2,
                        PostalAddress3 = contact.Address3,
                        PostalAddress4 = contact.Address1,
                        PostalTownCode = "0",
                        PostalRegionCode = string.Empty,
                        RelationshipTypeCode = GetCode(personal.RelationshipType),
                        PostalCountryCode = GetCode(contact.CountryCode),
                        ZoneCode = string.Empty,
                        MobilePhone = contact.MobileNumber,
                        Website = string.Empty,
                        TelephoneNumber = string.Empty,
                        EmailAddress = contact.EmailAddress,
                        IdType = string.Empty,
                        IdNumber = personal.IdNumber,
                        BirthCertificateNumber = string.Empty,
                        PassportNumber = string.Empty,
                        DriversLicenceNumber = string.Empty,
                        IdsValidFromDate = new DateTime(9999,
                            12,
                            31),
                        IdsValidToDate = new DateTime(9999,
                            12,
                            31),
                        Username = "Portal Non Member User",
                        UserId = "0",
                        FileUploads = null,
                        RelationshipDto = null,
                        DependantDocumentDtos = null,
                    };

                if (isFirstRecord)
                {
                    beneficiaryMobileNumber = contact.MobileNumber;
                    beneficiaryIdNumber = beneficiaryPersonDto.IdNumber;

                    isFirstRecord = false;
                }

                beneficiaryPersonDtos.Add(beneficiaryPersonDto);
            }
            catch (Exception exception)
            {
                logger.LogError("Error with the following details has occurred: {Message}", exception.Message);
                throw new ApplicationException("An error occurred whilst creating beneficiary persons details.");
            }
        }

        beneficiaryPersonDtos.Add(CreateContributor());
        AddBeneficiariesBankDetailsToSession(httpContext, beneficiaryPersonDtos, beneficiaryBankDetailsRequestDtos);

        return new ResolvedBeneficiaryResponse
        {
            ClaimType = "POBS",
            BeneficiaryBusinessPartnerNumber = 0,
            BeneficiaryIdNumber = beneficiaryIdNumber,
            BeneficiaryMobileNumber = beneficiaryMobileNumber
        };
    }

    private DateTime ConvertStringToDateTime(string stringDateOfBirth)
    {
        try
        {
            const string format = "MM/dd/yyyy";
            return DateTime.ParseExact(stringDateOfBirth, format, CultureInfo.InvariantCulture);
        }
        catch (Exception exception)
        {
            logger.LogError("Error with the following details occurred: {Message}", exception.Message);
            throw new ApplicationException("Date not correctly formatted.");
        }
    }

    private static void AddBeneficiariesBankDetailsToSession(
        HttpContext httpContext,
        List<BeneficiaryPersonDto> beneficiaryPersonDtos,
        List<BeneficiaryBankDetailsRequestDto> beneficiaryBankDetailsRequestDtos)
    {
        string nonMemberClaimString = httpContext.Session.GetString(ClaimSessionVariables.NonMemberClaim);
        NonMemberClaimHeaderRequestDto nonMemberClaimHeaderRequestDto =
            JsonConvert.DeserializeObject<NonMemberClaimHeaderRequestDto>(nonMemberClaimString!);

        nonMemberClaimHeaderRequestDto.BeneficiaryPersonDtos = beneficiaryPersonDtos;
        nonMemberClaimHeaderRequestDto.BeneficiaryBankDetailsRequestDtos = beneficiaryBankDetailsRequestDtos;

        string nonMemberClaimHeaderString = JsonConvert.SerializeObject(nonMemberClaimHeaderRequestDto);
        httpContext.Session.SetString(ClaimSessionVariables.NonMemberClaim, nonMemberClaimHeaderString);
    }

    private static bool HasMaskedProperties(object personalObject)
    {
        if (personalObject == null) return false;

        PropertyInfo[] propertiesInfo = personalObject
            .GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance);

        return propertiesInfo
            .Select(propertyInfo => propertyInfo.GetValue(personalObject)?.ToString())
            .Any(value => value != null && value.Contains('*'));
    }

    private BeneficiaryPersonDto CreateBeneficiary(SubmissionData submissionData)
    {
        ISession session = httpContextAccessor.HttpContext!.Session;
        string principalMemberString = session.GetString(ClaimSessionVariables.PrincipalMember);

        FindPrincipalMemberResponseDto findPrincipalMemberResponseDto =
            JsonConvert.DeserializeObject<FindPrincipalMemberResponseDto>(principalMemberString!);

        PrincipalMemberDetailsDto principalMemberDetailsDto = findPrincipalMemberResponseDto.PrincipalMemberDetails;

        return new BeneficiaryPersonDto
        {
            SsnNumber = principalMemberDetailsDto.SsnNumber,
            BusinessPartnerNumber = principalMemberDetailsDto.BpNumber,
            EmployerBusinessPartnerNumber = 0,
            Title = principalMemberDetailsDto.Title + "",
            FirstName = principalMemberDetailsDto.FirstName,
            Surname = principalMemberDetailsDto.Surname,
            OtherName = principalMemberDetailsDto.OtherNames + string.Empty,
            Sex = principalMemberDetailsDto.Sex,
            CreationSource = "Portal",
            BirthDate = principalMemberDetailsDto.BirthDate,
            DeathDate = new DateTime(9999, 12, 31),
            MaritalStatusCode = principalMemberDetailsDto.MaritalStatusCode,
            NationalityCode = principalMemberDetailsDto.NationalityCode + string.Empty,
            CitizenshipCode = principalMemberDetailsDto.CitizenshipCode + string.Empty,
            BirthDateComment = string.Empty,
            EmploymentDateComment = string.Empty,
            TypeOfPerson = "BENEFICIARY",
            FromDate = new DateTime(9999, 12, 31),
            ToDate = new DateTime(9999, 12, 31),
            AddressValidFromDate = new DateTime(9999, 12, 31),
            AddressValidToDate = new DateTime(9999, 12, 31),
            EmploymentType = "0",
            WorksNumber = string.Empty,
            Ministry = string.Empty,
            Occupation = string.Empty,
            NatureOfEmployment = "0",
            StatusOfEmployment = "0",
            Suffix = string.Empty,
            SalaryOnCommencement = 0,
            WorkStation = string.Empty,
            Address1 = submissionData.Contact.Address1,
            Address2 = submissionData.Contact.Address2,
            Address3 = submissionData.Contact.Address3,
            Address4 = string.Empty,
            TownCode = GetCode(submissionData.Contact.TownCode),
            RegionCode = "0",
            CountryCode = GetCode(submissionData.Contact.CountryCode),
            PostalAddress1 = string.Empty,
            PostalAddress2 = string.Empty,
            PostalAddress3 = string.Empty,
            PostalAddress4 = string.Empty,
            PostalTownCode = "0",
            PostalRegionCode = string.Empty,
            PostalCountryCode = "ZWE",
            ZoneCode = string.Empty,
            MobilePhone = submissionData.Contact.MobileNumber,
            Website = string.Empty,
            TelephoneNumber = string.Empty,
            EmailAddress = submissionData.Contact.EmailAddress,
            IdType = string.Empty,
            CalculationReference = 0,
            IdNumber = principalMemberDetailsDto.IdNumber,
            BirthCertificateNumber = string.Empty,
            PassportNumber = string.Empty,
            DriversLicenceNumber = string.Empty,
            IdsValidFromDate = new DateTime(9999, 12, 31),
            IdsValidToDate = new DateTime(9999, 12, 31),
            Username = "Portal Non Member User",
            UserId = "0",
            FileUploads = null,
            RelationshipDto = null,
            RelationshipTypeCode = GetCode(submissionData.Personal.RelationshipType),
            DependantDocumentDtos = null,
        };
    }

    private BeneficiaryPersonDto CreateContributor()
    {
        ISession session = httpContextAccessor.HttpContext!.Session;
        string principalMemberString = session.GetString(ClaimSessionVariables.PrincipalMember);

        FindPrincipalMemberResponseDto findPrincipalMemberResponseDto =
            JsonConvert.DeserializeObject<FindPrincipalMemberResponseDto>(principalMemberString!);

        PrincipalMemberDetailsDto principalMemberDetailsDto = findPrincipalMemberResponseDto.PrincipalMemberDetails;

        string claimReason = session.GetString(ClaimSessionVariables.ClaimReason);
        bool isNonDeathClaimReason = !claimReason!.Equals(nameof(ClaimReasonType.Death));

        return new BeneficiaryPersonDto
        {
            SsnNumber = principalMemberDetailsDto.SsnNumber,
            BusinessPartnerNumber = principalMemberDetailsDto.BpNumber,
            EmployerBusinessPartnerNumber = 0,
            Title = principalMemberDetailsDto.Title + "",
            FirstName = principalMemberDetailsDto.FirstName,
            Surname = principalMemberDetailsDto.Surname,
            OtherName = principalMemberDetailsDto.OtherNames + string.Empty,
            Sex = principalMemberDetailsDto.Sex,
            CreationSource = "Portal",
            BirthDate = principalMemberDetailsDto.BirthDate,
            DeathDate = new DateTime(9999, 12, 31),
            MaritalStatusCode = principalMemberDetailsDto.MaritalStatusCode,
            NationalityCode = principalMemberDetailsDto.NationalityCode + string.Empty,
            CitizenshipCode = principalMemberDetailsDto.CitizenshipCode + string.Empty,
            BirthDateComment = string.Empty,
            EmploymentDateComment = string.Empty,
            TypeOfPerson = "CONTRIBUTOR",
            FromDate = new DateTime(9999, 12, 31),
            ToDate = new DateTime(9999, 12, 31),
            AddressValidFromDate = new DateTime(9999, 12, 31),
            AddressValidToDate = new DateTime(9999, 12, 31),
            EmploymentType = "0",
            WorksNumber = string.Empty,
            Ministry = string.Empty,
            Occupation = string.Empty,
            NatureOfEmployment = "0",
            StatusOfEmployment = "0",
            Suffix = string.Empty,
            SalaryOnCommencement = 0,
            WorkStation = string.Empty,
            Address1 = string.Empty,
            Address2 = string.Empty,
            Address3 = string.Empty,
            Address4 = string.Empty,
            TownCode = "0",
            RegionCode = "0",
            CountryCode = "ZWE",
            PostalAddress1 = string.Empty,
            PostalAddress2 = string.Empty,
            PostalAddress3 = string.Empty,
            PostalAddress4 = string.Empty,
            PostalTownCode = "0",
            PostalRegionCode = string.Empty,
            PostalCountryCode = "ZWE",
            ZoneCode = string.Empty,
            MobilePhone = string.Empty,
            Website = string.Empty,
            TelephoneNumber = string.Empty,
            EmailAddress = string.Empty,
            IdType = string.Empty,
            CalculationReference = 0,
            IdNumber = principalMemberDetailsDto.IdNumber,
            BirthCertificateNumber = string.Empty,
            PassportNumber = string.Empty,
            DriversLicenceNumber = string.Empty,
            IdsValidFromDate = new DateTime(9999, 12, 31),
            IdsValidToDate = new DateTime(9999, 12, 31),
            Username = "Portal Non Member User",
            UserId = "0",
            FileUploads = null,
            RelationshipDto = null,
            RelationshipTypeCode = "SLF",
            DependantDocumentDtos = null,
        };
    }

    private static string GetCode(string propertyValue)
    {
        const string pattern = @"\((.*?)\)";

        Match match = Regex.Match(propertyValue, pattern);
        if (match.Success)
        {
            propertyValue = match.Groups[1].Value;
        }
        return propertyValue;
    }
}
