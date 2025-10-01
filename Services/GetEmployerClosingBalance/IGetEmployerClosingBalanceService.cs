using System.Threading.Tasks;
using Portal.Services.GetEmployerClosingBalance.Dtos;

namespace Portal.Services.GetEmployerClosingBalance
{
    public interface IGetEmployerClosingBalanceService
    {
        Task<EmployerClosingBalanceResponseDto> GetEmployerClosingBalance(
            EmployerClosingBalanceRequestDto employerClosingBalanceRequestDto);
    }
}