using Portal.Staff.EmployerContributions.Dtos;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployerContributions.Services.Find
{
    public class FindEmployerContributionsService : IFindEmployerContributionsService
    {
        private readonly ApplicationSettings _applicationSettings;
        
        public FindEmployerContributionsService(IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _applicationSettings = applicationSettingsOptions.Value;
        }
        
        public async Task<List<ContributionsDto>> GetContributionsReportAsync(GetContributionsReportRequestDto req)
        {
            GetContributionsReportResponseDto getContributionsReportResponse = new();
            // string ApiUrl = _applicationSettings["StaffApiUrl"];
            using HttpClient http = new();
            string myContent = Newtonsoft.Json.JsonConvert.SerializeObject(req);
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            ByteArrayContent byteContent = new(buffer);
            byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");

            string requestUri = string.Concat(_applicationSettings.StaffApiUrl, "/api/v1/contributions");

            HttpResponseMessage httpResponseMessage = await http.PostAsync(requestUri, byteContent);
            try
            {
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseStr = await httpResponseMessage.Content.ReadAsStringAsync();
                    getContributionsReportResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<GetContributionsReportResponseDto>(responseStr);
                    if (getContributionsReportResponse.ContributionDtos is not null)
                       return getContributionsReportResponse.ContributionDtos;
                    else
                        return null;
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
