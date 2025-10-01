using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.PreparedClaim.AddPrincipalMemberService
{
    public interface IAddPrincipalMemberService
    {
        string AddPrincipalMember(FindPrincipalMemberResponseDto findPrincipalMemberResponseDto);
    }
}