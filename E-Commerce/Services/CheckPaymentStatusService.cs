using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.E_Commerce.Dtos;
using Portal.E_Commerce.Exceptions;

namespace Portal.E_Commerce.Services { 

public class CheckPaymentStatusService : ICheckPaymentStatusService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ECommerceApiSettings _eCommerceApiSettings;
    private readonly ILogger<CheckPaymentStatusService> _logger;
    private readonly ISavePaymentDetailsService _savePaymentDetailsService;

    public CheckPaymentStatusService(
        IHttpContextAccessor httpContextAccessor, 
        ILogger<CheckPaymentStatusService> logger,
        IOptions<ECommerceApiSettings> eCommerceApiSettings, 
        ISavePaymentDetailsService savePaymentDetailsService)
    {
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
        _eCommerceApiSettings = eCommerceApiSettings.Value;
        _savePaymentDetailsService = savePaymentDetailsService;
    }

    public async Task<PaymentStatusResponseDto> CheckPaymentStatus(string checkoutId)
    {
        _logger.LogInformation("Now in CheckPaymentStatus() in the CheckPaymentStatusService");
        PaymentStatusResponseDto? paymentStatusResponseDto;
        
        string data = "entityId=" + _eCommerceApiSettings.EntityId;
        string url = "https://eu-test.oppwa.com/v1/checkouts/" + checkoutId + "/payment?" + data;
        _logger.LogInformation("Checking status for payment with checkout ID " + checkoutId);
        
        HttpWebRequest httpWebRequest = (HttpWebRequest) WebRequest.Create(url);
        
        httpWebRequest.Method = "GET";
        httpWebRequest.Headers["Authorization"] = "Bearer " + _eCommerceApiSettings.BearerToken;

        try
        {
            using (HttpWebResponse httpWebResponse = (HttpWebResponse) httpWebRequest.GetResponse())
            {
                Stream responseStream = httpWebResponse.GetResponseStream();

                if (responseStream is null)
                {
                    throw new NullReferenceException("");
                }
                
                StreamReader streamReader = new (responseStream);
            
                paymentStatusResponseDto = JsonConvert.DeserializeObject<PaymentStatusResponseDto>(await streamReader.ReadToEndAsync());
                string? responseMessage = paymentStatusResponseDto?.PaymentStatusResultDto.Description;

                _logger.LogInformation("Response successfully returned with message " + responseMessage);
            
                streamReader.Close();
                responseStream.Close();
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            throw;
        }
                
        string serializeObject = JsonConvert.SerializeObject(paymentStatusResponseDto);

        if (paymentStatusResponseDto is not null)
        {
            string stringFiedPaymentRequestDto =
                _httpContextAccessor.HttpContext.Session.GetString("paymentRequestDto");
            PaymentRequestDto paymentRequestDto =
                JsonConvert.DeserializeObject<PaymentRequestDto>(stringFiedPaymentRequestDto);
            
            PaymentDisplayResponseDto paymentDisplayResponseDto = new();

            const string responseMessage = "Transaction completed successfully.";

            bool isSuccessfulTransaction =
                paymentStatusResponseDto.PaymentStatusResultDetailsDto.ExtendedDescription.Equals(responseMessage);

            if (isSuccessfulTransaction)
            {
                string merchantTransactionId = paymentStatusResponseDto.PaymentStatusResultDetailsDto.ConnectorTxID1;

                paymentRequestDto.Reference = merchantTransactionId.ToUpper();
                
                await _savePaymentDetailsService.SaveEmployerPaymentDetailsAsync(paymentRequestDto);
            }

            paymentDisplayResponseDto.Currency = paymentRequestDto.Currency;
            paymentDisplayResponseDto.ReferenceNumber = isSuccessfulTransaction
                ? paymentRequestDto.Reference
                : "NO REFERENCE NUMBER";
            paymentDisplayResponseDto.SsrNumber = paymentRequestDto.SsrNumber;
            paymentDisplayResponseDto.MessageCode = isSuccessfulTransaction 
                ? paymentStatusResponseDto.PaymentStatusResultDto.Description
                : paymentStatusResponseDto.PaymentStatusResultDetailsDto.ExtendedDescription;
            paymentDisplayResponseDto.TotalAmount = paymentRequestDto.TotalPaid.ToString(CultureInfo.InvariantCulture);
            paymentDisplayResponseDto.PobsAmount = paymentRequestDto.PobsAmount.ToString(CultureInfo.InvariantCulture);
            paymentDisplayResponseDto.ApwcsAmount = paymentRequestDto.ApwcsAmount.ToString(CultureInfo.InvariantCulture);
            
            string stringFiedPaymentResponse = JsonConvert.SerializeObject(paymentDisplayResponseDto);
            _httpContextAccessor.HttpContext.Session.SetString("paymentDisplayResponseDto", stringFiedPaymentResponse);
            
            return paymentStatusResponseDto;
        }
        
        _logger.LogError("Error, the response object has the value null.");
        throw new NullResponseReturnedException("E-Commerce platform returned null reference.");
    }
    }
}