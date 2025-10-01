namespace Portal.Staff.StaffAuthentication.Dtos
{
    public class StaffVerificationRequestDto
    {
        public string Username { get; set; }
        public string Otp { get; set; }
    }
}