using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Portal.E_Commerce.Exceptions;
using Portal.HttpClients;
using Portal.Services.SendEmails.Dtos;

namespace Portal.Services.SendEmails;

public class SendEmailService(ILogger<SendEmailService> logger, SmsApiHttpClient smsApiHttpClient) : ISendEmailService
{
    private readonly CancellationTokenSource _cancellationTokenSource = new();

    public async Task<EmailSentResponse> SendEmail(List<SendEmailRequestDto> sendEmailRequestDtos)
    {
        string approverEmails = JsonConvert.SerializeObject(sendEmailRequestDtos);

        HttpRequestMessage httpRequestMessage = new (HttpMethod.Post, "/api/v1/notifications/email");
        httpRequestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        httpRequestMessage.Content = new StringContent(approverEmails, Encoding.UTF8, "application/json");

        try
        {
            using (HttpResponseMessage httpResponseMessage = await smsApiHttpClient.HttpClient.SendAsync(
                       httpRequestMessage,
                       HttpCompletionOption.ResponseContentRead,
                       _cancellationTokenSource.Token)
                  )
            {
                logger.LogInformation("Successfully sent emails to approvers.");
                string responseData = await httpResponseMessage.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(responseData))
                {
                    throw new ResourceNotFoundException("Response from notification service can't be null or empty.");
                }

                EmailSentResponse emailSentResponseDto = JsonConvert.DeserializeObject<EmailSentResponse>(responseData);

                bool isEmailSent = emailSentResponseDto.IsEmailSent;

                return emailSentResponseDto;

                // return new EmailSentResponseDto()
                // {
                //     IsEmailSent = isEmailSent,
                //     StatusCode = isEmailSent ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError,
                //     ResponseMessage = isEmailSent ? "Success" : "Error occurred whilst sending emails to approvers."
                // };
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            throw;
        }
    }
}
