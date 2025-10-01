using Portal.ManageEmployments.Dto;
using Portal.ManageEmployments.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ManageEmployments.Services.Find
{
    public interface IFindEmploymentsService
    {
        Task<EmploymentsDto> GetEmploymentsAsync(long personBusinessPartnerNumber, long employerBusinessPartnerNumber);
        Task<Employment> GetEmploymentByIdAsync(string employmentId);
        Task<bool> HasOpenEmploymentAsync(HasOpenEmploymentRequestDto hasOpenEmploymentRequestDto); 
        //long bpNumber, string employerBpNumber, Int32 employmentSeq, DateTime startDate, DateTime? endDate);
        Task<IsEmployedResponseDto> IsEmployedAsync(string ssnNumber, string ssrNumber);
       
    }
}
