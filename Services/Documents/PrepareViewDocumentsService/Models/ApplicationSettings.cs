namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class ApplicationSettings
    {
        public int SessionTimeout { get; set; }
        public string StaffApiUrl { get; set; }
        public string DriveLetter { get; set; }
        public string MemberApiUrl { get; set; }
        public string EmployerApiUrl { get; set; }
        public string WifiAccessApiUrl { get; set; }
        public string NotificationApiUrl { get; set; }
        public int SessionExpirationWarning { get; set; }
        public string AuthorizationServerUrl { get; set; }
        
        public string AuthorizationServerUrlStaff { get; set; }
    }
}