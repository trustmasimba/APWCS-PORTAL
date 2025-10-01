using System.Threading.Tasks;
using Portal.E_Commerce.Dtos;

namespace Portal.E_Commerce.Services { 

public interface ICheckPaymentStatusService
{
    Task<PaymentStatusResponseDto> CheckPaymentStatus(string id);
    }
}