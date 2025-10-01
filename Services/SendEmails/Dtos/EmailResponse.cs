using System;

namespace Portal.Services.SendEmails.Dtos;

public class EmailResponse
{
    public DateTime ToDate { get; set; }
    public string UpdatedBy { get; set; }
    public DateTime FromDate { get; set; }
    public string CapturedBy { get; set; }
    public bool ActiveStatus { get; set; }
    public string EmailAddress { get; set; }
    public DateTime DateUpdated { get; set; }
    public DateTime DateCaptured { get; set; }
}