using System.Threading.Tasks;
using Portal.E_Commerce.Dtos;

namespace Portal.E_Commerce.Services
{
    public interface ISavePaymentDetailsService
    {
        Task<PaymentResponseDto> SaveEmployerPaymentDetailsAsync(PaymentRequestDto paymentRequestDto);    
    }
}