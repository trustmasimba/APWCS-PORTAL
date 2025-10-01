using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portal.Claims.Dtos;
using Portal.Claims.Enums;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Claims.Services.VerifyClaimVerificationCode;

public class VerifyClaimVerificationCodeService(
    AppDbContext appDbContext,
    IHttpContextAccessor httpContextAccessor,
    ILogger<VerifyClaimVerificationCodeService> logger) : IVerifyClaimVerificationCodeService
{
    public async Task<ApiResponseDto<VerificationCodeResponseDto>> VerifyClaimVerificationCodeAsync(
        string enteredOneTimePassword)
    {
        ISession session = httpContextAccessor.HttpContext?.Session;
        
        string oneTimePassword = session?.GetString(ClaimSessionVariables.OneTimePassword);

        if (oneTimePassword is null)
        {
            oneTimePassword = session?.GetString("APWCS_OneTimePassword");
        }
        // Similarly for ClaimGuid
        string claimGuid = session?.GetString(ClaimSessionVariables.ClaimGuid);
        if (claimGuid is null)
        {
            claimGuid = session?.GetString("APWCS_ClaimGuid");
        }

        if (oneTimePassword is null)
        {
            throw new NullReferenceException("Session variable OneTimePassword was not found.");
        }

        bool isVerified = oneTimePassword.Equals(enteredOneTimePassword);

        if (isVerified)
            try
            {
                await using DbCommand dbCommand = appDbContext.Database.GetDbConnection().CreateCommand();

                dbCommand.CommandText = "[SelfServicePortal].[uspVerifyClaimOtp]";
                dbCommand.CommandType = CommandType.StoredProcedure;

                dbCommand.Parameters.Add(new SqlParameter("@ClaimGuid", SqlDbType.UniqueIdentifier)
                    { Value = Guid.Parse(claimGuid!) });
                dbCommand.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.NVarChar, 20)
                    { Value = "Portal" });

                dbCommand.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int)
                    { Direction = ParameterDirection.Output });
                dbCommand.Parameters.Add(new SqlParameter("@Message", SqlDbType.NVarChar, 200)
                    { Direction = ParameterDirection.Output });
                dbCommand.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.Int)
                    { Direction = ParameterDirection.Output });
                dbCommand.Parameters.Add(new SqlParameter("@Reference", SqlDbType.BigInt)
                    { Direction = ParameterDirection.Output });

                if (dbCommand.Connection != null && dbCommand.Connection.State != ConnectionState.Open)
                    await dbCommand.Connection.OpenAsync();

                await dbCommand.ExecuteNonQueryAsync();

                long rowsAffected = dbCommand.Parameters["@RowsAffected"].Value is not DBNull
                    ? Convert.ToInt64(dbCommand.Parameters["@RowsAffected"].Value)
                    : 0;
                long referenceNumber = dbCommand.Parameters["@Reference"].Value is not DBNull
                    ? Convert.ToInt64(dbCommand.Parameters["@Reference"].Value)
                    : 0;

                if (rowsAffected > 0)
                {
                    session.SetString(ClaimSessionVariables.ReferenceNumber, referenceNumber.ToString());

                    return new ApiResponseDto<VerificationCodeResponseDto>
                    {
                        Success = true,
                        StatusCode = StatusCodes.Status200OK,
                        Data = new VerificationCodeResponseDto
                        {
                            IsVerified = true,
                            ReferenceNumber = referenceNumber
                        },
                        ResponseMessage = "Claim verification code was successfully verified."
                    };
                }

                logger.LogError("Failed to update the Claim verification code with Guid " + claimGuid);
                return new ApiResponseDto<VerificationCodeResponseDto>
                {
                    Data = new VerificationCodeResponseDto
                    {
                        ReferenceNumber = 0,
                        IsVerified = false
                    },
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "Error occurred whilst verifying your code."
                };
            }
            catch (Exception exception)
            {
                string errorMessage = "Error whilst verifying claim verification code for Guid " + claimGuid;
                logger.LogError(exception.Message);
                logger.LogInformation(errorMessage);

                return new ApiResponseDto<VerificationCodeResponseDto>
                {
                    Data = new VerificationCodeResponseDto
                    {
                        ReferenceNumber = 0,
                        IsVerified = false
                    },
                    Success = false,
                    ResponseMessage = exception is NullReferenceException
                        ? exception.Message
                        : "Failed to verify claim verification code for ClaimGuid " + claimGuid,
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        return new ApiResponseDto<VerificationCodeResponseDto>
        {
            Data = new VerificationCodeResponseDto
            {
                ReferenceNumber = 0,
                IsVerified = false
            },
            Success = false,
            StatusCode = StatusCodes.Status500InternalServerError,
            ResponseMessage = "You entered a wrong verification code."
        };
    }
}
