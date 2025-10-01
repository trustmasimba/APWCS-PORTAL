namespace Portal.Areas.Identity.Pages.Account.Dtos
{
    public class SendEmailRequestDto
    {
        public string Subject { get; set; }
        public string EmailBody { get; set; }
        public string RecipientName { get; set; }
        public string EmailAddress { get; set; }
    }
}