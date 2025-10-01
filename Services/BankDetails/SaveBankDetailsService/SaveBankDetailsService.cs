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

namespace Portal.Services.BankDetails.SaveBankDetailsService
{
    public class SaveBankDetailsService : ISaveBankDetailsService
    {
        private readonly ILogger<SaveBankDetailsService> _logger;
        private readonly IOptions<UrlSettings> _urlSettings;

        public SaveBankDetailsService(IOptions<UrlSettings> urlSettings, ILogger<SaveBankDetailsService> logger)
        {
            _logger = logger;
            _urlSettings = urlSettings;
        }

        public BankDetailResponseDto SaveBankDetails(string accessToken,
            SaveBankDetailsRequestDto saveBankDetailsRequestDto)
        {
            const string saveBankDetails = "/api/v1/save-beneficiary-bank-details";
            string saveBankDetailsEndpoint = string.Concat(_urlSettings.Value.ApiUrl, saveBankDetails);

            using (HttpClient httpClient = new())
            {
                httpClient.SetBearerToken(accessToken);

                string serializedBankDetailRequestDto = JsonConvert.SerializeObject(saveBankDetailsRequestDto);
                byte[] serializedBankDetailRequestDtoBytes = Encoding.UTF8.GetBytes(serializedBankDetailRequestDto);
                ByteArrayContent byteArrayContent = new(serializedBankDetailRequestDtoBytes);

                byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                HttpResponseMessage httpResponseMessage =
                    httpClient.PostAsync(saveBankDetailsEndpoint, byteArrayContent).Result;

                try
                {
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                        return JsonConvert.DeserializeObject<BankDetailResponseDto>(responseData);
                    }

                    throw new Exception("Unable to get content");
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