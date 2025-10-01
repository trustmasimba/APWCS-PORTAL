using System;

namespace Portal.Services.Claims.Dtos;

public class ClaimDuplicate
{   
    public string? ClaimType { get; set; }
    public string? SchemeType { get; set; }
    public DateTime DateCaptured { get; set; }
    public string? ReasonForClaim { get; set; }
    public string? ClaimStatusCode { get; set; }
    public long ContributorBpNumber { get; set; }
    public long CalculationReference { get; set; }
    public string? ContributorIdNumber { get; set; }
}