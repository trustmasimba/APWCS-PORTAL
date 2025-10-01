namespace Portal.Services.SendSms.Dtos;

public class SavedOtpResponse
{
    public string Otp { get; set; }
    public string Message { get; set; }
    public string PhoneNumber { get; set; }
}