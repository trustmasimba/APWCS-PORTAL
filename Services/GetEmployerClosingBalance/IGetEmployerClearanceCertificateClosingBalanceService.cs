using System.Threading.Tasks;
using Portal.Services.GetEmployerClosingBalance.Dtos;

namespace Portal.Services.GetEmployerClearanceCertificateClosingBalance
{
    public interface IGetEmployerClearanceCertificateClosingBalanceService
    {
        Task<EmployerClearanceCertificateClosingBalanceResponseDto> GetEmployerClearanceCertificateClosingBalance(
            EmployerClearanceCertificateClosingBalanceRequestDto employerClearanceCertificateClosingBalanceRequestDto);
    }
}