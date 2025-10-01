using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Security.Claims; // Add this for Claims
using Portal.Staff.FactoryInspection.Dtos;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;
using Microsoft.Extensions.Configuration; // Add this for your ApplicationSettings

namespace Portal.Staff.FactoryInspection.Services
{
    public class FactoryService : IFactoryService
    {
        private readonly string _connectionString;
        private readonly ApplicationSettings _applicationSettings; // This should match your existing ApplicationSettings
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FactoryService(IConfiguration configuration,
                     IOptions<ApplicationSettings> applicationSettingsOptions,
                     IHttpContextAccessor httpContextAccessor)
        {
            _connectionString = configuration?.GetConnectionString("NPDbContextConnection");
            _httpContextAccessor = httpContextAccessor;

            // Debug: Check what we received
            if (applicationSettingsOptions?.Value != null)
            {
                _applicationSettings = applicationSettingsOptions.Value;

                // Temporary debug output
                System.Diagnostics.Debug.WriteLine($"ApplicationSettings type: {_applicationSettings.GetType().FullName}");
                System.Diagnostics.Debug.WriteLine($"SessionTimeout: {_applicationSettings.SessionTimeout}");
                System.Diagnostics.Debug.WriteLine($"StaffApiUrl: {_applicationSettings.StaffApiUrl}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("ApplicationSettings is NULL!");
                throw new ArgumentNullException(nameof(applicationSettingsOptions));
            }
        }


        // Helper method to get current logged-in username
        private string GetCurrentUsername()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated == true)
            {
                // Try different claim types for username - being explicit about string conversion
                var nameClaimValue = user.FindFirst(ClaimTypes.Name)?.Value;
                if (!string.IsNullOrEmpty(nameClaimValue))
                    return nameClaimValue;

                var nameIdentifierValue = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(nameIdentifierValue))
                    return nameIdentifierValue;

                var preferredUsernameValue = user.FindFirst("preferred_username")?.Value;
                if (!string.IsNullOrEmpty(preferredUsernameValue))
                    return preferredUsernameValue;

                var nameValue = user.FindFirst("name")?.Value;
                if (!string.IsNullOrEmpty(nameValue))
                    return nameValue;

                var identityName = user.Identity.Name;
                if (!string.IsNullOrEmpty(identityName))
                    return identityName;

                // Try email as fallback
                var emailValue = user.FindFirst(ClaimTypes.Email)?.Value;
                if (!string.IsNullOrEmpty(emailValue))
                    return emailValue;

