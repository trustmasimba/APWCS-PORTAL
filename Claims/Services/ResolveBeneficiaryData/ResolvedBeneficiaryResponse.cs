using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Portal.Claims.Services.ResolveBeneficiaryData;

public class ResolvedBeneficiaryResponse
{
    public string ClaimType { get; set; }
    public string BeneficiaryIdNumber { get; set; }
    public string BeneficiaryMobileNumber { get; set; }
    public long BeneficiaryBusinessPartnerNumber { get; set; }
}

public class Root
{
    [JsonPropertyName("submissionData")]
    public List<SubmissionData> SubmissionData { get; set; }
}

public class SubmissionData
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("timestamp")]
    public string Timestamp { get; set; }

    [JsonPropertyName("personal")]
    public Personal Personal { get; set; }

    [JsonPropertyName("contact")]
    public Contact Contact { get; set; }

    [JsonPropertyName("bank")]
    public Bank Bank { get; set; }

    [JsonPropertyName("usdBank")]
    public UsdBank UsdBank { get; set; }
}

public class Personal
{
    public string NationalityCode { get; set; }
    public string IdNumber { get; set; }
    public string FirstName { get; set; }
    public string Title { get; set; }
    public string LastName { get; set; }
    public string RelationshipType { get; set; }
    public string CitizenshipCode { get; set; }
    public string DateOfBirth { get; set; }
    public string Gender { get; set; }
    public string MaritalStatusCode { get; set; }
}

public class Contact
{
    public string Address1 { get; set; }
    public string Address2 { get; set; }
    public string Address3 { get; set; }
    public string RegionCode { get; set; }
    public string CountryCode { get; set; }
    public string TownCode { get; set; }
    public string TelephoneNumber { get; set; }
    public string MobileNumber { get; set; }
    public string EmailAddress { get; set; }
}

public class Bank
{
    public string BankCode { get; set; }
    public string BranchCode { get; set; }
    public string AccountName { get; set; }
    public string AccountNumber { get; set; }
    public string Currency { get; set; }
}

public class UsdBank
{
    [JsonPropertyName("usdCurrency")]
    public string UsdCurrency { get; set; }

    [JsonPropertyName("usdBankCode")]
    public string UsdBankCode { get; set; }

    [JsonPropertyName("usdBranchCode")]
    public string UsdBranchCode { get; set; }

    [JsonPropertyName("usdAccountName")]
    public string UsdAccountName { get; set; }

    [JsonPropertyName("usdAccountNumber")]
    public string UsdAccountNumber { get; set; }
}
