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
using Portal.Accidents.Dtos;
using Portal.Accidents.Services.SubmitAccidentDetails;
using Portal.Claims.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.GenerateOtpNumbersService;
using Portal.Services.SendEmails;
using Portal.Services.SendEmails.Dtos;
using Portal.Services.SendSms;
using Portal.Services.SendSms.Dtos;

namespace Portal.Accidents.Services.SubmitAccidentDetails
{
    public class SaveAPWCSClaimVerificationCodeService : ISaveAPWCSClaimVerificationCodeService
    {
        private readonly AppDbContext _appDbContext;
        private readonly ISendSmsService _sendSmsService;
        private readonly ISendEmailService _sendEmailService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<SaveAPWCSClaimVerificationCodeService> _logger;
        private readonly IGenerateOtpNumberService _generateOtpNumberService;

        public SaveAPWCSClaimVerificationCodeService(
            AppDbContext appDbContext,
            ISendSmsService sendSmsService,
            ISendEmailService sendEmailService,
            IHttpContextAccessor httpContextAccessor,
            ILogger<SaveAPWCSClaimVerificationCodeService> logger,
            IGenerateOtpNumberService generateOtpNumberService)
        {
            _appDbContext = appDbContext;
            _sendSmsService = sendSmsService;
            _sendEmailService = sendEmailService;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _generateOtpNumberService = generateOtpNumberService;
        }

