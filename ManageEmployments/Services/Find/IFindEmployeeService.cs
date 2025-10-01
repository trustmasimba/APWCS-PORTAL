using Portal.ManageEmployments.Dto;
using Portal.ManageEmployments.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ManageEmployments.Services.Find
{
    public interface IFindEmployeeService
    {
       Task<FindPersonBasicDetailsResponseDto> GetEmployeeDetailsAsync(string criteria, string searchvalue);
       Task<PersonIDAddress> GetPersonIDAddressAsync(string id);
       Task<PersonIDAddress> GetEmployeePhoneNumberAsync(string criteria, string searchValue);
       //Task<bool> HasEmploymentConflictsAsync(long MyBusinessPartnerNumber, long MyEmployerBusinessPartnerNumber,
       //                                                      int MyEmploymentCount, DateTime FromDate, DateTime ToDate);
    }
}
