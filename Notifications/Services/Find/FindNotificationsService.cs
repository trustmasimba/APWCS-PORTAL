using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Portal.Notifications.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Notifications.Services.Find
{
    public class FindNotificationsService(IOptions<ApplicationSettings> applicationSettingsOptions)
        : IFindNotificationsService
    {
        private readonly ApplicationSettings _applicationSettings = applicationSettingsOptions.Value;

        public async Task<List<NotificationDto>> GetUserNotificationsAsync(GetUserNotificationsRequestDto getUserNotificationsRequest)
        {
            try
            {
                const string userNotifications = "/api/v1/notifications/user-notifications";
                string userNotificationsEndpoint =
                    string.Concat(_applicationSettings.NotificationApiUrl, userNotifications);

                using (HttpClient httpClient = new())
                {
                    string serializedRequestDto = JsonConvert.SerializeObject(getUserNotificationsRequest);
                    byte[] serializedRequestDtoBytes = System.Text.Encoding.UTF8.GetBytes(serializedRequestDto);
                    ByteArrayContent byteArrayContent = new ByteArrayContent(serializedRequestDtoBytes);

                    byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                    HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(userNotificationsEndpoint, byteArrayContent);

                    try
                    {
                        if (httpResponseMessage.IsSuccessStatusCode)
                        {
                            string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;
                            NotificationsResponseDto notificationsResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<NotificationsResponseDto>(responseData);
                            return notificationsResponse.NotificationDtos;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
                return null;
            }catch(Exception)
            {
                return null;
            }
        }

        public async Task<Notification> GetNotification(string notificationId)
        {
            string getNotification = "/api/v1/notifications/" + notificationId;
            string getNotificationsEndpoint = string.Concat(_applicationSettings.NotificationApiUrl, getNotification);
           
            using (HttpClient httpClient = new())
            {
                //httpClient.SetBearerToken(accessToken);

                HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(getNotificationsEndpoint);

                try
                {
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;
                        NotificationResponseDto notificationResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<NotificationResponseDto>(responseData);

                        return notificationResponse.NotificationDto;
                    }
                }
                catch (Exception)
                {
                }
            }
            return null;
        }
    }
}
