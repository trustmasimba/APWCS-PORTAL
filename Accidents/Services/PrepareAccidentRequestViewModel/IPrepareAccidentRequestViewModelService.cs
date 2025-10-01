using Portal.Accidents.ViewModels;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Accidents.Services.PrepareAccidentRequestViewModel
{
    public interface IPrepareAccidentRequestViewModelService
    {
        AccidentRequestViewModel prepareAccidentRequestViewModel(string accessToken,  EmployeePrincipalMemberDto employeePrincipalMemberDto);
    }
}