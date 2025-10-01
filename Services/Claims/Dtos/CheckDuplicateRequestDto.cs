namespace Portal.Services.Claims.Dtos
{
    public class CheckDuplicateRequestDto
    {
        public string ClaimType { get; set; }
        public long ContributorBp { get; set; }
        public long BeneficiaryBpNumber { get; set; }
    }
}