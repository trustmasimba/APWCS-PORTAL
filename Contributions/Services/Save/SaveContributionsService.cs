using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.Contributions.Models;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.Contributions.Services.Save
{
    public class SaveContributionsService : ISaveContributionsService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SaveContributionsService(AppDbContext context,
                                        IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<StatusResponse> SaveContributionAsync(P4 p4, string userName, string creationSource)
        {
            StatusResponse statusResponse = new();
            try
            {
                long bpn = Convert.ToInt64(p4.PersonBP);
                //string currency = "ZWL";
                string ssn = p4.SSNNumber;
                await using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[REG].[uspInsertContributionsWithMultiCurrency]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@BatchNUmber", SqlDbType.VarChar, 80)
                { Value = p4.BatchNo + "" });
                cmd.Parameters.Add(new SqlParameter("@BusinessPartnerNumber", SqlDbType.BigInt)
                { Value = bpn });
                cmd.Parameters.Add(new SqlParameter("@SSNNumber", SqlDbType.NVarChar, 9)
                { Value = ssn });
                cmd.Parameters.Add(new SqlParameter("@Period", SqlDbType.NVarChar, 4)
                { Value = p4.Period + "" });
                cmd.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.NVarChar, 9)
                { Value = p4.SSRNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@WorksNumber", SqlDbType.NVarChar, 8)
                { Value = p4.WorksNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@NationalIDNumber", SqlDbType.NVarChar, 18)
                { Value = p4.NationalIDNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@ContributionsCount", SqlDbType.Int)
                { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@StartDate", SqlDbType.DateTime)
                { Value = p4.StartDate });
                cmd.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.DateTime)
                { Value = p4.EndDate });
                cmd.Parameters.Add(new SqlParameter("@CessationReason", SqlDbType.NVarChar, 100)
                { Value = "" });
                cmd.Parameters.Add(new SqlParameter("@NPSInsurableEarnings", SqlDbType.Decimal)
                { Value = p4.NPSInsurableEarnings });
                cmd.Parameters.Add(new SqlParameter("@NPSContributions", SqlDbType.Decimal)
                { Value = p4.NPSContributions });
                cmd.Parameters.Add(new SqlParameter("@BasicWCIF", SqlDbType.Decimal)
                { Value = p4.BasicWCIF });
                cmd.Parameters.Add(new SqlParameter("@ActualInsurableEarnings", SqlDbType.Decimal)
                { Value = p4.ActualInsurableEarnings });
                cmd.Parameters.Add(new SqlParameter("@InsurableEarningsVariance", SqlDbType.Decimal)
                { Value = p4.InsurableEarningsVariance });
                cmd.Parameters.Add(new SqlParameter("@ActualContribution", SqlDbType.Decimal)
                { Value = p4.ActualContribution });
                cmd.Parameters.Add(new SqlParameter("@NPSContributionVariance", SqlDbType.Decimal)
                { Value = p4.NPSContributionVariance });
                cmd.Parameters.Add(new SqlParameter("@Currency", SqlDbType.NVarChar, 10)
                { Value = p4.Currency });
                cmd.Parameters.Add(new SqlParameter("@Rate", SqlDbType.Decimal)
                { Value = p4.Rate });
                //cmd.Parameters.Add(new SqlParameter("@BaseNPSInsurableEarnings", SqlDbType.Decimal)
                //{ Value = p4.NPSInsurableEarnings });
                //cmd.Parameters.Add(new SqlParameter("@BaseNPSContributions", SqlDbType.Decimal)
                //{ Value = p4.NPSContributions });
                //cmd.Parameters.Add(new SqlParameter("@BaseBasicWCIF", SqlDbType.Decimal)
                //{ Value = p4.BasicWCIF });
                cmd.Parameters.Add(new SqlParameter("@CreationSource", SqlDbType.NVarChar, 20)
                { Value = creationSource + "" });
                cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar, 120)
                { Value = userName + "" });
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.BigInt)
                { Value = 0 });
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int)
                { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt)
                { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 200)
                { Direction = ParameterDirection.Output });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    await cmd.Connection.OpenAsync();
                }
                await cmd.ExecuteNonQueryAsync();
                long RowsAffected = Convert.ToInt64(cmd.Parameters["@RowsAffected"].Value);
                string errorMessage = Convert.ToString(cmd.Parameters["@ErrorMessage"].Value);
                await cmd.Connection.CloseAsync();
                if (RowsAffected <= 0)
                {
                    //Serilog.Log.Information($"Save Contributions =>Failed to save contribution for id number : {p4.NationalIDNumber}, with error message - {errorMessage}");
                    statusResponse.IsSuccessful = false;
                    statusResponse.Message = errorMessage;
                    return statusResponse;
                }
                else
                {
                    //Serilog.Log.Information($"Save Contributions =>Successfull saved contribution for id number : {p4.NationalIDNumber}.");
                    statusResponse.IsSuccessful = true;
                    statusResponse.Message = "";
                    return statusResponse;
                }
            }
            catch (Exception exception)
            {
                
               // Serilog.Log.Error($"Save Contributions => For id number : {p4.NationalIDNumber}. {exception.Message}");
                statusResponse.IsSuccessful = false;
                statusResponse.Message = exception.Message;
                return statusResponse;
            }
            
        }

        public async Task<bool> AttachFileAsync(AttachmentDto attachmentDto, string batchNumber, string officeCode, string regionCode, string userName)
        {
            try
            {
                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[Registry].[uspInsertP4Document]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@FileID", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@BatchNumber", SqlDbType.VarChar, 80)
                { Value = batchNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@FileName", SqlDbType.VarChar, 200)
                { Value = attachmentDto.FileExtension + "" });
                cmd.Parameters.Add(new SqlParameter("@FileContent", SqlDbType.VarBinary)
                { Value = attachmentDto.FileContent });
                cmd.Parameters.Add(new SqlParameter("@FileExtension", SqlDbType.VarChar, 6)
                { Value = attachmentDto.FileNameWithoutExtension + "" });
                cmd.Parameters.Add(new SqlParameter("@RegionCode", SqlDbType.VarChar, 3)
                { Value = regionCode + "" });
                cmd.Parameters.Add(new SqlParameter("@OfficeCode", SqlDbType.VarChar, 5)
                { Value = officeCode + "" });
                cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 60)
                { Value = userName + "" });
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 200) { Direction = ParameterDirection.Output });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                await cmd.ExecuteNonQueryAsync();
                long RowsAffected = Convert.ToInt64(cmd.Parameters["@RowsAffected"].Value);
                if (RowsAffected <= 0)
                {
                   // Serilog.Log.Information($"Attach Contributions File => Failed to save contributions file {batchNumber}. {Convert.ToString(cmd.Parameters["@ErrorMessage"].Value)}");
                    return false;
                }
                else
                {
                    //Serilog.Log.Information($"Attach Contributions File => Successfully saved  contributions file {batchNumber}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                //Serilog.Log.Error($"Attach Contributions File => {ex.Message}");
                return false;
            }
        }
        public async Task<bool> SaveContributionSubmission(long EmployerBP, string SSRNumber, string Period, DateTime DateUploaded,
                                                            string User_name, string UploadStatus, string UploadComment, int NumberOfRows)
        {
            try
            {
                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[SelfServicePortal].[uspInsertPortalP4UploadHistory]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@EmployerBP", SqlDbType.BigInt)
                { Value = EmployerBP + "" });
                cmd.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.VarChar, 9)
                { Value = SSRNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@Period", SqlDbType.VarChar, 4)
                { Value = Period + "" });
                cmd.Parameters.Add(new SqlParameter("@DateUploaded", SqlDbType.DateTime)
                { Value = DateUploaded });
                cmd.Parameters.Add(new SqlParameter("@Username", SqlDbType.VarChar, 120)
                { Value = User_name + "" });
                cmd.Parameters.Add(new SqlParameter("@UploadStatus", SqlDbType.VarChar, 1)
                { Value = UploadStatus + "" });
                cmd.Parameters.Add(new SqlParameter("@UploadComment", SqlDbType.VarChar, 1000)
                { Value = UploadComment + "" });
                cmd.Parameters.Add(new SqlParameter("@NumberOfRows", SqlDbType.Int)
                { Value = NumberOfRows + "" });
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 200) { Direction = ParameterDirection.Output });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                await cmd.ExecuteNonQueryAsync();
                long RowsAffected = Convert.ToInt64(cmd.Parameters["@RowsAffected"].Value);
                if (RowsAffected <= 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                string x = ex.Message;
                return false;
            }

        }
    }
}
