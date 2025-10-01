using Portal.EmploymentsConfirmation.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portal.EmploymentsConfirmation.Services
{
    public interface IEmploymentsConfirmationServices
    {
        Task<List<EmploymentsConfirmationDto>> GetPendingEmploymentsConfirmationBySSRNumberAsync(string ssrNumber);
        Task<EmploymentsConfirmationResult> UpdateEmploymentsConfirmationAsync(EmploymentsConfirmationModel model);

        // New method signature with reference number support
        Task<EmploymentsConfirmationResult> DeclineEmploymentConfirmationAsync(long? referenceNumber, string memberIdNumber, string nameOfEmployer, DateTime fromDate, string ssrNumber, string userName);
    }
}