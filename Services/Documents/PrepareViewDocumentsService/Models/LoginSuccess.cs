namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class LoginSuccess
    {
        public string access_token { get; set; }
        public string expires_in { get; set; }
        public string token_type { get; set; }
        public string refresh_token { get; set; }
        public string scope { get; set; }
    }
}