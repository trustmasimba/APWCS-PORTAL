namespace Portal.Claims.Dtos
{
    public class ValidateNonMemberClaimRequestDto
    {
        public string ClaimType { get; set; }
        public string PayeeIdNumber { get; set; }
        public string ContributorIdNumber { get; set; }
    }
}