        public async Task<ApiResponseDto<ClaimVerificationOtpResponseDto>> SaveClaimVerificationOtpAsync(
            string beneficiaryDetails)
        {
            ClaimVerificationOtpRequestDto claimVerificationOtpRequestDto =
                PrepareAPWCSClaimVerificationOtpRequest(beneficiaryDetails);
            ISession session = _httpContextAccessor.HttpContext?.Session;

            try
            {
                await using DbCommand dbCommand = _appDbContext.Database.GetDbConnection().CreateCommand();

                string oneTimePassword = claimVerificationOtpRequestDto.OneTimePassword;
                string claimReason = session?.GetString("ClaimReason"); // APWCS uses different session key

                if (claimReason is null)
                {
                    claimReason = "Accident"; // Default for APWCS
                }

                dbCommand.CommandText = "[SelfServicePortal].[uspInsertClaimOtpVerification]";
                dbCommand.CommandType = CommandType.StoredProcedure;

                // APWCS claim type mapping (different from POBS)
                string claimTypeCode = MapAPWCSClaimType(claimReason);

                dbCommand.Parameters.Add(new SqlParameter("@ClaimType", SqlDbType.NVarChar, 10)
                { Value = claimTypeCode });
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

                // Send SMS
                await _sendSmsService.SendSms(new SendSmsRequestDto
                {
                    Username = claimVerificationOtpRequestDto.PhoneNumber,
                    SmsMessage = "Your NSSA APWCS Portal verification code is " + oneTimePassword,
                    BatchNumber = claimVerificationOtpRequestDto.PhoneNumber + claimVerificationOtpRequestDto.ClaimantIdNumber,
                    MessageSource = "APWCS Portal",
                    MessageProcess = "APWCS Claim verification Code",
                    SendingOutTime = null,
                    BusinessPartnerNumber = claimVerificationOtpRequestDto.ContributorBpNumber,
                    DestinationMobileNumber = claimVerificationOtpRequestDto.PhoneNumber
                });

                // Get contact details for email from session (APWCS stores this differently)
                string contactDetailsJson = session?.GetString("ContactDetails");
                if (!string.IsNullOrEmpty(contactDetailsJson))
                {
                    var contactDetails = JsonConvert.DeserializeObject<dynamic>(contactDetailsJson);
                    string emailAddress = contactDetails?.Email;

                    if (!string.IsNullOrEmpty(emailAddress))
                    {
                        // Get principal member details for email personalization
                        string preparedClaimJson = session?.GetString("prepared_claim");
                        string recipientName = "Valued Customer";

                        if (!string.IsNullOrEmpty(preparedClaimJson))
                        {
                            var preparedClaim = JsonConvert.DeserializeObject<dynamic>(preparedClaimJson);
                            var principalMember = preparedClaim?.FindPrincipalMemberResponseDto?.PrincipalMemberDetails;
                            if (principalMember != null)
                            {
                                recipientName = $"{principalMember.FirstName} {principalMember.Surname}";
                            }
                        }

                        List<SendEmailRequestDto> sendEmailRequestDtos = new List<SendEmailRequestDto>
                        {
                            new SendEmailRequestDto
                            {
                                CarbonCopyRecipientEmailAddresses = null,
                                RecipientEmailAddresses = new List<string> { emailAddress },
                                EmailSubject = "NSSA APWCS Portal verification code",
                                EmailBody = $"Dear {recipientName},\n\nYour NSSA APWCS Portal verification code is {oneTimePassword}\n\nThis code will expire in 5 minutes.\n\nRegards,\nNSSA Team",
                                RecipientName = recipientName
                            }
                        };

                        await _sendEmailService.SendEmail(sendEmailRequestDtos);
                    }
                }

                // Store APWCS-specific session variables
                session?.SetString("APWCS_ClaimGuid", claimGuid!);
                session?.SetString("APWCS_OneTimePassword", oneTimePassword);
                session?.SetString("APWCS_BeneficiaryPhoneNumber", claimVerificationOtpRequestDto.PhoneNumber);

                return new ApiResponseDto<ClaimVerificationOtpResponseDto>
                {
                    Data = new ClaimVerificationOtpResponseDto
                    {
                        ClaimGuid = claimGuid,
                        OneTimePassword = "******", // Masked for security
                        ExpiryDate = claimVerificationOtpRequestDto.ExpiryDate,
                        ContributorBpNumber = claimVerificationOtpRequestDto.ContributorBpNumber
                    },
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    ResponseMessage = "APWCS claim verification OTP was successfully saved."
                };
            }
            catch (Exception exception)
            {
                string claimantIdNumber = claimVerificationOtpRequestDto.ClaimantIdNumber;
                string errorMessage =
                    $"Error whilst saving APWCS claim verification OTP for claimant with idNumber {claimantIdNumber}";
                _logger.LogError(exception, errorMessage);

                return new ApiResponseDto<ClaimVerificationOtpResponseDto>
                {
                    Data = null,
                    Success = false,
                    ResponseMessage = exception is NullReferenceException
                        ? "Missing required APWCS claim data. Please ensure all steps are completed."
                        : "Failed to save APWCS claim verification OTP. Please try again.",
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }

        private ClaimVerificationOtpRequestDto PrepareAPWCSClaimVerificationOtpRequest(string beneficiaryDetails)
        {
            try
            {
                // Parse APWCS beneficiary details (simpler structure than POBS)
                var apwcsBeneficiary = JsonConvert.DeserializeObject<APWCSBeneficiaryDto>(beneficiaryDetails);

                if (apwcsBeneficiary == null)
                {
                    throw new ArgumentException("Invalid APWCS beneficiary details provided");
                }

                ISession session = _httpContextAccessor.HttpContext?.Session;

                // Validate required fields
                if (string.IsNullOrEmpty(apwcsBeneficiary.beneficiaryIdNumber))
                {
                    throw new NullReferenceException("APWCS beneficiary ID number is required");
                }

                if (string.IsNullOrEmpty(apwcsBeneficiary.beneficiaryMobileNumber))
                {
                    throw new NullReferenceException("APWCS beneficiary mobile number is required");
                }

                if (apwcsBeneficiary.beneficiaryBusinessPartnerNumber <= 0)
                {
                    throw new NullReferenceException("APWCS beneficiary business partner number is required");
                }

                string claimType = string.IsNullOrEmpty(apwcsBeneficiary.claimType)
                    ? "Accident"
                    : apwcsBeneficiary.claimType;

                return new ClaimVerificationOtpRequestDto
                {
                    ClaimType = MapAPWCSClaimType(claimType),
                    ExpiryDate = DateTime.Now.AddMinutes(5),
                    OneTimePassword = _generateOtpNumberService.GenerateOtpNumber(),
                    PhoneNumber = apwcsBeneficiary.beneficiaryMobileNumber,
                    ClaimantIdNumber = apwcsBeneficiary.beneficiaryIdNumber,
                    ContributorBpNumber = apwcsBeneficiary.beneficiaryBusinessPartnerNumber
                };
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize APWCS beneficiary details");
                throw new ArgumentException("Invalid APWCS beneficiary details format", ex);
            }
        }

        private string MapAPWCSClaimType(string claimReason)
        {
            // Map APWCS claim types to database codes
            return claimReason?.ToLower() switch
            {
                "accident" => "ACC",
                "injury" => "INJ",
                "occupational disease" => "OCD",
                "death" => "DTH",
                _ => "ACC" // Default to accident
            };
        }
    }
}
