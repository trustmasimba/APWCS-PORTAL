using Portal.Notifications.Dtos;
using System.Threading.Tasks;

namespace Portal.Notifications.Services.Save
{
    public interface ISaveNotificationService
    {
        Task<bool> SaveAsync(SaveNotificationRequestDto saveNotificationRequestDto);
    }
}
