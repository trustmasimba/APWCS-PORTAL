using System.Collections.Generic;
using Portal.Services.Employments.Dtos;

namespace Portal.Services.Employments.FindAllEmployments
{
    public interface IFindAllEmploymentsService
    {
        List<EmploymentDto> FindAllEmployments(string ssnNumber);
    }
}