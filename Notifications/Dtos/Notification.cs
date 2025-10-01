using System;

namespace Portal.Notifications.Dtos
{
    public class Notification
    {
        public bool IsRead { get; set; }
        public string Subject { get; set; }
        public string Profile { get; set; }
        public string Message { get; set; }
        public string UpdatedBy { get; set; }
        public string CreatedBy { get; set; }
        public string VerifiedBy { get; set; }
        public int NotificationId { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateVerified { get; set; }
        public DateTime DateLastUpdated { get; set; }
        public string RecipientUserName { get; set; }
    }
}
