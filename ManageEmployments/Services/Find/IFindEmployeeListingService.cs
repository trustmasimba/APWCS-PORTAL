using Portal.ManageEmployments.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ManageEmployments.Services.Find
{
    public interface IFindEmployeeListingService
    {
        Task<FormerEmployeesDto> GetFormerEmployeesAsync(long employerBusinessPartnerNumber, string columnIndex,
                                                     string sortDirection, string searchValue);

        Task<CurrentEmployeesDto> GetCurrentEmployeesAsync(long employerBusinessPartnerNumber, string columnIndex,
                                                     string sortDirection, string searchValue);
    }
}
