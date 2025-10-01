using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.EventLog.Services;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.RegisterEmployer.Services.Save
{
    public class SaveRegistrationDocumentsService : ISaveRegistrationDocumentsService
    {
        private readonly AppDbContext _context;
        private readonly ILogService _logService;
        public SaveRegistrationDocumentsService(AppDbContext context,
                                   ILogService logService)
        {
            _context = context;
            _logService = logService;
        }
        public async Task<StatusResponse> InsertDocument(IFormFile formFile,string documentTypeCode, string regionCode, string userName, string ssnNumber, string bpNumber)
        {
            StatusResponse statusResponse = new();
            try
            {
                using (var ms = new MemoryStream())
                {
                    await formFile.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();
                    using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                    cmd.CommandText = "[SelfServicePortal].[uspInsertIntoDocumentStore]";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@BpNumber", SqlDbType.BigInt) { Value = bpNumber });
                    cmd.Parameters.Add(new SqlParameter("@SSN", SqlDbType.VarChar, 8) { Value = ssnNumber + "" });
                    cmd.Parameters.Add(new SqlParameter("@Reference", SqlDbType.VarChar, 200) { Value = bpNumber + "" });
                    cmd.Parameters.Add(new SqlParameter("@DocumentName", SqlDbType.VarChar, 400) { Value = Path.GetFileNameWithoutExtension(formFile.FileName) + "" });
                    cmd.Parameters.Add(new SqlParameter("@DocumentType", SqlDbType.VarChar, 20) { Value = documentTypeCode });
                    cmd.Parameters.Add(new SqlParameter("@Filename", SqlDbType.VarChar, 200) { Value = formFile.FileName + "" });
                    cmd.Parameters.Add(new SqlParameter("@FileContent", SqlDbType.VarBinary) { Value = fileBytes });
                    cmd.Parameters.Add(new SqlParameter("@FileExtension", SqlDbType.VarChar, 6) { Value = Path.GetExtension(formFile.FileName) + "" });
                    cmd.Parameters.Add(new SqlParameter("@SourceModule", SqlDbType.VarChar, 30) { Value = "Employer Registration" });
                    cmd.Parameters.Add(new SqlParameter("@DocumentNotes", SqlDbType.VarChar, 400) { Value = string.Empty + "" });
                    cmd.Parameters.Add(new SqlParameter("@DateUploaded", SqlDbType.DateTime) { Value = System.DateTime.Now });
                    cmd.Parameters.Add(new SqlParameter("@VerifiedBy", SqlDbType.VarChar, 60) { Value = string.Empty + "" });
                    cmd.Parameters.Add(new SqlParameter("@DateVerified", SqlDbType.DateTime) { Value = new DateTime(9999, 12, 31) });
                    cmd.Parameters.Add(new SqlParameter("@Deleted", SqlDbType.NVarChar, 1) { Value = "0" });
                    cmd.Parameters.Add(new SqlParameter("@DeletedBy", SqlDbType.NVarChar, 60) { Value = string.Empty + "" });
                    cmd.Parameters.Add(new SqlParameter("@DateDeleted", SqlDbType.DateTime) { Value = new DateTime(9999, 12, 31) });
                    cmd.Parameters.Add(new SqlParameter("@CancellationReason", SqlDbType.NVarChar, 60) { Value = string.Empty + "" });
                    cmd.Parameters.Add(new SqlParameter("@RegionCode", SqlDbType.VarChar, 3) { Value = regionCode + "" });
                    cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 60) { Value = userName + "" });
                    cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                    cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                    cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 200) { Direction = ParameterDirection.Output });
                    if (cmd.Connection.State != ConnectionState.Open)
                    {
                        cmd.Connection.Open();
                    }

                    await cmd.ExecuteNonQueryAsync();
                    int rowsAffected = Convert.ToInt32(cmd.Parameters["@RowsAffected"].Value);
                    int errorNumber = Convert.ToInt32(cmd.Parameters["@ErrorNumber"].Value);
                    string errorMessage = Convert.ToString(cmd.Parameters["@ErrorMessage"].Value);

                    if (rowsAffected <= 0)
                    {
                        statusResponse.IsSuccessful = false;
                        statusResponse.Message = errorMessage;
                        //Serilog.Log.Error($"Register Employer Supporting Documents => Failed to upload file - {formFile.FileName} for employer with BPN/Reference number : {bpNumber}. {errorMessage}");
                    }
                    else
                    {
                        //Serilog.Log.Information($"Register Employer Supporting Documents => Successfully uploaded file - {formFile.FileName} for employer with BPN/Reference number : {bpNumber}.");
                        statusResponse.IsSuccessful = true;
                        statusResponse.Message = "Record has been saved successfully.";
                    }
                }
                    return statusResponse;
            }
            catch (Exception exception)
            {
                statusResponse.IsSuccessful = false;
                statusResponse.Message = exception.Message;
                //Serilog.Log.Error($"Register Employer Supporting Documents => Failed to upload file - {formFile.FileName} for employer with BPN/Reference number : {bpNumber}. {exception.Message}");
                return statusResponse;
            }
        }
    }
}
