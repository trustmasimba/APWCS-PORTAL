using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using IdentityModel.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.AppClasses;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.FindPersonByIdNumber;
using Portal.Services.NaturesOfEmployment.Dtos;
using Portal.Services.NaturesOfEmployment.FindNatureOfEmploymentService;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Services.PrincipalMember.FindPrincipalMemberService
{
    public class FindPrincipalMemberAjaxService : IFindPrincipalMemberAjaxService
    {
        private readonly ApplicationSettings _applicationSettings;
        private readonly ILogger<FindPrincipalMemberService> _logger;
        private readonly IFindPersonByIdNumberService _findPersonByIdNumberService;
        private readonly IFindNatureOfEmploymentService _findNatureOfEmploymentService;

        public FindPrincipalMemberAjaxService(
            ILogger<FindPrincipalMemberService> logger,
            IOptions<ApplicationSettings> applicationSettingsOptions, 
            IFindPersonByIdNumberService findPersonByIdNumberService, 
            IFindNatureOfEmploymentService findNatureOfEmploymentService)
        {
            _logger = logger;
            _applicationSettings = applicationSettingsOptions.Value;
            _findNatureOfEmploymentService = findNatureOfEmploymentService;
            _findPersonByIdNumberService = findPersonByIdNumberService;
        }

        public async Task<FindPrincipalMemberResponseDto> FindPrincipalMember(string idNumber, string accessToken)
        {
            string trimmedId = idNumber.Trim().Replace(" ", "");
            bool isValidIdNumber = new IdNumber().IsValidIdNumber(trimmedId);
            string formattedIdNumber = new IdNumber().FormatedIdNumber(trimmedId);

            ValidateIdNumberResponseDto validateIdNumberResponseDto = new ()
            {
                IsValid = isValidIdNumber,
                FormattedIdNumber = formattedIdNumber
            };

            HttpClientHandler clientHandler = new();
            clientHandler.ServerCertificateCustomValidationCallback =
                (sender, cert, chain, sslPolicyErrors) => true;
            
            using (HttpClient httpClient = new (clientHandler))
            {
                try
                {
                    string requestUri = _applicationSettings.MemberApiUrl + "/api/v1/principal-member/" + formattedIdNumber;
                    HttpResponseMessage httpResponseMessage = httpClient.GetAsync(requestUri).Result;
                    
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string responseData = httpResponseMessage.Content.ReadAsStringAsync().Result;
            
                        FindPrincipalMemberResponseDto findPrincipalMemberResponseDto =
                            JsonConvert.DeserializeObject<FindPrincipalMemberResponseDto>(responseData);

                        findPrincipalMemberResponseDto.ValidateIdNumberResponseDto = validateIdNumberResponseDto;
            
                        if (findPrincipalMemberResponseDto.StatusCode.Equals(StatusCodes.Status200OK))
                        {
                            FindPrincipalMemberResponseDto principalMemberResponseDto 
                                = findPrincipalMemberResponseDto.StatusCode.Equals(StatusCodes.Status404NotFound)
                                ? findPrincipalMemberResponseDto
                                : SignNatureOfEmployment(accessToken, findPrincipalMemberResponseDto);

                            GetPersonResponseDto getPersonResponseDto = 
                                await _findPersonByIdNumberService.FindPersonByIdNumber(idNumber);

                            principalMemberResponseDto.PrincipalMemberDetails.Sex =
                                getPersonResponseDto.PersonDto.Sex;
                            principalMemberResponseDto.PrincipalMemberDetails.Title =
                                getPersonResponseDto.PersonDto.Title;
                            principalMemberResponseDto.PrincipalMemberDetails.OtherNames =
                                getPersonResponseDto.PersonDto.OtherName;
                            principalMemberResponseDto.PrincipalMemberDetails.PassportNumber =
                                getPersonResponseDto.PersonDto.PassportNumber;
                            principalMemberResponseDto.PrincipalMemberDetails.CitizenshipCode =
                                getPersonResponseDto.PersonDto.CitizenshipCode.ToString();
                            principalMemberResponseDto.PrincipalMemberDetails.NationalityCode =
                                getPersonResponseDto.PersonDto.NationalityCode.ToString();
                            principalMemberResponseDto.PrincipalMemberDetails.RelationshipType =
                                getPersonResponseDto.PersonDto.RelationshipDto.RelationshipTypeCode;
                            principalMemberResponseDto.PrincipalMemberDetails.BirthEntryNumber =
                                getPersonResponseDto.PersonDto.BirthCertificateNumber;
                            principalMemberResponseDto.PrincipalMemberDetails.DriversLicenceNumber =
                                getPersonResponseDto.PersonDto.DriversLicenceNumber;
                            
                            return principalMemberResponseDto;
                        }

                        return findPrincipalMemberResponseDto;
                    }
                    return null;
                }
                catch (Exception exception)
                {
                    _logger.LogError(exception.Message);
                    throw new Exception("Failed to access connection to the backend");
                }
            }
        }

        private FindPrincipalMemberResponseDto SignNatureOfEmployment(
            string accessToken,
            FindPrincipalMemberResponseDto findPrincipalMemberResponseDto)
        {
            List<NatureOfEmployment> findNatureOfEmployment = null;

            try
            {
                findNatureOfEmployment = _findNatureOfEmploymentService.FindNatureOfEmployment(accessToken);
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

    public struct ValidateIdNumberResponseDto
    {
        public bool IsValid { get; set; }
        public string FormattedIdNumber { get; set; }
    }
}