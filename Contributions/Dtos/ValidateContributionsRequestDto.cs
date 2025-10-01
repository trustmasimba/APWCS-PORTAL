namespace Portal.Contributions.Dtos
{
    public class ValidateContributionsRequestDto
    {
        public string SsrNumber { get; set; }
        public string Currency { get; set; }
        public int DeclaredNumberOfEmployees { get; set; }
        public decimal MaximumInsurableEarnings { get; set; }
        public decimal DeclaredInsurableEarnings { get; set; }
        public string Period { get; set; }
    }
}