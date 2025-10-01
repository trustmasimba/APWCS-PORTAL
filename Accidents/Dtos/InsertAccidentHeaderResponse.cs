namespace Portal.Accidents.Dtos
{
    public class InsertAccidentHeaderResponse
    {
        public string AccidentGUID { get; set; }
        public string ClaimNumber { get; set; }
        public string PensionNumber { get; set; }
        public string AccidentStatus { get; set; }
        public string ClaimStatus { get; set; }
        public string RowsAffected { get; set; }
        public string ErrorNumber { get; set; }
        public string ErrorMessage { get; set; }
    }
}