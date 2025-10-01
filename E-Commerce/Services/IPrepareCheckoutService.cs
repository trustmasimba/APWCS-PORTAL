using Portal.E_Commerce.Dtos;

namespace Portal.E_Commerce.Services { 

public interface IPrepareCheckoutService
{
    CheckoutResponseDto PrepareCheckout(PaymentRequestDto paymentRequestDto);
    }
}