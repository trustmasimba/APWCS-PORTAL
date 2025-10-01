using System;
using System.Collections.Generic;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.NaturesOfEmployment.Dtos;

namespace Portal.Services.NaturesOfEmployment.FindNatureOfEmploymentService
{
    public class FindNatureOfEmploymentService(
        ILogger<FindNatureOfEmploymentService> logger,
        IOptions<ApplicationSettings> applicationSettingsOptions) : IFindNatureOfEmploymentService
    {
        private readonly ILogger<FindNatureOfEmploymentService> _logger = logger;
        private readonly ApplicationSettings _applicationSettingsOptions = applicationSettingsOptions.Value;

        public List<NatureOfEmployment> FindNatureOfEmployment(string accessToken)
        {
            string memberApiUrl = _applicationSettingsOptions.MemberApiUrl;
            string eventTypesEndpoint = string.Concat(memberApiUrl, "/api/v1/look-up-lists/employment-nature");

            try
            {
                using (HttpClient httpClient = new())
                {
                    HttpResponseMessage httpResponseMessage = httpClient.GetAsync(eventTypesEndpoint).Result;

                    try
                    {
                        if (httpResponseMessage.IsSuccessStatusCode)
                        {
                            string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                            return JsonConvert.DeserializeObject<List<NatureOfEmployment>>(responseData);
                        }

                        throw new Exception("Unable to get content");
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(exception);
                        throw new Exception(eventTypesEndpoint);
                    }
                }
            }
            catch (Exception)
            {
                throw new Exception(eventTypesEndpoint);
            }
        }
    }
}