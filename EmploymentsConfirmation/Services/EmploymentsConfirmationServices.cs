using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.EmploymentsConfirmation.Models;

namespace Portal.EmploymentsConfirmation.Services
{
    public class EmploymentsConfirmationServices : IEmploymentsConfirmationServices
    {
        private readonly AppDbContext _context;
        private readonly string _connectionString;

        public EmploymentsConfirmationServices(AppDbContext context)
        {
            _context = context;
            _connectionString = context.Database.GetConnectionString();
        }

        public async Task<List<EmploymentsConfirmationDto>> GetPendingEmploymentsConfirmationBySSRNumberAsync(string ssrNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(ssrNumber))
                {
                    return new List<EmploymentsConfirmationDto>();
                }

                // Get pending employment DECLARATIONS that need to be confirmed
                List<EmploymentsConfirmationDto> employmentsConfirmationDtos = await _context.EmploymentsConfirmationDtos
                    .FromSqlRaw<EmploymentsConfirmationDto>(
                        "EXEC [SelfServicePortal].[uspGetPendingEmploymentDeclarationsBySSRNumber] @SsrNumber = {0}",
                        ssrNumber)
                    .ToListAsync();

                return employmentsConfirmationDtos;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<EmploymentsConfirmationResult> UpdateEmploymentsConfirmationAsync(EmploymentsConfirmationModel model)
        {
            if (model == null)
            {
                return new EmploymentsConfirmationResult
                {
                    Success = false,
                    ErrorMessage = "Model cannot be null",
                    ErrorNumber = -1,
                    RowsAffected = 0,
                    ReturnValue = -1,
                    GeneratedReferenceNumber = 0
                };
            }

            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                const string checkProcedureQuery = @"
                    SELECT COUNT(*) 
                    FROM sys.procedures p
                    INNER JOIN sys.schemas s ON p.schema_id = s.schema_id
                    WHERE s.name = 'SelfServicePortal' AND p.name = 'uspInsertEmploymentConfirmationAccept'";

                var procedureExists = await connection.QuerySingleAsync<int>(checkProcedureQuery);

                if (procedureExists == 0)
                {
                    return new EmploymentsConfirmationResult
                    {
                        Success = false,
                        ErrorMessage = "Stored procedure [SelfServicePortal].[uspInsertEmploymentConfirmationAccept] does not exist",
                        ErrorNumber = -404,
                        RowsAffected = 0,
                        ReturnValue = -1,
                        GeneratedReferenceNumber = 0
                    };
                }

                const string procedureName = "[SelfServicePortal].[uspInsertEmploymentConfirmationAccept]";

                // Prepare and clean parameters
                var memberIdNumber = (model.MemberIdNumber ?? "").Trim();
                if (memberIdNumber.Length > 50) memberIdNumber = memberIdNumber.Substring(0, 50);

                var ssnNumber = (model.SSNNumber ?? model.MemberIdNumber ?? "N/A").Trim();
                if (ssnNumber.Length > 20) ssnNumber = ssnNumber.Substring(0, 20);

                var firstName = (model.Firstname ?? "Portal").Trim();
                if (firstName.Length > 100) firstName = firstName.Substring(0, 100);

                var surname = (model.Surname ?? "User").Trim();
                if (surname.Length > 100) surname = surname.Substring(0, 100);

                var nameOfEmployer = (model.NameOfEmployer ?? "").Trim();
                if (nameOfEmployer.Length > 100) nameOfEmployer = nameOfEmployer.Substring(0, 100);

                var ssrNumber = (model.SSRNumber ?? "").Trim();
                if (ssrNumber.Length > 20) ssrNumber = ssrNumber.Substring(0, 20);

                var currency = (model.Currency ?? "").Trim();
                if (currency.Length > 6) currency = currency.Substring(0, 6);

                var causeOfClaim = (model.CauseOfClaim ?? "Employment Confirmation").Trim();
                if (causeOfClaim.Length > 50) causeOfClaim = causeOfClaim.Substring(0, 50);

                var userName = (model.UserName ?? "System").Trim();
                if (userName.Length > 120) userName = userName.Substring(0, 120);

                var creationSource = (model.CreationSource ?? "PORTAL").Trim();
                if (creationSource.Length > 4) creationSource = creationSource.Substring(0, 4);

                var parameters = new DynamicParameters();

                // Add parameters in exact order matching uspInsertEmploymentConfirmationAccept procedure
                parameters.Add("@ReferenceNumber", model.ReferenceNumber, DbType.Int64, ParameterDirection.Input);
                parameters.Add("@MemberIdNumber", memberIdNumber, DbType.String, ParameterDirection.Input, 50);
                parameters.Add("@SSNNumber", ssnNumber, DbType.String, ParameterDirection.Input, 20);
                parameters.Add("@FirstName", firstName, DbType.String, ParameterDirection.Input, 100);
                parameters.Add("@Surname", surname, DbType.String, ParameterDirection.Input, 100);
                parameters.Add("@DateOfBirth", model.DateOfBirth ?? new DateTime(1900, 1, 1), DbType.DateTime, ParameterDirection.Input);
                parameters.Add("@NameOfEmployer", nameOfEmployer, DbType.String, ParameterDirection.Input, 100);
                parameters.Add("@SSRNumber", ssrNumber, DbType.String, ParameterDirection.Input, 20);
                parameters.Add("@FromDate", model.FromDate ?? DateTime.Now, DbType.DateTime, ParameterDirection.Input);
                parameters.Add("@ToDate", model.ToDate, DbType.DateTime, ParameterDirection.Input);
                parameters.Add("@Currency", currency, DbType.String, ParameterDirection.Input, 6);
                parameters.Add("@LastSalary", model.LastSalary ?? 0, DbType.Decimal, ParameterDirection.Input);
                parameters.Add("@CauseOfClaim", causeOfClaim, DbType.String, ParameterDirection.Input, 50);
                parameters.Add("@UserName", userName, DbType.String, ParameterDirection.Input, 120);
                parameters.Add("@CreationSource", creationSource, DbType.String, ParameterDirection.Input, 4);

                // Add output parameters
                parameters.Add("@RowsAffected", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@ErrorNumber", dbType: DbType.Int64, direction: ParameterDirection.Output);
                parameters.Add("@ErrorMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                // Execute the stored procedure
                var affectedRows = await connection.ExecuteAsync(
                    procedureName,
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 60
                );

                // Retrieve output parameters
                var rowsAffected = parameters.Get<int>("@RowsAffected");
                var errorNumber = parameters.Get<long>("@ErrorNumber");
                var errorMessage = parameters.Get<string>("@ErrorMessage");

                // Create result object
                var result = new EmploymentsConfirmationResult
                {
                    RowsAffected = rowsAffected,
                    ErrorNumber = errorNumber,
                    ErrorMessage = errorMessage,
                    ReturnValue = 0,
                    Success = rowsAffected > 0 && errorNumber == 0,
                    GeneratedReferenceNumber = model.ReferenceNumber // Return the input reference number
                };

                return result;
            }
            catch (SqlException sqlEx)
            {
                return new EmploymentsConfirmationResult
                {
                    Success = false,
                    ErrorMessage = $"Database error: {sqlEx.Message}",
                    ErrorNumber = sqlEx.Number,
                    RowsAffected = 0,
                    ReturnValue = -1,
                    GeneratedReferenceNumber = model?.ReferenceNumber ?? 0
                };
            }
            catch (Exception ex)
            {
                return new EmploymentsConfirmationResult
                {
                    Success = false,
                    ErrorMessage = $"Service error: {ex.Message}",
                    ErrorNumber = -3,
                    RowsAffected = 0,
                    ReturnValue = -1,
                    GeneratedReferenceNumber = model?.ReferenceNumber ?? 0
                };
            }
        }

        // UPDATED METHOD: Decline Employment Confirmation with Reference Number support
        public async Task<EmploymentsConfirmationResult> DeclineEmploymentConfirmationAsync(long? referenceNumber, string memberIdNumber, string nameOfEmployer, DateTime fromDate, string ssrNumber, string userName)
        {
            if (string.IsNullOrEmpty(memberIdNumber) || string.IsNullOrEmpty(nameOfEmployer) || string.IsNullOrEmpty(userName))
            {
                return new EmploymentsConfirmationResult
                {
                    Success = false,
                    ErrorMessage = "Required parameters cannot be null or empty",
                    ErrorNumber = -1,
                    RowsAffected = 0,
                    ReturnValue = -1,
                    GeneratedReferenceNumber = referenceNumber ?? 0
                };
            }

            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                const string checkProcedureQuery = @"
                    SELECT COUNT(*) 
                    FROM sys.procedures p
                    INNER JOIN sys.schemas s ON p.schema_id = s.schema_id
                    WHERE s.name = 'SelfServicePortal' AND p.name = 'uspInsertEmploymentConfirmationDecline'";

                var procedureExists = await connection.QuerySingleAsync<int>(checkProcedureQuery);

                if (procedureExists == 0)
                {
                    return new EmploymentsConfirmationResult
                    {
                        Success = false,
                        ErrorMessage = "Stored procedure [SelfServicePortal].[uspInsertEmploymentConfirmationDecline] does not exist",
                        ErrorNumber = -404,
                        RowsAffected = 0,
                        ReturnValue = -1,
                        GeneratedReferenceNumber = referenceNumber ?? 0
                    };
                }

                const string procedureName = "[SelfServicePortal].[uspInsertEmploymentConfirmationDecline]";

                // Prepare and clean parameters
                var cleanMemberIdNumber = memberIdNumber.Trim();
                if (cleanMemberIdNumber.Length > 50) cleanMemberIdNumber = cleanMemberIdNumber.Substring(0, 50);

                var cleanNameOfEmployer = nameOfEmployer.Trim();
                if (cleanNameOfEmployer.Length > 100) cleanNameOfEmployer = cleanNameOfEmployer.Substring(0, 100);

                var cleanSsrNumber = ssrNumber?.Trim() ?? "";
                if (cleanSsrNumber.Length > 20) cleanSsrNumber = cleanSsrNumber.Substring(0, 20);

                var cleanUserName = userName.Trim();
                if (cleanUserName.Length > 120) cleanUserName = cleanUserName.Substring(0, 120);

                var parameters = new DynamicParameters();

                // Add parameters in exact order matching uspInsertEmploymentConfirmationDecline procedure
                if (referenceNumber.HasValue && referenceNumber.Value > 0)
                {
                    parameters.Add("@ReferenceNumber", referenceNumber.Value, DbType.Int64, ParameterDirection.Input);
                }
                parameters.Add("@MemberIdNumber", cleanMemberIdNumber, DbType.String, ParameterDirection.Input, 50);
                parameters.Add("@NameOfEmployer", cleanNameOfEmployer, DbType.String, ParameterDirection.Input, 100);
                parameters.Add("@FromDate", fromDate, DbType.DateTime, ParameterDirection.Input);
                parameters.Add("@SSRNumber", cleanSsrNumber, DbType.String, ParameterDirection.Input, 20);
                parameters.Add("@UserName", cleanUserName, DbType.String, ParameterDirection.Input, 120);

                // Add output parameters
                parameters.Add("@RowsAffected", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@ErrorNumber", dbType: DbType.Int64, direction: ParameterDirection.Output);
                parameters.Add("@ErrorMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                // Execute the stored procedure
                var affectedRows = await connection.ExecuteAsync(
                    procedureName,
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 60
                );

                // Retrieve output parameters
                var rowsAffected = parameters.Get<int>("@RowsAffected");
                var errorNumber = parameters.Get<long>("@ErrorNumber");
                var errorMessage = parameters.Get<string>("@ErrorMessage");

                // Create result object
                var result = new EmploymentsConfirmationResult
                {
                    RowsAffected = rowsAffected,
                    ErrorNumber = errorNumber,
                    ErrorMessage = errorMessage,
                    ReturnValue = 0,
                    Success = rowsAffected > 0 && errorNumber == 0,
                    GeneratedReferenceNumber = referenceNumber ?? 0
                };

                return result;
            }
            catch (SqlException sqlEx)
            {
                return new EmploymentsConfirmationResult
                {
                    Success = false,
                    ErrorMessage = $"Database error: {sqlEx.Message}",
                    ErrorNumber = sqlEx.Number,
                    RowsAffected = 0,
                    ReturnValue = -1,
                    GeneratedReferenceNumber = referenceNumber ?? 0
                };
            }
            catch (Exception ex)
            {
                return new EmploymentsConfirmationResult
                {
                    Success = false,
                    ErrorMessage = $"Service error: {ex.Message}",
                    ErrorNumber = -3,
                    RowsAffected = 0,
                    ReturnValue = -1,
                    GeneratedReferenceNumber = referenceNumber ?? 0
                };
            }
        }
    }
}