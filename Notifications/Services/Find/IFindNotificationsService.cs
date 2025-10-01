using Portal.Notifications.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portal.Notifications.Services.Find
{
    public interface IFindNotificationsService
    {
        Task<List<NotificationDto>> GetUserNotificationsAsync(GetUserNotificationsRequestDto getUserNotificationsRequest);
        Task<Notification> GetNotification(string notificationId);
    }
}
