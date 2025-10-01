using Portal.Staff.EmployerStatement.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Staff.EmployerStatement.Services.Find
{
    public class FindStatementValuesService : IFindStatementValuesService
    {
        private readonly ApplicationSettings _applicationSettings;
        
        public FindStatementValuesService(IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _applicationSettings = applicationSettingsOptions.Value;
        }
        
        public async Task<List<StatementDto>> GetStatementAsync(GetEmployerStatementRequestDto req)
        {
            GetEmployerStatementResponseDto getEmployerStatementResponse = new();
            // string ApiUrl = _applicationSettings["StaffApiUrl"];
            using HttpClient http = new();
            string myContent = Newtonsoft.Json.JsonConvert.SerializeObject(req);
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
            ByteArrayContent byteContent = new(buffer);
            byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json");

            string requestUri = string.Concat(_applicationSettings.StaffApiUrl, "/api/v1/statements");

            HttpResponseMessage httpResponseMessage = await http.PostAsync(requestUri, byteContent);
            try
            {
                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseStr = await httpResponseMessage.Content.ReadAsStringAsync();
                    getEmployerStatementResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<GetEmployerStatementResponseDto>(responseStr);
                    if (getEmployerStatementResponse.StatementDtos is not null)
                    {
                        StatementDto statementDto = getEmployerStatementResponse.StatementDtos.FirstOrDefault();
                        return getEmployerStatementResponse.StatementDtos;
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
