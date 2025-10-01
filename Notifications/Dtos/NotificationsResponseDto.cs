using Portal.Models;
using System.Collections.Generic;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Notifications.Dtos
{
    public class NotificationsResponseDto : ResponseDto
    {
        public List<NotificationDto> NotificationDtos { get; set; }
    }
}
