using Portal.Staff.EmployeeListing.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployeeListing.Services.Find
{
    public class FindEmployeesService: IFindEmployeesService
    {
        private readonly ApplicationSettings _applicationSettings;
        
        public FindEmployeesService(IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _applicationSettings = applicationSettingsOptions.Value;
        }
        
        public async Task<List<EmployeeDto>> GetEmployeesAsync(GetActiveEmployeesRequestDto req)
        {
            GetActiveEmployeesResponseDto getActiveEmployeesResponse = new();
            // string ApiUrl = _applicationSettings["StaffApiUrl"];
            using HttpClient http = new();
            string myContent = Newtonsoft.Json.JsonConvert.SerializeObject(req);
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            ByteArrayContent byteContent = new(buffer);
            byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");

            string requestUri = string.Concat(_applicationSettings.MemberApiUrl, "/api/v1/employees");

            HttpResponseMessage httpResponseMessage = await http.PostAsync(requestUri, byteContent);
            try
            {
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                   string responseStr = await httpResponseMessage.Content.ReadAsStringAsync();
                   getActiveEmployeesResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<GetActiveEmployeesResponseDto>(responseStr);
                   if (getActiveEmployeesResponse.EmployeeDtos is not null && getActiveEmployeesResponse.EmployeeDtos.Any())
                    {
                        EmployeeDto currentEmployee = getActiveEmployeesResponse.EmployeeDtos.FirstOrDefault();
                        return getActiveEmployeesResponse.EmployeeDtos;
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
