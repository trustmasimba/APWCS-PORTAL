using System.Collections.Generic;
using Portal.Services.NaturesOfEmployment.Dtos;

namespace Portal.Services.NaturesOfEmployment.FindNatureOfEmploymentService
{
    public interface IFindNatureOfEmploymentService
    {
        List<NatureOfEmployment> FindNatureOfEmployment(string accessToken);
    }
}