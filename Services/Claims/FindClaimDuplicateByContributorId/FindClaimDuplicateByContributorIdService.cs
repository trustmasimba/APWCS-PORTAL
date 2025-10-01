using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Portal.Claims.Dtos;
using Portal.Claims.Enums;
using Portal.Services.Claims.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.SendEmails;
using Portal.Services.SendEmails.Dtos;
using Portal.Services.SendSms;
using Portal.Services.SendSms.Dtos;

namespace Portal.Services.Claims.FindClaimDuplicateByContributorId;

public class FindClaimDuplicateByContributorIdService(
    ISendSmsService sendSmsService,
    ISendEmailService sendEmailService,
    IHttpContextAccessor httpContextAccessor,
    IOptions<ApplicationSettings> applicationSettingsOptions,
    ILogger<FindClaimDuplicateByContributorIdService> logger) : IFindClaimDuplicateByContributorIdService
{
    private readonly ApplicationSettings _applicationSettings = applicationSettingsOptions.Value;

    public async Task<ClaimDuplicateResponseDto> FindClaimDuplicateByContributorId(string contributorId)
    {
        try
        {
            string memberApiUrl = _applicationSettings.MemberApiUrl;
            string contributorDuplicateClaimUrl =
                "/api/v1/claims/find-contributor-duplicate-claim?contributorId=" + contributorId;
            string eventTypesEndpoint = string.Concat(memberApiUrl, contributorDuplicateClaimUrl);

            using HttpClient httpClient = new();

            HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(eventTypesEndpoint);

            if (httpResponseMessage.IsSuccessStatusCode)
            {
                ISession session = httpContextAccessor.HttpContext!.Session;
                string responseData = await httpResponseMessage.Content.ReadAsStringAsync();
                ClaimDuplicateResponseDto claimDuplicateResponseDto = 
                    JsonConvert.DeserializeObject<ClaimDuplicateResponseDto>(responseData);

                if (claimDuplicateResponseDto.StatusCode.Equals(StatusCodes.Status200OK))
                {
                    claimDuplicateResponseDto.DateCreated = 
                        claimDuplicateResponseDto.ClaimDuplicate.DateCaptured.ToString("d MMMM yyyy HH:mm:ss")
                            .ToUpper();
                    claimDuplicateResponseDto.ClaimDuplicate.ReasonForClaim = 
                        claimDuplicateResponseDto.ClaimDuplicate.ReasonForClaim is null
                            ? " "
                            : claimDuplicateResponseDto.ClaimDuplicate.ReasonForClaim.ToUpper();
                    
                    long referenceNumber = claimDuplicateResponseDto.ClaimDuplicate.CalculationReference;
                    string phoneNumber = session.GetString(ClaimSessionVariables.BeneficiaryPhoneNumber);
                    string emailBody = "Your claim was successfully submitted to NSSA with reference number " +
                                       referenceNumber;
                    
                    await sendSmsService.SendSms(new SendSmsRequestDto
                    {
                        Username = phoneNumber,
                        SmsMessage = emailBody,
                        BatchNumber = phoneNumber + DateTime.Now.Millisecond,
                        MessageSource = "Portal",
                        MessageProcess = "Claim Submission Message",
                        SendingOutTime = null,
                        BusinessPartnerNumber = 0,
                        DestinationMobileNumber = phoneNumber
                    });
                    
                    await SendSuccessEmail(session, referenceNumber);
                }
                return claimDuplicateResponseDto;
            }

            return new ClaimDuplicateResponseDto
            {
                ClaimDuplicate = null,
                StatusCode = StatusCodes.Status500InternalServerError,
                ResponseMessage = "Error occurred whilst searching for claim duplicate."
            };
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            return new ClaimDuplicateResponseDto
            {
                ClaimDuplicate = null,
                StatusCode = StatusCodes.Status500InternalServerError,
                ResponseMessage = "Error occurred whilst searching for claim duplicate."
            };
        }
    }

    private async Task SendSuccessEmail(ISession session, long referenceNumber)
    {
        string nonMemberClaimHeaderString = session.GetString(ClaimSessionVariables.NonMemberClaim);
        NonMemberClaimHeaderRequestDto nonMemberClaimHeaderRequestDto =
            JsonConvert.DeserializeObject<NonMemberClaimHeaderRequestDto>(nonMemberClaimHeaderString!);

        BeneficiaryPersonDto beneficiaryPersonDto = nonMemberClaimHeaderRequestDto.BeneficiaryPersonDtos[0];
        string emailAddress = beneficiaryPersonDto.EmailAddress;

        if (!string.IsNullOrEmpty(emailAddress))
        {
            List<SendEmailRequestDto> sendEmailRequestDtos = [new SendEmailRequestDto
            {
                EmailSubject = "NSSA Claims Submission",
                CarbonCopyRecipientEmailAddresses = null,
                RecipientEmailAddresses = [emailAddress],
                RecipientName = beneficiaryPersonDto.FirstName + " " + beneficiaryPersonDto.Surname,
                EmailBody = "Your claim was successfully submitted to NSSA with reference number " + referenceNumber
            }];

            await sendEmailService.SendEmail(sendEmailRequestDtos);
        }
    }
}