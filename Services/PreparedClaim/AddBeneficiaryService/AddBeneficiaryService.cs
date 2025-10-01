using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Portal.Services.Beneficiaries.Dtos;
using Portal.Services.Benefits.Dtos;
using Portal.Services.EventTypes.FindEventTypesService;
using Portal.Services.PreparedClaim.Dtos;
using Portal.Services.Relationships.GetRelationshipDescriptionService;

namespace Portal.Services.PreparedClaim.AddBeneficiaryService
{
    public class AddBeneficiaryService : IAddBeneficiaryService
    {
        private readonly IFindEventTypesService _findEventTypesService;
        private readonly IGetRelationshipDescriptionService _getRelationshipDescriptionService;

        public AddBeneficiaryService(
            IFindEventTypesService findEventTypesService,
            IGetRelationshipDescriptionService getRelationshipDescriptionService)
        {
            _findEventTypesService = findEventTypesService;
            _getRelationshipDescriptionService = getRelationshipDescriptionService;
        }

        public string AddBeneficiary(string accessToken, string preparedClaim, BenefitRequestDto benefitRequestDto,
            List<BenefitDto> benefitDtos)
        {
            IEnumerable<SelectListItem> findEventTypes = _findEventTypesService.FindEventTypes(accessToken);
            PreparedClaimDto preparedClaimDto = JsonConvert.DeserializeObject<PreparedClaimDto>(preparedClaim);

            string selectedEventType = findEventTypes
                .FirstOrDefault(eventType => eventType.Value == benefitRequestDto.CauseOfClaim)?.Text;

            BeneficiaryDto localBeneficiaryDto = preparedClaimDto.FindPrincipalMemberResponseDto.Beneficiaries
                .Find(beneficiaryDto => beneficiaryDto.DependentBpNumber == benefitRequestDto.BeneficiaryBP);

            string relationshipDescription =
                _getRelationshipDescriptionService.GetRelationshipDescription(accessToken,
                    localBeneficiaryDto.RelationshipTypeCode);

            preparedClaimDto.BeneficiaryDto = localBeneficiaryDto;
            preparedClaimDto.CauseOfClaimDescription = selectedEventType;
            preparedClaimDto.DateOfEvent = benefitRequestDto.DateOfEvent;
            preparedClaimDto.CauseOfClaim = benefitRequestDto.CauseOfClaim;
            preparedClaimDto.BeneficiaryDto.RelationshipTypeDescription = relationshipDescription;

            preparedClaimDto.BenefitDtos = benefitDtos
                .FindAll(benefitDto => benefitDto.StatusCode.Equals(StatusCodes.Status200OK));

            return JsonConvert.SerializeObject(preparedClaimDto);
        }
    }
}