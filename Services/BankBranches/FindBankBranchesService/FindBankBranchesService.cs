using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using IdentityModel.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.BankBranches.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.PrincipalMember.FindPrincipalMemberService;

namespace Portal.Services.BankBranches.FindBankBranchesService
{
    public class FindBankBranchesService(
        IOptions<UrlSettings> urlSettings,
        ILogger<FindPrincipalMemberService> logger,
        IOptions<ApplicationSettings> applicationSettingsOptions) : IFindBankBranchesService
    {
        private readonly IOptions<UrlSettings> _urlSettings = urlSettings;
        private readonly ILogger<FindPrincipalMemberService> _logger = logger;
        private readonly ApplicationSettings _applicationSettingsOptions = applicationSettingsOptions.Value;

        public List<BankBranchDto> FindAllBankBranches(string bankCode, string accessToken)
        {
            string bankBranches = string.Concat("/api/v1/look-up-lists/bank-branches/", bankCode);
            string bankBranchesEndpoint = string.Concat(_applicationSettingsOptions.MemberApiUrl, bankBranches);

            using (HttpClient httpClient = new())
            {
                httpClient.SetBearerToken(accessToken);

                HttpResponseMessage httpResponseMessage = httpClient.GetAsync(bankBranchesEndpoint).Result;

                try
                {
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                        List<BankBranchDto> bankBranchDtos =
                            JsonConvert.DeserializeObject<List<BankBranchDto>>(responseData);

                        return bankBranchDtos.Select(bankBranchDto => new BankBranchDto
                        {
                            Code = bankBranchDto.Code.Trim(), CodeDescription = bankBranchDto.CodeDescription.Trim()
                        }).ToList();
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