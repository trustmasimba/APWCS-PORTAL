using Portal.Notifications.Dtos;
using System.Threading.Tasks;

namespace Portal.Notifications.Services.Update
{
    public interface IUpdateNotificationReadStatusService
    {
        Task<bool> SaveAsync(UpdateReadStatusRequestDto updateReadStatusRequest);
    }
}
