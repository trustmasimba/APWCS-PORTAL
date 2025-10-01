namespace Portal.Staff.StaffAuthentication.Dtos
{
    public class ApiErrorResponseDto
    {

        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } // e.g. "EmailSent"
        public string ResponseBody { get; set; } // e.g. "An activation link has been successfully sent..."


    }
}