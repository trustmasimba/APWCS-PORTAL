using Portal.Staff.EmployeeListing.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Staff.EmployeeListing.Services.Find
{
    public interface IFindEmployeesService
    {
        Task<List<EmployeeDto>> GetEmployeesAsync(GetActiveEmployeesRequestDto req);
    }
}
