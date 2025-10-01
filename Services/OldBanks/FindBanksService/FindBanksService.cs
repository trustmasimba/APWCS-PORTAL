// using System;
// using System.Collections.Generic;
// using System.Net.Http;
// using IdentityModel.Client;
// using Microsoft.Extensions.Logging;
// using Microsoft.Extensions.Options;
// using Newtonsoft.Json;
// using Portal.Models;
// using Portal.Services.Banks.Dtos;
//
// namespace Portal.Services.Banks.FindBanksService
// {
//     public class FindBanksService : IFindBanksService
//     {
//         private readonly ILogger<FindBanksService> _logger;
//         private readonly IOptions<UrlSettings> _urlSettings;
//
//         public FindBanksService(IOptions<UrlSettings> urlSettings, ILogger<FindBanksService> logger)
//         {
//             _logger = logger;
//             _urlSettings = urlSettings;
//         }
//
//         public List<BankDto> FindAllBanks(string accessToken)
//         {
//             const string banks = "/api/v1/look-up-lists/banks";
//             string banksEndpoint = string.Concat(_urlSettings.Value.ApiUrl, banks);
//
//             using (HttpClient httpClient = new())
//             {
//                 httpClient.SetBearerToken(accessToken);
//
//                 HttpResponseMessage httpResponseMessage = httpClient.GetAsync(banksEndpoint).Result;
//
//                 if (httpResponseMessage.IsSuccessStatusCode)
//                 {
//                     string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;
//
//                     return JsonConvert.DeserializeObject<List<BankDto>>(responseData);
//                 }
//
//                 throw new Exception("Unable to get content");
//             }
//         }
//     }
// }