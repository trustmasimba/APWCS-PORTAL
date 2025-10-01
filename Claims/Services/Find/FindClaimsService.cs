using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Claims.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Services.Find
{
    public class FindClaimsService(IOptions<ApplicationSettings> applicationSettingsOptions) : IFindClaimsService
    {
        private readonly ApplicationSettings _applicationSettings = applicationSettingsOptions.Value;

        public async Task<IEnumerable<ClaimsResponseDto>> GetAllIndividualClaims(ClaimRequestDto claimRequest)
        {
            try
            {
                string requestUrl = _applicationSettings.MemberApiUrl + "/api/v1/claims/get-claims";
                using HttpClient http = new HttpClient();
                string myContent = JsonConvert.SerializeObject(claimRequest);
                byte[] buffer = Encoding.UTF8.GetBytes(myContent);
                ByteArrayContent byteContent = new(buffer);
                byteContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");
                HttpResponseMessage response = await http.PostAsync(requestUrl, byteContent);
                string responseStr = await response.Content.ReadAsStringAsync();
                FindClaimResponseDto apiResponse = JsonConvert.DeserializeObject<FindClaimResponseDto>(responseStr);

                if (apiResponse.StatusCode == 200) return apiResponse.ClaimResponseDtos;
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}