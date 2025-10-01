using System;

namespace Portal.Claims.Dtos;

public class ClaimVerificationOtpResponseDto
{
    public string ClaimGuid { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string OneTimePassword { get; set; }
    public long ContributorBpNumber { get; set; }
}