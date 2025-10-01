namespace Portal.Notifications.Dtos
{
    public class GetUserNotificationsRequestDto
    {
        public string Profile { get; set; }
        public string RecipientUsername { get; set; }
    }
}
