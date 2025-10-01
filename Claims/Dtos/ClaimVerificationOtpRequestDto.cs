using System;

namespace Portal.Claims.Dtos;

public class ClaimVerificationOtpRequestDto
{
    public string ClaimType { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string OneTimePassword { get; set; }
    public string ClaimantIdNumber { get; set; }
    public long ContributorBpNumber { get; set; }
}