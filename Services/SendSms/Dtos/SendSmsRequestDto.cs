using System.Text.Json.Serialization;

namespace Portal.Services.SendSms.Dtos;

public class SendSmsRequestDto
{
    public string Username { get; set; }
    public string SmsMessage { get; set; }
    public string BatchNumber { get; set; }
    public string MessageSource { get; set; }
    public string MessageProcess { get; set; }
    public string SendingOutTime { get; set; }
    public long BusinessPartnerNumber { get; set; }

    [JsonPropertyName("destinationMobileNumber")]
    public string DestinationMobileNumber { get; set; }
}