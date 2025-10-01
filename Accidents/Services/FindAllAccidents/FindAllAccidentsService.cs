using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Accidents.Dtos;
using Portal.Accidents.Services.FindAccidentStatusCodes;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Accidents.Services.FindAllAccidents
{
    public class FindAllAccidentsService : IFindAllAccidentsService
    {
        private readonly IOptions<UrlSettings> _urlSettings;

        public FindAllAccidentsService(
            IOptions<UrlSettings> urlSettings)
        {
            _urlSettings = urlSettings;
        }

        public AccidentResponseDto FindAllAccidents(string accessToken)
        {
            JwtSecurityTokenHandler jwtSecurityTokenHandler = new ();
            JwtSecurityToken jwtSecurityToken = jwtSecurityTokenHandler.ReadJwtToken(accessToken);

            string memberBusinessPartnerNumber = jwtSecurityToken.Claims
                .First(claim => claim.Type == "businessPartnerNumber").Value;
            
            string baseUrl = string.Concat(_urlSettings.Value.ApiUrl, "/api/v1/accidents/get-accidents/");
            string accidentsEndpointUrl = string.Concat(baseUrl, memberBusinessPartnerNumber);
            
            using (HttpClient httpClient = new ())
            {
                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(accidentsEndpointUrl).Result;
                
                try
                {
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                        AccidentResponseDto accidentResponseDto =
                            JsonConvert.DeserializeObject<AccidentResponseDto>(responseData);

                        return accidentResponseDto;
                    }
                    else
                    {
                        throw new Exception("Unable to get content");
                    }
                }
                catch (Exception exception)
                {
                    Console.WriteLine(exception);
                    throw;
                }
            }
        }
    }
}