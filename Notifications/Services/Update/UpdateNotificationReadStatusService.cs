using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Portal.Notifications.Dtos;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Notifications.Services.Update
{
    public class UpdateNotificationReadStatusService : IUpdateNotificationReadStatusService
    {
        private readonly ApplicationSettings _applicationSettingsOptions;

        public UpdateNotificationReadStatusService(IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _applicationSettingsOptions = applicationSettingsOptions.Value;
        }

        public async Task<bool> SaveAsync(UpdateReadStatusRequestDto updateReadStatusRequest)
        {
            string updateNotificationStatusEndpoint =
                _applicationSettingsOptions.NotificationApiUrl + "/api/v1/notifications/set-status";

            using (HttpClient httpClient = new())
            {
                //httpClient.SetBearerToken(accessToken);

                string serializedBankDetailRequestDto = JsonConvert.SerializeObject(updateReadStatusRequest);
                byte[] serializedBankDetailRequestDtoBytes = System.Text.Encoding.UTF8.GetBytes(serializedBankDetailRequestDto);
                ByteArrayContent byteArrayContent = new ByteArrayContent(serializedBankDetailRequestDtoBytes);

                byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(updateNotificationStatusEndpoint, byteArrayContent);

                try
                {
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                catch (Exception)
                {
                    return false;
                    //Console.WriteLine(exception);
                    //throw;
                }
            }
        }

    }
}
