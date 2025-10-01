using System;
using System.Collections.Generic;
using System.Net.Http;
using IdentityModel.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Banks.FindBanksService;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.Employments.Dtos;
using EmploymentResponseDto = Portal.Services.Employments.Dtos.EmploymentResponseDto;

namespace Portal.Services.Employments.FindAllEmployments
{
    public class FindAllEmploymentsService : IFindAllEmploymentsService
    {
        private readonly ILogger<FindBanksService> _logger;
        private readonly IOptions<UrlSettings> _urlSettings;

        public FindAllEmploymentsService(IOptions<UrlSettings> urlSettings, ILogger<FindBanksService> logger)
        {
            _logger = logger;
            _urlSettings = urlSettings;
        }
        public List<EmploymentDto> FindAllEmployments(string ssnNumber)
        {
            string banks = "/api/v1/employments/" + ssnNumber;
            string banksEndpoint = string.Concat(_urlSettings.Value.ApiUrl, banks);

            using (HttpClient httpClient = new())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(banksEndpoint).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    EmploymentResponseDto employmentResponseDto =
                        JsonConvert.DeserializeObject<EmploymentResponseDto>(responseData);

                    return employmentResponseDto.Employments;
                }

                throw new Exception("Unable to get content");
            }
        }
    }
}