using System.Collections.Generic;

namespace Portal.Services.SendEmails.Dtos;

public class SendEmailRequestDto
{
    public string? EmailBody { get; set; }
    public string? EmailSubject { get; set; }
    public string? RecipientName { get; set; }
    public List<string>? RecipientEmailAddresses { get; set; }
    public List<string>? CarbonCopyRecipientEmailAddresses { get; set; }
}
