using System.Collections.Generic;
using Portal.Services.EventTypes.Dtos;

namespace Portal.Services.EventTypes.GetEventTypeDescriptionService
{
    public class GetEventTypeDescriptionService : IGetEventTypeDescriptionService
    {
        public string GetEventTypeDescription(string eventTypeCode, List<EventTypeDto> eventTypeDtos)
        {
            return eventTypeDtos.Find(eventTypeDto => eventTypeDto.TypeOfEventCode.Equals(eventTypeCode))
                ?.TypeOfEventDescription;
        }
    }
}