using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Portal.Claims.Dtos;
using Portal.Claims.Enums;
using Portal.Claims.Services.ResolveBeneficiaryData;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.GenerateOtpNumbersService;
using Portal.Services.PrincipalMember.Dtos;
using Portal.Services.SendEmails;
using Portal.Services.SendEmails.Dtos;
using Portal.Services.SendSms;
using Portal.Services.SendSms.Dtos;

namespace Portal.Claims.Services.SaveClaimVerificationCode;

public class SaveClaimVerificationCodeService(
    AppDbContext appDbContext,
    ISendSmsService sendSmsService,
    ISendEmailService sendEmailService,
    IHttpContextAccessor httpContextAccessor,
    ILogger<SaveClaimVerificationCodeService> logger,
    IResolveBeneficiaryDataService resolveBeneficiaryDataService,
    IGenerateOtpNumberService generateOtpNumberService) : ISaveClaimVerificationCodeService
{
    public async Task<ApiResponseDto<ClaimVerificationOtpResponseDto>> SaveClaimVerificationOtpAsync(
        string beneficiaryDetails)
    {
        ClaimVerificationOtpRequestDto claimVerificationOtpRequestDto =
            PrepareClaimVerificationOtpRequest(beneficiaryDetails);
        ISession session = httpContextAccessor.HttpContext?.Session;

        try
        {
            await using DbCommand dbCommand = appDbContext.Database.GetDbConnection().CreateCommand();

            string oneTimePassword = claimVerificationOtpRequestDto.OneTimePassword;
            string claimReason = session?.GetString(ClaimSessionVariables.ClaimReason);

            if (claimReason is null)
            {
                throw new Exception("Claim reason is required");
            }

            dbCommand.CommandText = "[SelfServicePortal].[uspInsertClaimOtpVerification]";
            dbCommand.CommandType = CommandType.StoredProcedure;

            dbCommand.Parameters.Add(new SqlParameter("@ClaimType", SqlDbType.NVarChar, 10)
                { Value = claimReason.Equals("Invalidity") ? "NIP" : claimReason.Equals("Death") ? "NFG" : "NRP" });
            dbCommand.Parameters.Add(new SqlParameter("@ClaimantIdNumber", SqlDbType.NVarChar, 20)
                { Value = claimVerificationOtpRequestDto.ClaimantIdNumber });
            dbCommand.Parameters.Add(new SqlParameter("@PhoneNumber", SqlDbType.NVarChar, 20)
                { Value = claimVerificationOtpRequestDto.PhoneNumber });
            dbCommand.Parameters.Add(new SqlParameter("@Otp", SqlDbType.NVarChar, 6)
                { Value = claimVerificationOtpRequestDto.OneTimePassword });
            dbCommand.Parameters.Add(new SqlParameter("@ContributorBpNumber", SqlDbType.BigInt)
                { Value = claimVerificationOtpRequestDto.ContributorBpNumber });
            dbCommand.Parameters.Add(new SqlParameter("@Reference", SqlDbType.BigInt)
                { Value = 0 });
            dbCommand.Parameters.Add(new SqlParameter("@ExpiryDate", SqlDbType.DateTime)
                { Value = claimVerificationOtpRequestDto.ExpiryDate });

            dbCommand.Parameters.Add(new SqlParameter("@ClaimGuid", SqlDbType.UniqueIdentifier)
                { Direction = ParameterDirection.Output });

            if (dbCommand.Connection != null && dbCommand.Connection.State != ConnectionState.Open)
                await dbCommand.Connection.OpenAsync();

            await dbCommand.ExecuteNonQueryAsync();

            string claimGuid = dbCommand.Parameters["@ClaimGuid"].Value is not DBNull
                ? Convert.ToString(dbCommand.Parameters["@ClaimGuid"].Value)
                : string.Empty;

            await sendSmsService.SendSms(new SendSmsRequestDto
            {
                Username = claimVerificationOtpRequestDto.PhoneNumber,
                SmsMessage = "Your NSSA claims Portal verification code is " + oneTimePassword,
                BatchNumber = claimVerificationOtpRequestDto.PhoneNumber + claimVerificationOtpRequestDto.ClaimantIdNumber,
                MessageSource = "Portal",
                MessageProcess = "Claim verification Code",
                SendingOutTime = null,
                BusinessPartnerNumber = 0,
                DestinationMobileNumber = claimVerificationOtpRequestDto.PhoneNumber
            });
            
            string nonMemberClaimHeaderString = session.GetString(ClaimSessionVariables.NonMemberClaim);
            NonMemberClaimHeaderRequestDto nonMemberClaimHeaderRequestDto =
                JsonConvert.DeserializeObject<NonMemberClaimHeaderRequestDto>(nonMemberClaimHeaderString!);

            BeneficiaryPersonDto beneficiaryPersonDto = nonMemberClaimHeaderRequestDto.BeneficiaryPersonDtos[0];
            string emailAddress = beneficiaryPersonDto.EmailAddress;

            if (!string.IsNullOrEmpty(emailAddress))
            {
                List<SendEmailRequestDto> sendEmailRequestDtos = [new SendEmailRequestDto
                {
                    CarbonCopyRecipientEmailAddresses = null,
                    RecipientEmailAddresses = [emailAddress],
                    EmailSubject = "NSSA claims Portal verification code",
                    EmailBody = "Your NSSA claims Portal verification code is " + oneTimePassword,
                    RecipientName = beneficiaryPersonDto.FirstName + " " + beneficiaryPersonDto.Surname
                }];

                await sendEmailService.SendEmail(sendEmailRequestDtos);
            }

            session?.SetString(ClaimSessionVariables.ClaimGuid, claimGuid!);
            session?.SetString(ClaimSessionVariables.OneTimePassword, oneTimePassword);
            session?.SetString(ClaimSessionVariables.BeneficiaryPhoneNumber, claimVerificationOtpRequestDto.PhoneNumber);

            return new ApiResponseDto<ClaimVerificationOtpResponseDto>
            {
                Data = new ClaimVerificationOtpResponseDto
                {
                    ClaimGuid = claimGuid,
                    OneTimePassword = "******",
                    ExpiryDate = claimVerificationOtpRequestDto.ExpiryDate,
                    ContributorBpNumber = claimVerificationOtpRequestDto.ContributorBpNumber
                },
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                ResponseMessage = "Claim verification Otp was successfully saved."
            };
        }
        catch (Exception exception)
        {
            string claimantIdNumber = claimVerificationOtpRequestDto.ClaimantIdNumber;
            string errorMessage =
                "Error whilst saving claim verification OTP for claimant with idNumber " + claimantIdNumber;
            logger.LogInformation(errorMessage);
            logger.LogError(exception.Message);

            return new ApiResponseDto<ClaimVerificationOtpResponseDto>
            {
                Data = null,
                Success = false,
                ResponseMessage = exception is NullReferenceException
                    ? exception.Message
                    : "Failed to save claim verification OTP.",
                StatusCode = StatusCodes.Status500InternalServerError
            };
        }
    }

    private ClaimVerificationOtpRequestDto PrepareClaimVerificationOtpRequest(string beneficiaryDetails)
    {
        ResolvedBeneficiaryResponse resolvedBeneficiaryResponse =
            resolveBeneficiaryDataService.ResolveBeneficiaryData(beneficiaryDetails);

        string principalMemberString =
            httpContextAccessor.HttpContext!.Session.GetString(ClaimSessionVariables.PrincipalMember);

        if (string.IsNullOrEmpty(principalMemberString))
            throw new NullReferenceException("Principal member session value not found");

        string claimReasonCodeString =
            httpContextAccessor.HttpContext!.Session.GetString(ClaimSessionVariables.ClaimReasonCode);

        return new ClaimVerificationOtpRequestDto
        {
            ClaimType = claimReasonCodeString,
            ExpiryDate = DateTime.Now.AddMinutes(5),
            OneTimePassword = generateOtpNumberService.GenerateOtpNumber(),
            PhoneNumber = resolvedBeneficiaryResponse.BeneficiaryMobileNumber,
            ClaimantIdNumber = resolvedBeneficiaryResponse.BeneficiaryIdNumber,
            ContributorBpNumber = resolvedBeneficiaryResponse.BeneficiaryBusinessPartnerNumber
        };
    }
}

/*
 * beneficiaryMobileNumber
 * beneficiaryIdNumber
 * beneficiaryBusinessPartnerNumber
 * claimType
*/
