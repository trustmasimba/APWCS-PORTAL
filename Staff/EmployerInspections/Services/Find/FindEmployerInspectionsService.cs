using Portal.Staff.EmployerInspections.Dtos;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployerInspections.Services.Find
{
    public class FindEmployerInspectionsService : IFindEmployerInspectionsService
    {
        private readonly ApplicationSettings _applicationSettings;
        
        public FindEmployerInspectionsService(IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _applicationSettings = applicationSettingsOptions.Value;
        }
        
        public async Task<InspectionsResponseDto> GetInspectionsAsync(GetInspectionSheetRequestDto req)
        {
            GetInspectionSheetResponseDto getContributionsReportResponse = new();
            // string ApiUrl = _applicationSettings["StaffApiUrl"];
            using HttpClient http = new();
            string myContent = Newtonsoft.Json.JsonConvert.SerializeObject(req);
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            ByteArrayContent byteContent = new(buffer);
            byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");

            string requestUri = string.Concat(_applicationSettings.StaffApiUrl, "/api/v1/inspection-sheet");

            HttpResponseMessage httpResponseMessage = await http.PostAsync(requestUri, byteContent);
            try
            {
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseStr = await httpResponseMessage.Content.ReadAsStringAsync();
                    getContributionsReportResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<GetInspectionSheetResponseDto>(responseStr);
                    if (getContributionsReportResponse.StatusCode == 200)
                        return getContributionsReportResponse.InspectionSheetDtos is not null
                                     ? GetSuccessObject(getContributionsReportResponse.InspectionSheetDtos)
                                     : GetInvalidObject("*No inspections found.");
                    else
                        return GetInvalidObject(getContributionsReportResponse.ResponseMessage);
                    
                }
                else
                {
                    return GetInvalidObject("*No inspections found.");
                }
            }
            catch (Exception)
            {
                return GetInvalidObject("*No inspections found."); ;
            }
        }

        private InspectionsResponseDto GetSuccessObject(List<InspectionSheetDto> inspections)
        {
           return new()
            {
                IsValid = true,
                Errors = null,
                Inspections = inspections
            };
        }
        
        private InspectionsResponseDto GetInvalidObject(string errorsString)
        {
            return new()
            {
                IsValid = false,
                Errors = errorsString,
                Inspections = null
            };
        }

    }
}
