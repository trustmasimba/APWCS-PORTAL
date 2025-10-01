using System.IdentityModel.Tokens.Jwt;
using System.Linq;

namespace Portal.EmployeeSignIn.Services.Find
{
    public class GetLoggedOnMemberUserService : IGetLoggedOnMemberUserService
    {
        public string Setting(string token, string key)
        {
            if (token != null)
            {
                var stream = token;
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(stream);
                var tokenStr = handler.ReadToken(stream) as JwtSecurityToken;
                var ssnNumber = tokenStr.Claims.First(claim => claim.Type == "ssnNumber").Value;
                return tokenStr.Claims.First(claim => claim.Type == key).Value;
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
