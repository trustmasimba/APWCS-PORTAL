namespace Portal.Accidents.Dtos
{
    public class SubmitAccidentResponseDto
    {
        public int StatusCode { get; set; }
        public string ResponseMessage { get; set; }
        public InsertAccidentHeaderResponse InsertAccidentHeaderResponse { get; set; }
    }
}