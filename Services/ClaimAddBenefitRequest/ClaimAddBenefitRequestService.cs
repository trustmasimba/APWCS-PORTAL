using Newtonsoft.Json;
using Portal.Services.Benefits.Dtos;
using Portal.Services.EventTypes.FindEventTypesService;
using Portal.Services.EventTypes.GetEventTypeDescriptionService;
using Portal.Services.PreparedClaim.Dtos;

namespace Portal.Services.ClaimAddBenefitRequest
{
    public class ClaimAddBenefitRequestService : IClaimAddBenefitRequestService
    {
        private readonly IFindEventTypesService _findEventTypesService;
        private readonly IGetEventTypeDescriptionService _getEventTypeDescriptionService;

        public ClaimAddBenefitRequestService(
            IFindEventTypesService findEventTypesService,
            IGetEventTypeDescriptionService getEventTypeDescriptionService)
        {
            _findEventTypesService = findEventTypesService;
            _getEventTypeDescriptionService = getEventTypeDescriptionService;
        }

        public string AddBenefitRequest(string preparedClaim, BenefitRequestDto benefitRequestDto)
        {
            PreparedClaimDto preparedClaimDto = JsonConvert.DeserializeObject<PreparedClaimDto>(preparedClaim);
            _findEventTypesService.FindEventTypes("");

            preparedClaimDto.DateOfEvent = benefitRequestDto.DateOfEvent;
            preparedClaimDto.CauseOfClaim = benefitRequestDto.CauseOfClaim;
            preparedClaimDto.CauseOfClaimDescription = null;

            return JsonConvert.SerializeObject(preparedClaimDto);
        }
    }
}