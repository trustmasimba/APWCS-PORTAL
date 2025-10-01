namespace Portal.Notifications.Dtos
{
    public class SaveNotificationRequestDto
    {
        public bool IsRead { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string Profile { get; set; }
        public string CreatedBy { get; set; }
        public string RecipientUserName { get; set; }
    }
}
