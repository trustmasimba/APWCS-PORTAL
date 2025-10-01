using System.Collections.Generic;
using Portal.Services.EventTypes.Dtos;

namespace Portal.Services.EventTypes.GetEventTypeDescriptionService
{
    public interface IGetEventTypeDescriptionService
    {
        string GetEventTypeDescription(string eventTypeCode, List<EventTypeDto> eventTypeDtos);
    }
}