using Portal.EmployeeSignIn.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.EmployeeSignIn.Services
{
    public interface IMemberLoginService
    {
        Task<MemberLoginResponseDto> LoginAsync(string username, string password);
    }
}
