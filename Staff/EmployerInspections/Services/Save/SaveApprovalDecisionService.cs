using Microsoft.Extensions.Configuration;
using Portal.Staff.EmployerInspections.Dtos;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployerInspections.Services.Save
{
    public class SaveApprovalDecisionService : ISaveApprovalDecisionService
    {
        private readonly ApplicationSettings _applicationSettings;
        
        public SaveApprovalDecisionService(IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _applicationSettings = applicationSettingsOptions.Value;
        }
        
        public async Task<bool> SaveApprovalDecisionAsync(ApproveOrDeclineInspectionReportRequestDto req)
        {
            ApproveOrDeclineInspectionReportResponseDto approveOrDeclineInspectionResponse = new();
            // string ApiUrl = _applicationSettings["StaffApiUrl"];
            using HttpClient http = new();
            string myContent = Newtonsoft.Json.JsonConvert.SerializeObject(req);
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            ByteArrayContent byteContent = new(buffer);
            byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");

            string requestUri = _applicationSettings.StaffApiUrl + "/api/v1/approve-or-decline-inspection-report";

            HttpResponseMessage httpResponseMessage = await http.PostAsync(requestUri, byteContent);
            try
            {
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseStr = await httpResponseMessage.Content.ReadAsStringAsync();
                    approveOrDeclineInspectionResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<ApproveOrDeclineInspectionReportResponseDto>(responseStr);
                    if (approveOrDeclineInspectionResponse.StatusCode == 200)
                        return true;
                    else
                        return false;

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
}
