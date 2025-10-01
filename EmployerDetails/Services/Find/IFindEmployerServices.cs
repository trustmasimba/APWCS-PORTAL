using Portal.EmployerDetails.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portal.EmployerDetails.Services.Find
{
    public interface IFindEmployerServices
    {
        Task<CurrentEmployer> GetCurrentEmployerDetails(string ssrNumber);
        CurrentEmployer GetCurrentEmployerDetails2(string ssrNumber);
        Task<long> GetCurrentEmployerBusinessPartnerNumber(string ssrNumber);
        Task<UpdateEmployerViewModel> GetCurrentEmployerDetailsForUpdate(string ssrNumber);
        Task<List<EmployerRegistrationDocument>> GetDocuments(long bpNumber);
        Task<bool> IsRegistrationDateAfterNLEDate(long BPNumber, DateTime ValueDate);
    }
}
