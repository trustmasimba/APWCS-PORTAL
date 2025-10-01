using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.PrincipalMember.FindPrincipalMemberService
{
    public interface IFindPrincipalMemberService
    {
        FindPrincipalMemberResponseDto FindPrincipalMember(string idNumber, string accessToken);
    }
}