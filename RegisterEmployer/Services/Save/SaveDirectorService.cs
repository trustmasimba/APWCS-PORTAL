using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.EventLog.Services;
using Portal.Models;
using Portal.RegisterEmployer.Models;
using Portal.RegisterEmployer.Services.Save;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.RegisterEmployer.Services.Save
{
    public class SaveDirectorService : ISaveDirectorService
    {
        private readonly AppDbContext _context;
        public SaveDirectorService(AppDbContext context) {
            _context = context;
        }
        public async Task<StatusResponse> InsertDirector(ContactPersonOrDirector director,
                                                         long employerBusinessPartnerNumber,
                                                         string UserName)
        {
            StatusResponse statusResponse = new();
            try
            {
                string DirectorIdType = string.Empty;
                if (director.Nationality == 1) DirectorIdType = "NID";
                else DirectorIdType = "FID";
                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[SelfServicePortal].[uspInsertDirectorFromPortal]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@DirectorBPNumber", SqlDbType.BigInt) { Value = 0 });
                cmd.Parameters.Add(new SqlParameter("@DirectorSSN", SqlDbType.VarChar, 11) { Value = director.ssnNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@IDType", SqlDbType.VarChar, 6) { Value = DirectorIdType });
                cmd.Parameters.Add(new SqlParameter("@IDNumber", SqlDbType.VarChar, 20) { Value = director.nationalIDNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.VarChar, 1) { Value = director.Title + "" });
                cmd.Parameters.Add(new SqlParameter("@DirectorFirstName", SqlDbType.VarChar, 60) { Value = director.FirstName + "" });
                cmd.Parameters.Add(new SqlParameter("@DirectorSurname", SqlDbType.VarChar, 60) { Value = director.Surname + "" });
                cmd.Parameters.Add(new SqlParameter("@Sex", SqlDbType.VarChar, 1) { Value = director.Gender + "" });
                cmd.Parameters.Add(new SqlParameter("@DateOfBirth", SqlDbType.DateTime) { Value = director.BirthDate });
                cmd.Parameters.Add(new SqlParameter("@MaritalStatusCode", SqlDbType.Int) { Value = director.MaritalStatusCode });
                cmd.Parameters.Add(new SqlParameter("@NationalityCode", SqlDbType.Int) { Value = director.Nationality });
                cmd.Parameters.Add(new SqlParameter("@CitizenshipCode", SqlDbType.Int) { Value = director.Citizenship });
                cmd.Parameters.Add(new SqlParameter("@DirectorEmailAddress", SqlDbType.VarChar, 60) { Value = director.EmailAddress + "" });
                cmd.Parameters.Add(new SqlParameter("@DirectorPhoneNumber", SqlDbType.BigInt) { Value = director.PhoneNumber });
                cmd.Parameters.Add(new SqlParameter("@EmployerBP", SqlDbType.BigInt) { Value = employerBusinessPartnerNumber });
                cmd.Parameters.Add(new SqlParameter("@DirectorSeq", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@DirectorType", SqlDbType.VarChar, 6) { Value = director.DirectorType + "" });
                cmd.Parameters.Add(new SqlParameter("@StartDate", SqlDbType.DateTime) { Value = director.StartDate });
                cmd.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.DateTime) { Value = new DateTime(9999, 12, 31) });
                cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 20) { Value = UserName + "" });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                await cmd.ExecuteNonQueryAsync();
                int directorSeq = Convert.ToInt32(cmd.Parameters["@DirectorSeq"].Value);
                if (directorSeq > 0)
                {
                    statusResponse.IsSuccessful = true;
                    statusResponse.Message = "Record has been saved successfully.";
                    //Serilog.Log.Information($"Register Employer Director => Successfully saved director with Id Number - {director.nationalIDNumber} for employer with BPN/Reference number : {employerBusinessPartnerNumber}.");
                }
                else
                {
                    string errorMessage = $"Failed to save record with National Id Number {director.nationalIDNumber}";
                    statusResponse.IsSuccessful = false;
                    statusResponse.Message = errorMessage;
                    //Serilog.Log.Error($"Register Employer Director => Failed to save director with Id Number - {director.nationalIDNumber} for employer with BPN/Reference number : {employerBusinessPartnerNumber}. {errorMessage}");
                }
                return statusResponse;
            }
            catch(Exception exception)
            {
                statusResponse.IsSuccessful = false;
                statusResponse.Message = exception.Message;
                //Serilog.Log.Error($"Register Employer Director => Failed to save director with Id Number - {director.nationalIDNumber} for employer with BPN/Reference number : {employerBusinessPartnerNumber}. {exception.Message}");
                return statusResponse;
            }
        }  
    }
}
