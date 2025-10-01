using System.Threading.Tasks;
using Portal.RegisterEmployer.Models;

namespace Portal.RegisterEmployer.Services.ValidateMinimumWage
{
    public interface IValidateMinimumWageService
    {
        Task<ValidateMinimumWageResponseDto> ValidateMinimumWage(ValidateMinimumWageRequestDto validateMinimumWageRequestDto);
    }
}