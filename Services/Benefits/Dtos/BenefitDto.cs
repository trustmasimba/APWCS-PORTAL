namespace Portal.Services.Benefits.Dtos
{
    public class BenefitDto
    {
        public string Formula { get; set; }
        public int StatusCode { get; set; }
        public long BeneficiaryBP { get; set; }
        public string BenefitCode { get; set; }
        public string Relationship { get; set; }
        public decimal PensionAmount { get; set; }
        public long PrincipalMemberBP { get; set; }
        public string BenefitCodeDescription { get; set; }
    }
}