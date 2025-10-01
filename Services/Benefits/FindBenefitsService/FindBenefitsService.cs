using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using IdentityModel.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Models;
using Portal.Services.Benefits.Dtos;
using Portal.Services.Claims.CheckDuplicateClaimService;
using Portal.Services.Claims.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Services.Benefits.FindBenefitsService
{
    public class FindBenefitTypesService : IFindBenefitTypesService
    {
        private readonly ILogger<FindBenefitTypesService> _logger;
        private readonly ApplicationSettings _applicationSettingsOptions;
        private readonly ICheckDuplicateClaimService _checkDuplicateClaimService;

        public FindBenefitTypesService(
            ILogger<FindBenefitTypesService> logger,
            ICheckDuplicateClaimService checkDuplicateClaimService,
            IOptions<ApplicationSettings> applicationSettingsOptions)
        {
            _logger = logger;
            _checkDuplicateClaimService = checkDuplicateClaimService;
            _applicationSettingsOptions = applicationSettingsOptions.Value;
        }

        public List<BenefitDto> FindBenefitTypes(string accessToken, BenefitRequestDto benefitRequestDto)
        {
            const string benefitTypes = "/api/v1/benefits";
            string benefitTypesEndpoint = string.Concat(_applicationSettingsOptions.MemberApiUrl, benefitTypes);

            using (HttpClient httpClient = new())
            {
                httpClient.SetBearerToken(accessToken);

                string serializedBankDetailRequestDto = JsonConvert.SerializeObject(benefitRequestDto);
                byte[] serializedBankDetailRequestDtoBytes =
                    Encoding.UTF8.GetBytes(serializedBankDetailRequestDto);
                ByteArrayContent byteArrayContent = new(serializedBankDetailRequestDtoBytes);

                byteArrayContent.Headers.ContentType = new MediaTypeWithQualityHeaderValue("application/json");

                HttpResponseMessage httpResponseMessage =
                    httpClient.PostAsync(benefitTypesEndpoint, byteArrayContent).Result;

                try
                {
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                        List<BenefitDto> benefitDtos =
                            JsonConvert.DeserializeObject<BenefitTypeResponseDto>(responseData).BenefitTypes;

                        return AssignStatusCode(accessToken, benefitDtos);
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

        private List<BenefitDto> AssignStatusCode(string accessToken, IEnumerable<BenefitDto> benefitDtos)
        {
            if ((benefitDtos == null) | (benefitDtos.FirstOrDefault() == null) | CheckBenefitDto(benefitDtos))
                return new List<BenefitDto>();

            return benefitDtos.Select(benefitDto =>
            {
                Task<CheckDuplicateResponseDto> checkDuplicateResponseDto = _checkDuplicateClaimService
                    .IsDuplicateClaim(new CheckDuplicateRequestDto
                    {
                        ClaimType = benefitDto.BenefitCode,
                        ContributorBp = benefitDto.PrincipalMemberBP,
                        BeneficiaryBpNumber = benefitDto.BeneficiaryBP
                    });

                benefitDto.StatusCode = checkDuplicateResponseDto.Result.StatusCode;

                return benefitDto;
            }).ToList();
        }

        private static bool CheckBenefitDto(IEnumerable<BenefitDto> benefitDtos)
        {
            if (benefitDtos != null && benefitDtos.Count() == 1)
                return benefitDtos.Any(benefitDto =>
                    benefitDto.BenefitCode.Equals("N\\A") | benefitDto.BenefitCodeDescription.Equals("N\\A"));

            return false;
        }
    }
}