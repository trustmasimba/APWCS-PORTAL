using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Portal.HttpClients;
using Portal.Services.SendSms.Dtos;

namespace Portal.Services.SendSms;

public class SendSmsService(SmsApiHttpClient smsApiHttpClient, ILogger<SendSmsService> logger) : ISendSmsService
{
    public async Task<ResponseDto<bool>> SendSms(SendSmsRequestDto sendSmsRequestDto)
    {
        string mobileNumber = sendSmsRequestDto.DestinationMobileNumber;
        logger.LogInformation("In SendSmsService to send an SMS to Notification Service: {PhoneNumber}", mobileNumber);

        sendSmsRequestDto.SendingOutTime = null;

        string smsRequestContent = JsonConvert.SerializeObject(sendSmsRequestDto);

        try
        {
            HttpClient httpClient = smsApiHttpClient.HttpClient;
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            HttpRequestMessage httpRequestMessage = new(HttpMethod.Post, "api/v1/notifications/sms");
            httpRequestMessage.Content = new StringContent(smsRequestContent, Encoding.UTF8, "application/json");

            using HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage);

            httpResponseMessage.EnsureSuccessStatusCode();

            if (!httpResponseMessage.IsSuccessStatusCode)
            {
                logger.LogError("Failed to send OTP to user.");
                throw new ApplicationException("Failed to send OTP to user.");
            }

            string responseData = await httpResponseMessage.Content.ReadAsStringAsync();

            GikkoResponseDto<GikkoSuccessResponse> gikkoSuccessResponse =
                JsonConvert.DeserializeObject<GikkoResponseDto<GikkoSuccessResponse>>(responseData);

            return new ResponseDto<bool>
            {
                Success = true,
                Message = "OTP successfully sent.",
                StatusCode = StatusCodes.Status200OK,
                ResponseBody = gikkoSuccessResponse is { Success: true }
            };
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            throw;
        }
    }
}
