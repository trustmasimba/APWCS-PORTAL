namespace Portal.EmployeeSignIn.Dto
{
    public class LoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string ClientId { get; set; }
        public string GrantType { get; set; }
        public string MachineName { get; set; }
        public string ClientSecret { get; set; }
    }
}