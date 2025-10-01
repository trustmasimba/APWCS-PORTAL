namespace Portal.Staff.StaffAuthentication.Dtos
{
    public class StaffLoginResponseDto
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public string ResponseBody { get; set; }
    }
}
