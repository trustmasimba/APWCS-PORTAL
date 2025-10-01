using System;
using System.Collections.Generic;
using System.Net.Http;
using IdentityModel.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.AppClasses;
using Portal.Models;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.NaturesOfEmployment.Dtos;
using Portal.Services.NaturesOfEmployment.FindNatureOfEmploymentService;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.PrincipalMember.FindPrincipalMemberService
{
    public class FindPrincipalMemberService(
        ILogger<FindPrincipalMemberService> logger,
        IOptions<ApplicationSettings> applicationSettingsOptions,
        IFindNatureOfEmploymentService findNatureOfEmploymentService) : IFindPrincipalMemberService
    {
        private readonly ILogger<FindPrincipalMemberService> _logger = logger;
        private readonly ApplicationSettings _applicationSettings = applicationSettingsOptions.Value;

        public FindPrincipalMemberResponseDto FindPrincipalMember(string idNumber, string accessToken)
        {
            string formattedIdNumber = new IdNumber().FormatedIdNumber(idNumber);

            HttpClientHandler clientHandler = new();
            clientHandler.ServerCertificateCustomValidationCallback =
                (sender, cert, chain, sslPolicyErrors) => true;

            using (HttpClient httpClient = new(clientHandler))
            {
                httpClient.SetBearerToken(accessToken);

                string url = _applicationSettings.MemberApiUrl + "/api/v1/principal-member/" + formattedIdNumber;

                HttpResponseMessage httpResponseMessage = null;

                try
                {
                    httpResponseMessage = httpClient.GetAsync(url).Result;
                }
                catch (Exception exception)
                {
                    throw new Exception("Failed here httpResponseMessage");
                }

                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;

                    FindPrincipalMemberResponseDto findPrincipalMemberResponseDto =
                        JsonConvert.DeserializeObject<FindPrincipalMemberResponseDto>(responseData);

                    if (findPrincipalMemberResponseDto.StatusCode.Equals(StatusCodes.Status200OK))
                    {
                        return findPrincipalMemberResponseDto.StatusCode.Equals(StatusCodes.Status404NotFound)
                            ? findPrincipalMemberResponseDto
                            : SignNatureOfEmployment(accessToken, findPrincipalMemberResponseDto);
                    }

                    return findPrincipalMemberResponseDto;
                }
                return null;
            }
        }

        private FindPrincipalMemberResponseDto SignNatureOfEmployment(
            string accessToken,
            FindPrincipalMemberResponseDto findPrincipalMemberResponseDto)
        {
            List<NatureOfEmployment> findNatureOfEmployment = null;

            try
            {
                findNatureOfEmployment = findNatureOfEmploymentService.FindNatureOfEmployment(accessToken);
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }

            try
            {
                findPrincipalMemberResponseDto.PrincipalMemberDetails.NatureOfEmploymentValue =
                    findNatureOfEmployment.Find(em =>
                            em.NatureOfEmploymentCode.ToString() ==
                            findPrincipalMemberResponseDto.PrincipalMemberDetails.NatureOfEmployment)
                        ?.NatureOfEmploymentDescription;

                return findPrincipalMemberResponseDto;
            }
            catch (Exception exception)
            {
                throw exception;
            }
        }
    }
}