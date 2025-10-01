namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class EmailSettingsResponse
    {
        public string SMTP { get; set; } = "smtp.office365.com";
        public string SenderEmail { get; set; } = "nssapayments@nssa.org.zw";
        public int PortNumber { get; set; } = 25;
        public string Password { get; set; } = "Chihambakwe2020";
    }
}