using Microsoft.Extensions.Configuration;
using Portal.Staff.WifiRequest.Dtos;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.WifiRequest.Services.Save
{
    public class SaveWifiRequestService: ISaveWifiRequestService
    {
        private readonly ApplicationSettings _applicationSettings;
        
        public SaveWifiRequestService(IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _applicationSettings = applicationSettingsOptions.Value;
        }
        
        public async Task<bool> SaveWifiRequestAsync(WifiRequestDto req)
        {
            WifiPasswordResponseDto wifiPasswordResponseDto = new();
            string wifiAccessApiUrl = _applicationSettings.WifiAccessApiUrl;
            using HttpClient http = new();
            string myContent = Newtonsoft.Json.JsonConvert.SerializeObject(req);
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            ByteArrayContent byteContent = new(buffer);
            byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
            HttpResponseMessage httpResponseMessage = await http.PostAsync(string.Concat(wifiAccessApiUrl, "/api/v1/wifi-password-request"), byteContent);
            //try
            //{
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseStr = await httpResponseMessage.Content.ReadAsStringAsync();
                    wifiPasswordResponseDto = Newtonsoft.Json.JsonConvert.DeserializeObject<WifiPasswordResponseDto>(responseStr);
                    if (wifiPasswordResponseDto.StatusCode == 200)
                        return true;
                    else
                        return false;
                }
                else
                {
                    return false;
                }
            //}
            //catch (Exception)
            //{
            //    return false;
            //}
        }
    }
}
