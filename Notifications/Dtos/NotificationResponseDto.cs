using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Notifications.Dtos
{
    public class NotificationResponseDto : ResponseDto
    {
        public Notification NotificationDto { get; set; }
    }
}
