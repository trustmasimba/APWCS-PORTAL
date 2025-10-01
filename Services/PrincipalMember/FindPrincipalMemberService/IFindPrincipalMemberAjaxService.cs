using System.Threading.Tasks;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.PrincipalMember.FindPrincipalMemberService
{
    public interface IFindPrincipalMemberAjaxService
    {
        Task<FindPrincipalMemberResponseDto> FindPrincipalMember(string idNumber, string accessToken);
    }
}