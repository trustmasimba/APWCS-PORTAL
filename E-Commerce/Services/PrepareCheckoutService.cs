using System.IO;
using System.Net;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.E_Commerce.Dtos;
using Portal.E_Commerce.Exceptions;

namespace Portal.E_Commerce.Services { 

public class PrepareCheckoutService : IPrepareCheckoutService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ECommerceApiSettings _eCommerceApiSettings;

    public PrepareCheckoutService(
        IHttpContextAccessor httpContextAccessor,
        IOptions<ECommerceApiSettings> eCommerceApiSettings)
    {
        _httpContextAccessor = httpContextAccessor;
        _eCommerceApiSettings = eCommerceApiSettings.Value;
    }
    
    public CheckoutResponseDto PrepareCheckout(PaymentRequestDto paymentRequestDto)
    {
        CheckoutResponseDto? checkoutResponseDto;
        
        string requestData = "amount=" + paymentRequestDto.TotalPaid +
                             "&currency=" + paymentRequestDto.Currency +
                             "&entityId=" + _eCommerceApiSettings.EntityId +
                             "&testMode=" + _eCommerceApiSettings.TestMode +
                             "&paymentType=" + _eCommerceApiSettings.PaymentType;
        
        const string checkoutUrl = "https://eu-test.oppwa.com/v1/checkouts";
        
        byte[] buffer = Encoding.ASCII.GetBytes(requestData);
        
        HttpWebRequest httpWebRequest = (HttpWebRequest) WebRequest.Create(checkoutUrl);
        
        httpWebRequest.Method = "POST";
        httpWebRequest.Headers["Authorization"] = "Bearer " + _eCommerceApiSettings.BearerToken;
        httpWebRequest.ContentType = "application/x-www-form-urlencoded";
        
        Stream requestStream = httpWebRequest.GetRequestStream();
        
        requestStream.Write(buffer, 0, buffer.Length);
        requestStream.Close();
        
        using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
        {
            Stream dataStream = httpWebResponse.GetResponseStream();
            StreamReader streamReader = new (dataStream);
            
            checkoutResponseDto = JsonConvert.DeserializeObject<CheckoutResponseDto>(streamReader.ReadToEnd());

            if (checkoutResponseDto is null)
            {
                throw new NullResponseReturnedException("E-Commerce platform returned null reference.");
            }

            checkoutResponseDto.ReturnUrl = paymentRequestDto.ReturnUrl;
            
            streamReader.Close();
            dataStream.Close();
        }

        string stringFiedPaymentRequestDto = JsonConvert.SerializeObject(paymentRequestDto);
        _httpContextAccessor.HttpContext.Session.SetString("paymentRequestDto", stringFiedPaymentRequestDto);
        
        return checkoutResponseDto;
    }
    }
}