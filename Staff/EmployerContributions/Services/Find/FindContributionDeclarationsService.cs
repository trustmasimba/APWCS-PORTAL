using Portal.Staff.EmployerContributions.Dtos;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployerContributions.Services.Find
{
    public class FindContributionDeclarationsService : IFindContributionDeclarationsService
    {
        private readonly ApplicationSettings _applicationSettings;
        
        public FindContributionDeclarationsService(IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _applicationSettings = applicationSettingsOptions.Value;
        }
        
        public async Task<List<ContributionDeclarationDto>> GetDeclarationsReportAsync(ContributionDeclarationRequestDto req)
        {
            ContributionDeclarationResponseDto contributionDeclarationResponse = new();
            // string ApiUrl = _applicationSettings["StaffApiUrl"];
            using HttpClient http = new();
            string myContent = Newtonsoft.Json.JsonConvert.SerializeObject(req);
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            ByteArrayContent byteContent = new(buffer);

            string requestUri = string.Concat(_applicationSettings.StaffApiUrl, "/api/v1/contribution-declarations");

            byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");
            HttpResponseMessage httpResponseMessage = await http.PostAsync(requestUri, byteContent);
            try
            {
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseStr = await httpResponseMessage.Content.ReadAsStringAsync();
                    contributionDeclarationResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<ContributionDeclarationResponseDto>(responseStr);
                    if (contributionDeclarationResponse.ContributionDeclarationDtos is not null)
                        return contributionDeclarationResponse.ContributionDeclarationDtos;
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
