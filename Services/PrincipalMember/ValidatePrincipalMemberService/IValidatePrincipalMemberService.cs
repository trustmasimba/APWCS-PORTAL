using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.PrincipalMember.ValidatePrincipalMemberService
{
    public interface IValidatePrincipalMemberService
    {
        bool IsRelatedToPrincipalMember(string accessToken,
            FindPrincipalMemberResponseDto findPrincipalMemberResponseDto);
    }
}