// using Newtonsoft.Json;
// using Portal.Services.Beneficiaries.Dtos;
// using Portal.Services.PreparedClaim.Dtos;
//
// namespace Portal.Services.PreparedClaim.AddBenefitsService
// {
//     public class AddBenefitsService : IAddBenefitsService
//     {
//         public BeneficiaryDto FindBeneficiary(string preparedClaim)
//         {
//             PreparedClaimDto preparedClaimDto = JsonConvert.DeserializeObject<PreparedClaimDto>(preparedClaim);
//
//             preparedClaimDto.BeneficiaryDto = beneficiaryDto;
//             preparedClaimDto.DateOfEvent = benefitRequestDto.DateOfEvent;
//             preparedClaimDto.CauseOfClaim = benefitRequestDto.CauseOfClaim;
//
//             return JsonConvert.SerializeObject(preparedClaimDto);
//         }
//     }
// }

