using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Portal.Notifications.Dtos;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Notifications.Services.Save
{
    public class SaveNotificationService : ISaveNotificationService
    {
        private readonly ApplicationSettings _applicationSettingsOptions;

        public SaveNotificationService(IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _applicationSettingsOptions = applicationSettingsOptions.Value;
        }

        public async Task<bool> SaveAsync(SaveNotificationRequestDto saveNotificationRequestDto)
        {
            try 
            { 
                string saveNotificationsEndpoint = _applicationSettingsOptions.NotificationApiUrl + "/api/v1/notifications";

                using (HttpClient httpClient = new())
                {
                    string serializedBankDetailRequestDto = JsonConvert.SerializeObject(saveNotificationRequestDto);
                    byte[] serializedBankDetailRequestDtoBytes = System.Text.Encoding.UTF8.GetBytes(serializedBankDetailRequestDto);
                    ByteArrayContent byteArrayContent = new ByteArrayContent(serializedBankDetailRequestDtoBytes);
                    byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                    HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(saveNotificationsEndpoint, byteArrayContent);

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
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }


    }
}
