using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using IdentityModel.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.BankDetails.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;

namespace Portal.Services.BankDetails.FindBankDetailsService
{
    public class FindBankDetailsService : IFindBankDetailsService
    {
        private readonly ILogger<FindPrincipalMemberService> _logger;
        private readonly IOptions<UrlSettings> _urlSettings;

        public FindBankDetailsService(IOptions<UrlSettings> urlSettings, ILogger<FindPrincipalMemberService> logger)
        {
            _logger = logger;
            _urlSettings = urlSettings;
        }

        public BankDetailResponseDto FindBankDetails(string accessToken,
            FindBankDetailRequestDto findBankDetailRequestDto)
        {
            const string bankDetails = "/api/v1/beneficiary-bank-details";
            string bankDetailsEndpoint = string.Concat(_urlSettings.Value.ApiUrl, bankDetails);

            using (HttpClient httpClient = new())
            {
                httpClient.SetBearerToken(accessToken);

                string serializedBankDetailRequestDto = JsonConvert.SerializeObject(findBankDetailRequestDto);
                byte[] serializedBankDetailRequestDtoBytes = Encoding.UTF8.GetBytes(serializedBankDetailRequestDto);
                ByteArrayContent byteArrayContent = new(serializedBankDetailRequestDtoBytes);

                byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                HttpResponseMessage httpResponseMessage =
                    httpClient.PostAsync(bankDetailsEndpoint, byteArrayContent).Result;

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    return JsonConvert.DeserializeObject<BankDetailResponseDto>(responseData);
                }

                throw new Exception("Unable to get content");
            }
        }
    }
}