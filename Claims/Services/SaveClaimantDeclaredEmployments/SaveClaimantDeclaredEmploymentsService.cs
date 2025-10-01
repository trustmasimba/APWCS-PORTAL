using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Portal.Claims.Dtos;
using Portal.Claims.Enums;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Portal.Services.PrincipalMember.Dtos;

namespace Portal.Claims.Services.SaveClaimantDeclaredEmployments;

public class SaveClaimantDeclaredEmploymentsService(
    AppDbContext appDbContext,
    IHttpContextAccessor httpContextAccessor,
    ILogger<SaveClaimantDeclaredEmploymentsService> logger) : ISaveClaimantDeclaredEmploymentsService
{
    public async Task<ApiResponseDto<long>> SaveClaimantDeclaredEmployments(
        NonMemberClaimHeaderRequestDto nonMemberClaimHeaderRequestDto)
    {
        List<EmploymentDeclaration> employmentDeclarations = PrepareClaimantDeclaredEmployments(nonMemberClaimHeaderRequestDto);
        try
        {
            List<int> rowsAffectedValues = [];
            
            string beneficiaryIdNumber = nonMemberClaimHeaderRequestDto.BeneficiaryPersonDtos[0].IdNumber;

            foreach (EmploymentDeclaration employmentDeclaration in employmentDeclarations)
            {
                string ssrNumber = employmentDeclaration.SsrNumber;

                await using DbCommand dbCommand = appDbContext.Database.GetDbConnection().CreateCommand();
                
                dbCommand.CommandText = "[SelfServicePortal].[uspInsertEmploymentDeclarations]";

                dbCommand.CommandType = CommandType.StoredProcedure;

                dbCommand.Parameters.Add(new SqlParameter("@MemberIdNumber", SqlDbType.NVarChar, 50)
                    { Value = employmentDeclaration.MemberIdNumber });
                dbCommand.Parameters.Add(new SqlParameter("@SSNNumber", SqlDbType.NVarChar, 20)
                    { Value = employmentDeclaration.SsnNumber });
                dbCommand.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100)
                    { Value = employmentDeclaration.FirstName });
                dbCommand.Parameters.Add(new SqlParameter("@Surname", SqlDbType.NVarChar, 100)
                    { Value = employmentDeclaration.Surname });
                dbCommand.Parameters.Add(new SqlParameter("@DateOfBirth", SqlDbType.DateTime)
                    { Value = employmentDeclaration.DateOfBirth });
                dbCommand.Parameters.Add(new SqlParameter("@NameOfEmployer", SqlDbType.VarChar, 100)
                    { Value = employmentDeclaration.NameOfEmployer });
                dbCommand.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.VarChar, 100)
                    { Value = ssrNumber });
                dbCommand.Parameters.Add(new SqlParameter("@ReferenceNumber", SqlDbType.BigInt)
                    { Value = employmentDeclaration.ReferenceNumber });
                dbCommand.Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime)
                    { Value = employmentDeclaration.FromDate });
                dbCommand.Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime)
                    { Value = employmentDeclaration.ToDate });
                dbCommand.Parameters.Add(new SqlParameter("@Currency", SqlDbType.NVarChar, 6)
                    { Value = employmentDeclaration.Currency });
                dbCommand.Parameters.Add(new SqlParameter("@CauseOfClaim", SqlDbType.NVarChar, 50)
                    { Value = employmentDeclaration.CauseOfClaim });
                dbCommand.Parameters.Add(new SqlParameter("@LastSalary", SqlDbType.Money)
                    { Value = employmentDeclaration.LastSalary });
                dbCommand.Parameters.Add(new SqlParameter("@Username", SqlDbType.VarChar, 120)
                    { Value = employmentDeclaration.Username });
                dbCommand.Parameters.Add(new SqlParameter("@CreationSource", SqlDbType.VarChar, 4)
                    { Value = employmentDeclaration.CreationSource });

                dbCommand.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int)
                    { Direction = ParameterDirection.Output });
                dbCommand.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt)
                    { Direction = ParameterDirection.Output });
                dbCommand.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 200)
                    { Direction = ParameterDirection.Output });

                if (dbCommand.Connection != null && dbCommand.Connection.State != ConnectionState.Open)
                    await dbCommand.Connection.OpenAsync();

                await dbCommand.ExecuteNonQueryAsync();
                    
                int rowsAffected = dbCommand.Parameters["@RowsAffected"].Value is not DBNull
                    ? Convert.ToInt32(dbCommand.Parameters["@RowsAffected"].Value)
                    : 0;
                    
                rowsAffectedValues.Add(rowsAffected);
            }
            
            if (rowsAffectedValues.All(e => e != 1))
            {
                logger.LogInformation("Failed to save declared employments for IDNumber: " + beneficiaryIdNumber);
                return new ApiResponseDto<long>
                {
                    Data = 0,
                    Success = false,
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ResponseMessage = "Failed to save declared employments for IDNumber " + beneficiaryIdNumber
                };
            }

            logger.LogInformation("Successfully logged declared employments for IDNumber: " + beneficiaryIdNumber);
            return new ApiResponseDto<long>
            {
                Success = true,
                StatusCode = StatusCodes.Status200OK,
                Data = nonMemberClaimHeaderRequestDto.CalculationReference,
                ResponseMessage = "Successfully saved declared employments for IDNumber " + beneficiaryIdNumber
            };
        }
        catch (Exception exception)
        {
            string errorMessage = "Error occurred whilst saving declared employments.";
            logger.LogInformation(errorMessage);
            logger.LogError(exception.Message);

            return new ApiResponseDto<long>
            {
                Data = 0,
                Success = false,
                ResponseMessage = errorMessage,
                StatusCode = StatusCodes.Status500InternalServerError
            };
        }
    }

    private List<EmploymentDeclaration> PrepareClaimantDeclaredEmployments(
        NonMemberClaimHeaderRequestDto nonMemberClaimHeaderRequestDto)
    {
        if (httpContextAccessor.HttpContext is null)
            throw new NullReferenceException("Context Accessor object could not be found.");
        
        ISession session = httpContextAccessor.HttpContext.Session;

        string employmentDetailsDtosString = session.GetString(ClaimSessionVariables.EmploymentDeclarationsDetails);
        
        if (employmentDetailsDtosString is null)
            throw new NullReferenceException("Employment Details object could not be found.");

        string stringifiedPrincipalMember = session.GetString(ClaimSessionVariables.PrincipalMember);
        if (stringifiedPrincipalMember is null)
            throw new NullReferenceException("Principal Member object could not be found.");

        string claimReason = session.GetString(ClaimSessionVariables.ClaimReason); 

        FindPrincipalMemberResponseDto findPrincipalMemberResponseDto =
            JsonConvert.DeserializeObject<FindPrincipalMemberResponseDto>(stringifiedPrincipalMember);

        List<EmploymentDeclaration> employmentDeclarations = [];
        try
        {
            List<EmploymentDeclarationDto> employmentDeclarationDtos = employmentDetailsDtosString.Equals(string.Empty)
                ? []
                : ConvertStringToEmploymentDeclarations(employmentDetailsDtosString);
            
            employmentDeclarations.AddRange(employmentDeclarationDtos.Select(employmentDeclarationDto => 
                new EmploymentDeclaration
                {
                    Currency = "ZWG",
                    CreationSource = "Portal",
                    CauseOfClaim = claimReason,
                    ToDate = employmentDeclarationDto.EndDate,
                    FromDate = employmentDeclarationDto.StartDate,
                    SsrNumber = employmentDeclarationDto.SsrNumber,
                    LastSalary = nonMemberClaimHeaderRequestDto.LastSalary,
                    NameOfEmployer = employmentDeclarationDto.EmployerName,
                    MemberIdNumber = nonMemberClaimHeaderRequestDto.ContributorIdNumber,
                    ReferenceNumber = nonMemberClaimHeaderRequestDto.CalculationReference,
                    Surname = findPrincipalMemberResponseDto.PrincipalMemberDetails.Surname,
                    FirstName = findPrincipalMemberResponseDto.PrincipalMemberDetails.FirstName,
                    DateOfBirth = findPrincipalMemberResponseDto.PrincipalMemberDetails.BirthDate,
                    SsnNumber = nonMemberClaimHeaderRequestDto.BeneficiaryPersonDtos[0].SsnNumber,
                    Username = nonMemberClaimHeaderRequestDto.BeneficiaryPersonDtos[0].MobilePhone,
                }
            ));
        }
        catch (Exception exception)
        {
            logger.LogError("Error occurred with details: {Message}", exception.Message);
            throw;
        }
        return employmentDeclarations;
    }

    private List<EmploymentDeclarationDto> ConvertStringToEmploymentDeclarations(string employmentDetailsDtosString)
    {
        List<EmploymentDeclarationDto> employmentDeclarations = new ();
        dynamic definition = new[] { new { endDate = "", startDate = "", ssrNumber = "", employerName = "" }}.ToList();
        
        dynamic employmentsObjects = JsonConvert.DeserializeAnonymousType(employmentDetailsDtosString, definition);
        
        if (employmentsObjects is null)
            throw new NullReferenceException("Employment Details object could not be found.");
        
        foreach (dynamic employmentObject in employmentsObjects)
        {
            string endDate = employmentObject.endDate; 
            string startDate = employmentObject.startDate; 
            string ssrNumber = employmentObject.ssrNumber; 
            string employerName = employmentObject.employerName;
            
            DateTime convertedEndDate = string.IsNullOrEmpty(endDate) 
                ? new DateTime(9999, 12, 31) 
                : DateTime.ParseExact(endDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            
            DateTime convertedStartDate = string.IsNullOrEmpty(endDate) 
                ? new DateTime(9999, 12, 31) 
                : DateTime.ParseExact(startDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            
            employmentDeclarations.Add(new EmploymentDeclarationDto
            {
                SsrNumber = ssrNumber,
                EndDate = convertedEndDate,
                EmployerName = employerName,
                StartDate = convertedStartDate
            });
        }
        
        return employmentDeclarations;
    }
}