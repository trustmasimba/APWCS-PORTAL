namespace Portal.Accidents.Dtos
{
    public class LateSubmissionAmountResponseDto
    {
        public int NumberOfDaysAfterAccident { get; set; }
        public decimal LateSubmissionPenaltyAmount { get; set; }
    }
}