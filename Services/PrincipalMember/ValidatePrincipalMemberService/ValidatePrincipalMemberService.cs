using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.PrincipalMember.ValidatePrincipalMemberService
{
    public class ValidatePrincipalMemberService : IValidatePrincipalMemberService
    {
        public bool IsRelatedToPrincipalMember(string accessToken,
            FindPrincipalMemberResponseDto findPrincipalMemberResponseDto)
        {
            if (accessToken == null)
            {
                return true;
            }
            
            JwtSecurityTokenHandler jwtSecurityTokenHandler = new();
            JwtSecurityToken jwtSecurityToken = jwtSecurityTokenHandler.ReadJwtToken(accessToken);
            
            long businessPartnerNumber =
                long.Parse(jwtSecurityToken.Claims.First(claim => claim.Type == "businessPartnerNumber").Value);

            bool isRelatedToPrincipalMember = findPrincipalMemberResponseDto.Beneficiaries
                .Select(beneficiary => beneficiary.DependentBpNumber)
                .Any(bpNumber => bpNumber == businessPartnerNumber);

            return isRelatedToPrincipalMember;
        }
    }
}