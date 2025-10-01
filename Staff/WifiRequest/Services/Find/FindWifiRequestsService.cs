using Microsoft.Extensions.Configuration;
using Portal.Staff.WifiRequest.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.WifiRequest.Services.Find
{
    public class FindWifiRequestsService : IFindWifiRequestsService
    {
        private readonly ApplicationSettings _applicationSettings;
        
        public FindWifiRequestsService(IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _applicationSettings = applicationSettingsOptions.Value;
        }
        
        public async Task<List<WifiPasswordRequestDto>> GetWifiRequestsByRequestorAsync(GetWifiPasswordRequestsDto req)
        {
            GetWifiPasswordRequestsResponseDto getWifiPasswordRequestsResponse = new();
            string wifiAccessApiUrl = _applicationSettings.WifiAccessApiUrl;
            using HttpClient http = new();
            string myContent = Newtonsoft.Json.JsonConvert.SerializeObject(req);
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            ByteArrayContent byteContent = new(buffer);
            byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
            HttpResponseMessage httpResponseMessage = await http.PostAsync(string.Concat(wifiAccessApiUrl, "/api/v1/wifi-password-request/requester/wifi-requests"), byteContent);
            try
            {
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseStr = await httpResponseMessage.Content.ReadAsStringAsync();
                    getWifiPasswordRequestsResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<GetWifiPasswordRequestsResponseDto>(responseStr);
                    if (getWifiPasswordRequestsResponse.WifiPasswordRequestDtos is not null && getWifiPasswordRequestsResponse.WifiPasswordRequestDtos.Any())
                    {
                        return getWifiPasswordRequestsResponse.WifiPasswordRequestDtos;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

    }
}
