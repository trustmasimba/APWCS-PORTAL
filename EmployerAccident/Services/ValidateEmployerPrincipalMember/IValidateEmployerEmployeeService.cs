using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Portal.Areas.Identity.Data;
using Portal.EmployerAccident.Dtos;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.EmployerAccident.Services.ValidateEmployerPrincipalMember
{
    public interface IValidateEmployerEmployeeService
    {
        Task<RelatedToEmployerDto> ValidateEmployerEmployee(FindPrincipalMemberResponseDto principalMemberResponseDto);
    }
}