using Portal.Contributions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Contributions.Dtos;

namespace Portal.Contributions.Services.Find
{
    public interface IFindPeriodDeclarationService
    {
        Task<DeclarationValidationResponse> ValidatePeriodDeclarationAsync(
            string period,
            string ssrNumber,
            int declaredNumberOfEmployees,
            decimal declaredInsurableEarnings);

        Task<DeclarationValidationResponse> ValidateContributionsMaximumInsurableEarningAsync(
            ValidateContributionsRequestDto validateContributionsRequestDt);
        
        Task<PeriodDeclarationResponseDto> GetPeriodDeclarationsAsync(string ssrNumber, string currency, DateTime period);
    }
}


// using Portal.Contributions.Models;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Portal.Contributions.Dtos;
//
// namespace Portal.Contributions.Services.Find
// {
//     public interface IFindPeriodDeclarationService
//     {
//         Task<PeriodDeclarationResponseDto> GetPeriodDeclarationsAsync(string SsrNumber, DateTime periodStartDate);
//         Task<DeclarationValidationResponse> ValidatePeriodDeclarationAsync(string ssrNumber,
//                                                                    int declaredNumberOfEmployees,
//                                                                    decimal DeclaredInsurableEarnings,
//                                                                    string Period);
//
//         Task<DeclarationValidationResponse> ValidateContributionsMaximumInsurableEarningAsync(ValidateContributionsRequestDto validateContributionsRequestDt);
//     }
// }
