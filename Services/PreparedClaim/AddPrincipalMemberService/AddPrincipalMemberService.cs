using Newtonsoft.Json;
using Portal.Services.PreparedClaim.Dtos;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.PreparedClaim.AddPrincipalMemberService
{
    public class AddPrincipalMemberService : IAddPrincipalMemberService
    {
        public string AddPrincipalMember(FindPrincipalMemberResponseDto findPrincipalMemberResponseDto)
        {
            return JsonConvert.SerializeObject(new PreparedClaimDto
            {
                FindPrincipalMemberResponseDto = findPrincipalMemberResponseDto
            });
        }
    }
}