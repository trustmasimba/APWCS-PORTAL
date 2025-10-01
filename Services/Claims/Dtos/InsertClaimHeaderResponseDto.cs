namespace Portal.Services.Claims.Dtos
{
    public class InsertClaimHeaderResponseDto
    {
        public string ClaimGuid { get; set; }

        public long PayeeSequence { get; set; }

        public long InterestPeriod { get; set; }

        public string PensionNumber { get; set; }

        public decimal PayableAmount { get; set; }

        public decimal InterestAmount { get; set; }

        public decimal TotalContributed { get; set; }

        public long CalculationReference { get; set; }

        public decimal InterestPercentage { get; set; }
    }
}