                return "Unknown User";
            }
            return "Anonymous";
        }

        //// Helper methods to access ApplicationSettings - provide both string and int versions
        //public string GetSessionTimeout() => _applicationSettings.SessionTimeout;
        //public int GetSessionTimeoutAsInt() => int.TryParse(_applicationSettings.SessionTimeout, out var timeout) ? timeout : 600;

        //public string GetSessionExpirationWarning() => _applicationSettings.SessionExpirationWarning;
        //public int GetSessionExpirationWarningAsInt() => int.TryParse(_applicationSettings.SessionExpirationWarning, out var warning) ? warning : 420;

        //public string GetNotificationApiUrl() => _applicationSettings.NotificationApiUrl;
        //public string GetAuthorizationServerUrl() => _applicationSettings.AuthorizationServerUrl;
        //public string GetStaffApiUrl() => _applicationSettings.StaffApiUrl;
        //public string GetMemberApiUrl() => _applicationSettings.MemberApiUrl;
        //public string GetEmployerApiUrl() => _applicationSettings.EmployerApiUrl;
        //public string GetDriveLetter() => _applicationSettings.DriveLetter;

        //private string GetApiUrl(string apiType)
        //{
        //    return apiType switch
        //    {
        //        "Staff" => _applicationSettings.StaffApiUrl,
        //        "Member" => _applicationSettings.MemberApiUrl,
        //        "Employer" => _applicationSettings.EmployerApiUrl,
        //        "WifiAccess" => _applicationSettings.WifiAccessApiUrl,
        //        "Notification" => _applicationSettings.NotificationApiUrl,
        //        _ => _applicationSettings.StaffApiUrl
        //    };
        //}

        // Your existing LookupFactoryAsync method - keeping unchanged
        public async Task<FactorySearchResultDto> LookupFactoryAsync(string certificateNumber, long? businessPartnerNumber)
        {
            var result = new FactorySearchResultDto();

            // 1) Validate at least one key is given
            if (string.IsNullOrWhiteSpace(certificateNumber) && !businessPartnerNumber.HasValue)
            {
                result.ErrorNumber = -1;
                result.ErrorMessage = "Provide either a Factory Certificate Number or a Business Partner Number.";
                return result;
            }

            // 2) If only BP was provided, look up certificate first
            if (string.IsNullOrWhiteSpace(certificateNumber) && businessPartnerNumber.HasValue)
            {
                using (var conn1 = new SqlConnection(_connectionString))
                using (var cmd1 = new SqlCommand(
                    "SELECT TOP 1 FactoryCertificateNumber " +
                    "FROM [FAC].[tblFactories] " +
                    "WHERE FactoryBPNumber = @BPNumber", conn1))
                {
                    cmd1.Parameters.Add(new SqlParameter("@BPNumber", SqlDbType.BigInt)
                    {
                        Value = businessPartnerNumber.Value
                    });
                    await conn1.OpenAsync();
                    var certObj = await cmd1.ExecuteScalarAsync();
                    if (certObj == null || certObj == DBNull.Value)
                    {
                        result.RowsAffected = 0;
                        result.ErrorMessage = "No factory found with that Business Partner Number.";
                        return result;
                    }
                    certificateNumber = certObj as string;
                    result.BusinessPartnerNumber = businessPartnerNumber.Value;
                }
            }

            // 3) Now call the big stored procedure
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("FAC.uspFindFactoryByFactoryCertificateNumber", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // ---- INPUT PARAMETER ----
                cmd.Parameters.Add(new SqlParameter("@FactoryCertificateNumber", SqlDbType.NVarChar, 10)
                {
                    Direction = ParameterDirection.Input,
                    Value = certificateNumber
                });

                // ---- OUTPUT PARAMETERS: must declare them all exactly ----
                cmd.Parameters.Add(new SqlParameter("@FactoryBPNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@PreviousFactoryBPNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@PlanNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@CertificateType", SqlDbType.NVarChar, 10) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@NameOfFactory", SqlDbType.NVarChar, 60) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@FactoryOwnerBPNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@IndustryCode", SqlDbType.NVarChar, 5) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@FactoryStatus", SqlDbType.NVarChar, 30) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@DateOfCommencement", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@DateOfErection", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@DateOfRegistration", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ReceiptNumber", SqlDbType.NVarChar, 30) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@Currency", SqlDbType.NVarChar, 6) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@CurrencyRate", SqlDbType.Decimal) { Precision = 18, Scale = 6, Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@RegistrationFee", SqlDbType.Decimal) { Precision = 18, Scale = 2, Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@InspectorResponsible", SqlDbType.NVarChar, 120) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ReasonForDeclining", SqlDbType.NVarChar, 400) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@MaximumNumberOfEmployees", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@IsFactoryFromInception", SqlDbType.NVarChar, 3) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ConversionDate", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@IsCompliantWithAct", SqlDbType.NVarChar, 3) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@AlterationsIfNotCompliant", SqlDbType.NVarChar, 400) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@TypeOfOwnership", SqlDbType.NVarChar, 30) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@NatureOfGoods", SqlDbType.NVarChar, 30) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@OccupationalHazards", SqlDbType.NVarChar, 30) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@HazardMitigation", SqlDbType.NVarChar, 400) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@IsThereASafetyBudget", SqlDbType.NVarChar, 30) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@IfNoBudgetHowToManage", SqlDbType.NVarChar, 400) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@OccupierBPN", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@TypeOfPowerUsed", SqlDbType.NVarChar, 30) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@NumberOfBoilers", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@BoilerCapacity", SqlDbType.Decimal) { Precision = 18, Scale = 2, Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ResponsiblePersonBP", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@Qualifications", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@Experience", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@WasteDisposalMeans", SqlDbType.NVarChar, 30) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@FireEscapeMeans", SqlDbType.NVarChar, 30) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@IsAtLeastFourSquareMetres", SqlDbType.NVarChar, 3) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@DetailsIfNoFreeSpace", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@DateOfNextInspection", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@DateApplicationReceived", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@DateInspected", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@InspectedBy", SqlDbType.NVarChar, 120) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@DateCertificatePosted", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@RegistrationStatus", SqlDbType.NVarChar, 30) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ReasonIfProvisional", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@CertificateExpiryDate", SqlDbType.DateTime) { Direction = ParameterDirection.Output });

                // Address variables
                cmd.Parameters.Add(new SqlParameter("@BusinessPartnerType", SqlDbType.NVarChar, 30) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@Address1", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@Address2", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@Address3", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@Address4", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@TownCode", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@RegionCode", SqlDbType.NVarChar, 10) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ProvinceCode", SqlDbType.NVarChar, 20) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@CountryCode", SqlDbType.NVarChar, 3) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress1", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress2", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress3", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress4", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@PostalTownCode", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ZoneCode", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@PostalRegionCode", SqlDbType.NVarChar, 10) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@PostalCountryCode", SqlDbType.NVarChar, 10) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 20) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@TelephoneNumber", SqlDbType.NVarChar, 20) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@EmailAddress", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@Website", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output });

                // Error outputs
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output });

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                // 4) Read back rows / error
                result.RowsAffected = cmd.Parameters["@RowsAffected"].Value as int?;
                result.ErrorNumber = cmd.Parameters["@ErrorNumber"].Value as int?;
                result.ErrorMessage = cmd.Parameters["@ErrorMessage"].Value as string;

                if (result.RowsAffected.GetValueOrDefault(0) == 0)
                {
                    if (string.IsNullOrEmpty(result.ErrorMessage))
                        result.ErrorMessage = "The specified factory does not exist.";
                    return result;
                }

                // 5) FactoryName
                result.FactoryName = cmd.Parameters["@NameOfFactory"].Value as string ?? "";

                // 6) TradingStatus
                result.TradingStatus = cmd.Parameters["@FactoryStatus"].Value as string ?? "";

                // 7) RegistrationYear
                if (cmd.Parameters["@DateOfRegistration"].Value is DateTime regDate)
                {
                    result.RegistrationYear = regDate.Year.ToString();
                }
                else
                {
                    result.RegistrationYear = "";
                }

                // 8) Build single Address string
                var sb = new StringBuilder();
                void Append(string s)
                {
                    if (!string.IsNullOrWhiteSpace(s))
                    {
                        if (sb.Length > 0) sb.Append(", ");
                        sb.Append(s);
                    }
                }
                Append(cmd.Parameters["@Address1"].Value as string);
                Append(cmd.Parameters["@Address2"].Value as string);
                Append(cmd.Parameters["@Address3"].Value as string);
                Append(cmd.Parameters["@Address4"].Value as string);

                if (cmd.Parameters["@TownCode"].Value is int town && town > 0)
                    Append($"Town #{town}");

                Append(cmd.Parameters["@RegionCode"].Value as string);
                Append(cmd.Parameters["@ProvinceCode"].Value as string);
                Append(cmd.Parameters["@CountryCode"].Value as string);

                result.Address = sb.ToString();

                // 9) Read back the BusinessPartnerNumber from @FactoryBPNumber
                if (cmd.Parameters["@FactoryBPNumber"].Value is long bp)
                {
                    result.BusinessPartnerNumber = bp;
                }
                else
                {
                    result.BusinessPartnerNumber = null;
                }

                // 10) Return the certificate number we used
                result.FactoryCertificateNumber = certificateNumber;

                return result;
            }
        }

        public async Task<List<FactoryDefectItemDto>> GetActiveDefectsAsync()
        {
            var defects = new List<FactoryDefectItemDto>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("FAC.uspManageDefects", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Add the GET_ACTIVE action parameter
            command.Parameters.Add(new SqlParameter("@Action", SqlDbType.NVarChar, 20) { Value = "GET_ACTIVE" });

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                defects.Add(new FactoryDefectItemDto
                {
                    DefectId = reader.GetInt32("DefectId"),
                    DefectCode = reader["DefectCode"]?.ToString() ?? "",
                    DefectName = reader["DefectName"]?.ToString() ?? "",
                    DefectDescription = reader["DefectDescription"]?.ToString() ?? "",
                    Category = reader["Category"]?.ToString() ?? "",
                    DisplayOrder = reader.IsDBNull("DisplayOrder") ? 0 : reader.GetInt32("DisplayOrder"),
                    IsChecked = false // Default to unchecked when loading from DB
                });
            }

            return defects;
        }

        // CORRECTED METHOD: Now returns the proper result type expected by controller
        public async Task<FactoryInspectionInsertResultDto> InsertInspectionFromPortalAsync(FactoryInspectionRequestDto factoryInspectionRequestDto)
        {
            try
            {
                var currentUsername = GetCurrentUsername(); // Get logged-in user

                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("FAC.uspInsertInspectionFromPortal", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Add all parameters for the stored procedure - Fixed type handling
                command.Parameters.AddWithValue("@FactoryNumber", factoryInspectionRequestDto.FactoryNumber ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@BusinessPartner", factoryInspectionRequestDto.BusinessPartner ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@FactoryAddress", factoryInspectionRequestDto.FactoryAddress ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@FactoryName", factoryInspectionRequestDto.FactoryName ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@TradingStatus", factoryInspectionRequestDto.TradingStatus ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@RegistrationYear", factoryInspectionRequestDto.RegistrationYear ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@ContactName", factoryInspectionRequestDto.ContactName ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@EmailAddress", factoryInspectionRequestDto.EmailAddress ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@PhoneNumber", factoryInspectionRequestDto.PhoneNumber ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@InspectionDate", factoryInspectionRequestDto.InspectionDate);
                // Use current logged-in user for InspectedBy instead of DTO value
                command.Parameters.AddWithValue("@InspectedBy", currentUsername);
                command.Parameters.AddWithValue("@NextInspectionDate", factoryInspectionRequestDto.NextInspectionDate ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Currency", factoryInspectionRequestDto.Currency ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Amount", (object)factoryInspectionRequestDto.Amount ?? DBNull.Value);
                command.Parameters.AddWithValue("@RegistrationFee", (object)factoryInspectionRequestDto.RegistrationFee ?? DBNull.Value);
                command.Parameters.AddWithValue("@ReceiptNumber", factoryInspectionRequestDto.ReceiptNumber ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@ComplianceStatus", factoryInspectionRequestDto.ComplianceStatus ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@DefectIds", factoryInspectionRequestDto.DefectIds ?? (object)DBNull.Value);

                // Add ablution facility parameters - Fixed int handling
                command.Parameters.AddWithValue("@AblutionFromDate", factoryInspectionRequestDto.AblutionFromDate ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@AblutionToDate", factoryInspectionRequestDto.AblutionToDate ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@AblutionComments", factoryInspectionRequestDto.AblutionComments ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@MaleManagement", (object)factoryInspectionRequestDto.MaleManagement ?? DBNull.Value);
                command.Parameters.AddWithValue("@FemaleManagement", (object)factoryInspectionRequestDto.FemaleManagement ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleStaff", (object)factoryInspectionRequestDto.MaleStaff ?? DBNull.Value);
                command.Parameters.AddWithValue("@FemaleStaff", (object)factoryInspectionRequestDto.FemaleStaff ?? DBNull.Value);
                command.Parameters.AddWithValue("@MgmtUrinals", (object)factoryInspectionRequestDto.MgmtUrinals ?? DBNull.Value);
                command.Parameters.AddWithValue("@MgmtWashBasins", (object)factoryInspectionRequestDto.MgmtWashBasins ?? DBNull.Value);
                command.Parameters.AddWithValue("@MgmtShower", (object)factoryInspectionRequestDto.MgmtShower ?? DBNull.Value);
                command.Parameters.AddWithValue("@MgmtWaterCistern", (object)factoryInspectionRequestDto.MgmtWaterCistern ?? DBNull.Value);
                command.Parameters.AddWithValue("@StaffUrinals", (object)factoryInspectionRequestDto.StaffUrinals ?? DBNull.Value);
                command.Parameters.AddWithValue("@StaffWashBasins", (object)factoryInspectionRequestDto.StaffWashBasins ?? DBNull.Value);
                command.Parameters.AddWithValue("@StaffShower", (object)factoryInspectionRequestDto.StaffShower ?? DBNull.Value);
                command.Parameters.AddWithValue("@StaffWaterCistern", (object)factoryInspectionRequestDto.StaffWaterCistern ?? DBNull.Value);
                command.Parameters.AddWithValue("@MgmtChangeRoom", (object)factoryInspectionRequestDto.MgmtChangeRoom ?? DBNull.Value);
                command.Parameters.AddWithValue("@MgmtLockers", (object)factoryInspectionRequestDto.MgmtLockers ?? DBNull.Value);
                command.Parameters.AddWithValue("@MgmtMealRooms", (object)factoryInspectionRequestDto.MgmtMealRooms ?? DBNull.Value);
                command.Parameters.AddWithValue("@MgmtRestRooms", (object)factoryInspectionRequestDto.MgmtRestRooms ?? DBNull.Value);
                command.Parameters.AddWithValue("@StaffChangeRoom", (object)factoryInspectionRequestDto.StaffChangeRoom ?? DBNull.Value);
                command.Parameters.AddWithValue("@StaffLockers", (object)factoryInspectionRequestDto.StaffLockers ?? DBNull.Value);
                command.Parameters.AddWithValue("@StaffMealRooms", (object)factoryInspectionRequestDto.StaffMealRooms ?? DBNull.Value);
                command.Parameters.AddWithValue("@StaffRestRooms", (object)factoryInspectionRequestDto.StaffRestRooms ?? DBNull.Value);
                command.Parameters.AddWithValue("@AblutionSeq", (object)factoryInspectionRequestDto.AblutionSeq ?? DBNull.Value);

                // Notes on Findings parameters
                command.Parameters.AddWithValue("@GeneralFindings", factoryInspectionRequestDto.GeneralFindings ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@SafetyObservations", factoryInspectionRequestDto.SafetyObservations ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@ComplianceNotes", factoryInspectionRequestDto.ComplianceNotes ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@RecommendedActions", factoryInspectionRequestDto.RecommendedActions ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@TimelineForCorrections", factoryInspectionRequestDto.TimelineForCorrections ?? (object)DBNull.Value);

                // Documents parameters
                command.Parameters.AddWithValue("@CertificatesCopied", factoryInspectionRequestDto.CertificatesCopied ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@DocumentsVerified", factoryInspectionRequestDto.DocumentsVerified ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@PhotosTaken", factoryInspectionRequestDto.PhotosTaken ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@AdditionalDocuments", factoryInspectionRequestDto.AdditionalDocuments ?? (object)DBNull.Value);

                // Output parameters - Fixed parameter setup
                var inspectionIdParam = command.Parameters.Add("@InspectionId", SqlDbType.Int);
                inspectionIdParam.Direction = ParameterDirection.Output;

                var errorMessageParam = command.Parameters.Add("@ErrorMessage", SqlDbType.VarChar, 200);
                errorMessageParam.Direction = ParameterDirection.Output;

                var rowsAffectedParam = command.Parameters.Add("@RowsAffected", SqlDbType.Int);
                rowsAffectedParam.Direction = ParameterDirection.Output;

                var errorNumberParam = command.Parameters.Add("@ErrorNumber", SqlDbType.Int);
                errorNumberParam.Direction = ParameterDirection.Output;

                // Use current logged-in user for UserName
                command.Parameters.AddWithValue("@UserName", currentUsername);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    var result = reader["Result"]?.ToString();

                    if (result == "SUCCESS")
                    {
                        return new FactoryInspectionInsertResultDto
                        {
                            IsSuccess = true,
                            InspectionId = reader.IsDBNull("InspectionId") ? null : reader.GetInt32("InspectionId"),
                            ErrorMessage = reader["Message"]?.ToString() ?? "Inspection created successfully"
                        };
                    }
                    else
                    {
                        return new FactoryInspectionInsertResultDto
                        {
                            IsSuccess = false,
                            ErrorMessage = reader["ErrorMessage"]?.ToString() ?? "Unknown error occurred"
                        };
                    }
                }

                // If no reader results, check output parameters
                var inspectionId = inspectionIdParam.Value != DBNull.Value ? (int?)inspectionIdParam.Value : null;
                var errorMessage = errorMessageParam.Value?.ToString();
                var rowsAffected = rowsAffectedParam.Value != DBNull.Value ? (int)rowsAffectedParam.Value : 0;
                var errorNumber = errorNumberParam.Value != DBNull.Value ? (int)errorNumberParam.Value : 0;

                if (rowsAffected > 0 && errorNumber == 0)
                {
                    return new FactoryInspectionInsertResultDto
                    {
                        IsSuccess = true,
                        InspectionId = inspectionId,
                        ErrorMessage = "Inspection created successfully"
                    };
                }

                return new FactoryInspectionInsertResultDto
                {
                    IsSuccess = false,
                    ErrorMessage = errorMessage ?? "No response from stored procedure"
                };
            }
            catch (Exception ex)
            {
                return new FactoryInspectionInsertResultDto
                {
                    IsSuccess = false,
                    ErrorMessage = $"Database error: {ex.Message}"
                };
            }
        }

        public async Task<bool> StoreInspectionDocumentsAsync(int inspectionId, string factoryNumber, string businessPartner,
            List<IFormFile> documentFiles, List<string> documentNames, string userName)
        {
            try
            {
                var currentUsername = GetCurrentUsername(); // Get logged-in user

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                for (int i = 0; i < documentFiles.Count; i++)
                {
                    var file = documentFiles[i];
                    if (file != null && file.Length > 0)
                    {
                        // Read file content as bytes
                        byte[] fileContent;
                        using (var memoryStream = new MemoryStream())
                        {
                            await file.CopyToAsync(memoryStream);
                            fileContent = memoryStream.ToArray();
                        }

                        // Get document name
                        var documentName = "";
                        if (documentNames != null && i < documentNames.Count && !string.IsNullOrEmpty(documentNames[i]))
                        {
                            documentName = documentNames[i];
                        }
                        else
                        {
                            documentName = Path.GetFileNameWithoutExtension(file.FileName);
                        }

                        // Determine content type
                        var contentType = GetContentType(Path.GetExtension(file.FileName));

                        // Call stored procedure to insert document
                        using var command = new SqlCommand("FAC.uspInsertInspectionDocument", connection)
                        {
                            CommandType = CommandType.StoredProcedure
                        };

                        // Add parameters - Using current logged-in user for UploadedBy
                        command.Parameters.AddWithValue("@InspectionId", inspectionId);
                        command.Parameters.AddWithValue("@DocumentName", documentName);
                        command.Parameters.AddWithValue("@DocumentType", "Inspection Document");
                        command.Parameters.AddWithValue("@DocumentCategory", "Inspection");
                        command.Parameters.AddWithValue("@FileName", file.FileName);
                        command.Parameters.AddWithValue("@FileContent", fileContent);
                        command.Parameters.AddWithValue("@FileSize", file.Length);
                        command.Parameters.AddWithValue("@ContentType", contentType);
                        command.Parameters.AddWithValue("@Description", $"Document uploaded during inspection {inspectionId}");
                        command.Parameters.AddWithValue("@UploadedBy", currentUsername); // Use current logged-in user

                        // Add output parameter for DocumentId
                        var documentIdParam = command.Parameters.Add("@DocumentId", SqlDbType.Int);
                        documentIdParam.Direction = ParameterDirection.Output;

                        await command.ExecuteNonQueryAsync();
                    }
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<List<FactoryInspectionDocumentInfoDto>> GetInspectionDocumentsAsync(int inspectionId)
        {
            var documents = new List<FactoryInspectionDocumentInfoDto>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT 
                        DocumentId, InspectionId, DocumentName, FileName, 
                        FileSize, FileExtension, ContentType, DocumentType, 
                        DocumentCategory, DocumentStatus, VerificationStatus, 
                        VerifiedBy, DateVerified, UploadedBy, DateUploaded,
                        Description
                    FROM FAC.InspectionDocuments 
                    WHERE InspectionId = @InspectionId AND IsActive = 1
                    ORDER BY DateUploaded DESC", connection);

                command.Parameters.AddWithValue("@InspectionId", inspectionId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var fileSize = reader.IsDBNull("FileSize") ? 0 : reader.GetInt64("FileSize");
                    documents.Add(new FactoryInspectionDocumentInfoDto
                    {
                        DocumentId = reader.GetInt32("DocumentId"),
                        InspectionId = reader.IsDBNull("InspectionId") ? null : reader.GetInt32("InspectionId"),
                        DocumentName = reader["DocumentName"]?.ToString() ?? "",
                        OriginalFileName = reader["FileName"]?.ToString() ?? "",
                        FileSize = fileSize,
                        FileExtension = reader["FileExtension"]?.ToString() ?? "",
                        ContentType = reader["ContentType"]?.ToString() ?? "",
                        DocumentType = reader["DocumentType"]?.ToString() ?? "",
                        DocumentCategory = reader["DocumentCategory"]?.ToString() ?? "",
                        DocumentStatus = reader["DocumentStatus"]?.ToString() ?? "",
                        IsVerified = reader["VerificationStatus"]?.ToString() == "VERIFIED",
                        VerifiedBy = reader["VerifiedBy"]?.ToString() ?? "",
                        DateVerified = reader.IsDBNull("DateVerified") ? null : reader.GetDateTime("DateVerified"),
                        UploadedBy = reader["UploadedBy"]?.ToString() ?? "",
                        DateUploaded = reader.GetDateTime("DateUploaded"),
                        FileSizeFormatted = FormatFileSize(fileSize),
                        Tags = "",
                        Notes = reader["Description"]?.ToString() ?? ""
                    });
                }

                return documents;
            }
            catch (Exception)
            {
                return documents;
            }
        }

        public async Task<FactoryDocumentDownloadDataDto> GetDocumentForDownloadAsync(int documentId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT DocumentId, DocumentName, FileName, FileContent, 
                           FileSize, FileExtension, ContentType, DateUploaded
                    FROM FAC.InspectionDocuments 
                    WHERE DocumentId = @DocumentId AND IsActive = 1", connection);

                command.Parameters.AddWithValue("@DocumentId", documentId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new FactoryDocumentDownloadDataDto
                    {
                        DocumentId = reader.GetInt32("DocumentId"),
                        DocumentName = reader["DocumentName"]?.ToString() ?? "",
                        OriginalFileName = reader["FileName"]?.ToString() ?? "",
                        FileContent = reader["FileContent"] as byte[] ?? new byte[0],
                        FileSize = reader.IsDBNull("FileSize") ? 0 : reader.GetInt64("FileSize"),
                        FileExtension = reader["FileExtension"]?.ToString() ?? "",
                        ContentType = reader["ContentType"]?.ToString() ?? "",
                        DateUploaded = reader.GetDateTime("DateUploaded")
                    };
                }

                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private string GetContentType(string extension)
        {
            return extension?.ToLower() switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
        }

        private string FormatFileSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
        }

        // Keep old method for backward compatibility
        public async Task<bool> StoreDocumentsAsync(int inspectionId, string factoryNumber, string businessPartner,
            List<IFormFile> documentFiles, List<string> documentNames, string userName)
        {
            return await StoreInspectionDocumentsAsync(inspectionId, factoryNumber, businessPartner, documentFiles, documentNames, userName);
        }

        // Keep old method for backward compatibility  
        public async Task<List<FactoryInspectionDocumentDto>> GetInspectionDocumentsOldAsync(int inspectionId)
        {
            var documents = new List<FactoryInspectionDocumentDto>();
            var newDocuments = await GetInspectionDocumentsAsync(inspectionId);

            foreach (var doc in newDocuments)
            {
                documents.Add(new FactoryInspectionDocumentDto
                {
                    FileID = doc.DocumentId,
                    DocumentName = doc.DocumentName,
                    FileName = doc.OriginalFileName,
                    FileExtension = doc.FileExtension,
                    DateUploaded = doc.DateUploaded,
                    UserName = doc.UploadedBy,
                    FileSize = doc.FileSize
                });
            }

            return documents;
        }

        public async Task<FactoryAblutionDto> GetAblutionDataAsync(string factoryNumber, string businessPartner)
        {
            var ablutionData = new FactoryAblutionDto();

            try
            {
                using var connection = new SqlConnection(_connectionString);

                // Query to get ablution facility data from actual table structure
                using var command = new SqlCommand(@"
                    SELECT TOP 1
                        MaleManagement, FemaleManagement, MaleStaff, FemaleStaff,
                        MaleToiletsManagementU, MaleToiletsManagementWB, MaleToiletsManagementSH, MaleToiletsManagementWC,
                        MaleToiletsStaffU, MaleToiletsStaffWB, MaleToiletsStaffSH, MaleToiletsStaffWC,
                        FemaleToiletsManagementU, FemaleToiletsManagementWB, FemaleToiletsManagementSH, FemaleToiletsManagementWC,
                        FemaleToiletsStaffU, FemaleToiletsStaffWB, FemaleToiletsStaffSH, FemaleToiletsStaffWC,
                        MaleManagementChangeRoom, MaleManagementLocker, MaleManagementMealRoom, MaleManagementRestRoom,
                        MaleStaffChangeRoom, MaleStaffLocker, MaleStaffMealRoom, MaleStaffRestRoom,
                        FemaleManagementChangeRoom, FemaleManagementLocker, FemaleManagementMealRoom, FemaleManagementRestRoom,
                        FemaleStaffChangeRoom, FemaleStaffLocker, FemaleStaffMealRoom, FemaleStaffRestRoom,
                        FromDate, ToDate, Comments
                    FROM FAC.tblFactoryAblutionFacility af
                    INNER JOIN FAC.tblFactories f ON af.FactoryBPNumber = f.FactoryBPNumber
                    WHERE f.FactoryCertificateNumber = @FactoryNumber 
                       OR (@BusinessPartner IS NOT NULL AND af.FactoryBPNumber = @BusinessPartner)
                    ORDER BY af.DateCreated DESC", connection);

                command.Parameters.AddWithValue("@FactoryNumber", factoryNumber ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@BusinessPartner",
                    !string.IsNullOrEmpty(businessPartner) && long.TryParse(businessPartner, out var bp) ? bp : (object)DBNull.Value);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    ablutionData.MaleManagement = reader.IsDBNull("MaleManagement") ? 0 : reader.GetInt32("MaleManagement");
                    ablutionData.FemaleManagement = reader.IsDBNull("FemaleManagement") ? 0 : reader.GetInt32("FemaleManagement");
                    ablutionData.MaleStaff = reader.IsDBNull("MaleStaff") ? 0 : reader.GetInt32("MaleStaff");
                    ablutionData.FemaleStaff = reader.IsDBNull("FemaleStaff") ? 0 : reader.GetInt32("FemaleStaff");

                    // Toilet Facilities - Management (using Male values for now, can be split later)
                    ablutionData.MgmtUrinals = reader.IsDBNull("MaleToiletsManagementU") ? 0 : reader.GetInt32("MaleToiletsManagementU");
                    ablutionData.MgmtWashBasins = reader.IsDBNull("MaleToiletsManagementWB") ? 0 : reader.GetInt32("MaleToiletsManagementWB");
                    ablutionData.MgmtShower = reader.IsDBNull("MaleToiletsManagementSH") ? 0 : reader.GetInt32("MaleToiletsManagementSH");
                    ablutionData.MgmtWaterCistern = reader.IsDBNull("MaleToiletsManagementWC") ? 0 : reader.GetInt32("MaleToiletsManagementWC");

                    // Toilet Facilities - Staff (using Male values for now, can be split later)
                    ablutionData.StaffUrinals = reader.IsDBNull("MaleToiletsStaffU") ? 0 : reader.GetInt32("MaleToiletsStaffU");
                    ablutionData.StaffWashBasins = reader.IsDBNull("MaleToiletsStaffWB") ? 0 : reader.GetInt32("MaleToiletsStaffWB");
                    ablutionData.StaffShower = reader.IsDBNull("MaleToiletsStaffSH") ? 0 : reader.GetInt32("MaleToiletsStaffSH");
                    ablutionData.StaffWaterCistern = reader.IsDBNull("MaleToiletsStaffWC") ? 0 : reader.GetInt32("MaleToiletsStaffWC");

                    // Lockers/Change/Meal/Rest Room - Management (using Male values for now)
                    ablutionData.MgmtChangeRoom = reader.IsDBNull("MaleManagementChangeRoom") ? 0 : reader.GetInt32("MaleManagementChangeRoom");
                    ablutionData.MgmtLockers = reader.IsDBNull("MaleManagementLocker") ? 0 : reader.GetInt32("MaleManagementLocker");
                    ablutionData.MgmtMealRooms = reader.IsDBNull("MaleManagementMealRoom") ? 0 : reader.GetInt32("MaleManagementMealRoom");
                    ablutionData.MgmtRestRooms = reader.IsDBNull("MaleManagementRestRoom") ? 0 : reader.GetInt32("MaleManagementRestRoom");

                    // Lockers/Change/Meal/Rest Room - Staff (using Male values for now)
                    ablutionData.StaffChangeRoom = reader.IsDBNull("MaleStaffChangeRoom") ? 0 : reader.GetInt32("MaleStaffChangeRoom");
                    ablutionData.StaffLockers = reader.IsDBNull("MaleStaffLocker") ? 0 : reader.GetInt32("MaleStaffLocker");
                    ablutionData.StaffMealRooms = reader.IsDBNull("MaleStaffMealRoom") ? 0 : reader.GetInt32("MaleStaffMealRoom");
                    ablutionData.StaffRestRooms = reader.IsDBNull("MaleStaffRestRoom") ? 0 : reader.GetInt32("MaleStaffRestRoom");

                    // Date fields
                    ablutionData.FromDate = reader.IsDBNull("FromDate") ? null : reader.GetDateTime("FromDate");
                    ablutionData.ToDate = reader.IsDBNull("ToDate") ? null : reader.GetDateTime("ToDate");
                    ablutionData.Comments = reader.IsDBNull("Comments") ? "" : reader.GetString("Comments");
                }

                return ablutionData;
            }
            catch (Exception)
            {
                return ablutionData;
            }
        }

        public async Task<bool> InsertAblutionFacilityFromUIAsync(FactoryInspectionRequestDto factoryInspectionRequestDto, string userName)
        {
            try
            {
                var currentUsername = GetCurrentUsername(); // Get logged-in user

                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("FAC.uspInsertFactoryAblutionFacility", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // Convert BusinessPartner to long if needed
                long businessPartnerNumber = 0;
                if (!string.IsNullOrEmpty(factoryInspectionRequestDto.BusinessPartner) && long.TryParse(factoryInspectionRequestDto.BusinessPartner, out var bp))
                {
                    businessPartnerNumber = bp;
                }

                // Add parameters for the stored procedure
                command.Parameters.AddWithValue("@FactoryBPNumber", businessPartnerNumber);
                command.Parameters.AddWithValue("@FromDate", factoryInspectionRequestDto.AblutionFromDate ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@ToDate", factoryInspectionRequestDto.AblutionToDate ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@StaffFacilityType", "STANDARD");
                command.Parameters.AddWithValue("@Comments", factoryInspectionRequestDto.AblutionComments ?? (object)DBNull.Value);

                // Employee counts - Fixed int parameter handling
                command.Parameters.AddWithValue("@MaleManagement", (object)factoryInspectionRequestDto.MaleManagement ?? DBNull.Value);
                command.Parameters.AddWithValue("@FemaleManagement", (object)factoryInspectionRequestDto.FemaleManagement ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleStaff", (object)factoryInspectionRequestDto.MaleStaff ?? DBNull.Value);
                command.Parameters.AddWithValue("@FemaleStaff", (object)factoryInspectionRequestDto.FemaleStaff ?? DBNull.Value);

                // Male Toilet Facilities - Management - Fixed int parameter handling
                command.Parameters.AddWithValue("@MaleToiletsManagementU", (object)factoryInspectionRequestDto.MgmtUrinals ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleToiletsManagementWB", (object)factoryInspectionRequestDto.MgmtWashBasins ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleToiletsManagementSH", (object)factoryInspectionRequestDto.MgmtShower ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleToiletsManagementWC", (object)factoryInspectionRequestDto.MgmtWaterCistern ?? DBNull.Value);

                // Male Toilet Facilities - Staff - Fixed int parameter handling
                command.Parameters.AddWithValue("@MaleToiletsStaffU", (object)factoryInspectionRequestDto.StaffUrinals ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleToiletsStaffWB", (object)factoryInspectionRequestDto.StaffWashBasins ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleToiletsStaffSH", (object)factoryInspectionRequestDto.StaffShower ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleToiletsStaffWC", (object)factoryInspectionRequestDto.StaffWaterCistern ?? DBNull.Value);

                // Female Toilet Facilities - Management (assuming same as male for now)
                command.Parameters.AddWithValue("@FemaleToiletsManagementU", (object)factoryInspectionRequestDto.MgmtUrinals ?? DBNull.Value);
                command.Parameters.AddWithValue("@FemaleToiletsManagementWB", (object)factoryInspectionRequestDto.MgmtWashBasins ?? DBNull.Value);
                command.Parameters.AddWithValue("@FemaleToiletsManagementSH", (object)factoryInspectionRequestDto.MgmtShower ?? DBNull.Value);
                command.Parameters.AddWithValue("@FemaleToiletsManagementWC", (object)factoryInspectionRequestDto.MgmtWaterCistern ?? DBNull.Value);

                // Female Toilet Facilities - Staff (assuming same as male for now)
                command.Parameters.AddWithValue("@FemaleToiletsStaffU", (object)factoryInspectionRequestDto.StaffUrinals ?? DBNull.Value);
                command.Parameters.AddWithValue("@FemaleToiletsStaffWB", (object)factoryInspectionRequestDto.StaffWashBasins ?? DBNull.Value);
                command.Parameters.AddWithValue("@FemaleToiletsStaffSH", (object)factoryInspectionRequestDto.StaffShower ?? DBNull.Value);
                command.Parameters.AddWithValue("@FemaleToiletsStaffWC", (object)factoryInspectionRequestDto.StaffWaterCistern ?? DBNull.Value);

                // Male Facilities - Management - Fixed int parameter handling
                command.Parameters.AddWithValue("@MaleManagementChangeRoom", (object)factoryInspectionRequestDto.MgmtChangeRoom ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleManagementLocker", (object)factoryInspectionRequestDto.MgmtLockers ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleManagementMealRoom", (object)factoryInspectionRequestDto.MgmtMealRooms ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleManagementRestRoom", (object)factoryInspectionRequestDto.MgmtRestRooms ?? DBNull.Value);

                // Male Facilities - Staff - Fixed int parameter handling
                command.Parameters.AddWithValue("@MaleStaffChangeRoom", (object)factoryInspectionRequestDto.StaffChangeRoom ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleStaffLocker", (object)factoryInspectionRequestDto.StaffLockers ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleStaffMealRoom", (object)factoryInspectionRequestDto.StaffMealRooms ?? DBNull.Value);
                command.Parameters.AddWithValue("@MaleStaffRestRoom", (object)factoryInspectionRequestDto.StaffRestRooms ?? DBNull.Value);

                // Female Facilities - Management (setting default values)
                command.Parameters.AddWithValue("@FemaleManagementChangeRoom", 0);
                command.Parameters.AddWithValue("@FemaleManagementLocker", 0);
                command.Parameters.AddWithValue("@FemaleManagementMealRoom", 0);
                command.Parameters.AddWithValue("@FemaleManagementRestRoom", 0);

                // Female Facilities - Staff (setting default values)
                command.Parameters.AddWithValue("@FemaleStaffChangeRoom", 0);
                command.Parameters.AddWithValue("@FemaleStaffLocker", 0);
                command.Parameters.AddWithValue("@FemaleStaffMealRoom", 0);
                command.Parameters.AddWithValue("@FemaleStaffRestRoom", 0);

                // Use current logged-in user for UserName
                command.Parameters.AddWithValue("@UserName", currentUsername);
                command.Parameters.AddWithValue("@CreationSource", "PORTAL");

                // Output parameters for the stored procedure - Fixed parameter setup
                var rowsAffectedParam = command.Parameters.Add("@RowsAffected", SqlDbType.Int);
                rowsAffectedParam.Direction = ParameterDirection.Output;

                var errorNumberParam = command.Parameters.Add("@ErrorNumber", SqlDbType.BigInt);
                errorNumberParam.Direction = ParameterDirection.Output;

                var errorMessageParam = command.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar, 200);
                errorMessageParam.Direction = ParameterDirection.Output;

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                // Check the results - Fixed parameter access
                var rowsAffected = rowsAffectedParam.Value != DBNull.Value ? (int)rowsAffectedParam.Value : 0;
                var errorNumber = errorNumberParam.Value != DBNull.Value ? (long)errorNumberParam.Value : 0;

                return rowsAffected > 0 && errorNumber == 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}