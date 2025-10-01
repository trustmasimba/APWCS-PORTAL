using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.EventLog.Services;
using Portal.Models;
using Portal.RegisterEmployer.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.RegisterEmployer.Services.Save
{
    public class SaveContactPersonService : ISaveContactPersonService
    {
        private readonly AppDbContext _context;
        private readonly ILogService _logService;
        public SaveContactPersonService(AppDbContext context,
                                   ILogService logService)
        {
            _context = context;
            _logService = logService;
        }
        public async Task<StatusResponse> InsertContactPerson(ContactPersonOrDirector contactPerson,
                                                         long employerBusinessPartnerNumber,
                                                         string UserName)
        {
            StatusResponse statusResponse = new();
            try
            {
                string idType = string.Empty;
                if (contactPerson.Nationality == 1) idType = "NID";
                else idType = "FID";
                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[SelfServicePortal].[uspInsertEmployerContactPersonDetails]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ContactPersonBPNumber", SqlDbType.BigInt) { Value = 0 });
                cmd.Parameters.Add(new SqlParameter("@ContactPersonSSN", SqlDbType.VarChar, 11) { Value = string.Empty + "" });
                cmd.Parameters.Add(new SqlParameter("@IDType", SqlDbType.VarChar, 6) { Value = idType + "" });
                cmd.Parameters.Add(new SqlParameter("@IDNumber", SqlDbType.VarChar, 20) { Value = contactPerson.nationalIDNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.VarChar, 1) { Value = contactPerson.Title + "" });
                cmd.Parameters.Add(new SqlParameter("@ContactPersonFirstName", SqlDbType.VarChar, 60) { Value = contactPerson.FirstName + "" });
                cmd.Parameters.Add(new SqlParameter("@ContactPersonSurname", SqlDbType.VarChar, 60) { Value = contactPerson.Surname + "" });
                cmd.Parameters.Add(new SqlParameter("@Sex", SqlDbType.VarChar, 1) { Value = contactPerson.Gender + "" });
                cmd.Parameters.Add(new SqlParameter("@DateOfBirth", SqlDbType.DateTime) { Value = contactPerson.BirthDate });
                cmd.Parameters.Add(new SqlParameter("@MaritalStatusCode", SqlDbType.Int) { Value = contactPerson.MaritalStatusCode });
                cmd.Parameters.Add(new SqlParameter("@NationalityCode", SqlDbType.Int) { Value = contactPerson.Nationality });
                cmd.Parameters.Add(new SqlParameter("@CitizenshipCode", SqlDbType.Int) { Value = contactPerson.Citizenship });
                cmd.Parameters.Add(new SqlParameter("@ContactPersonEmailAddress", SqlDbType.NVarChar, 60) { Value = contactPerson.EmailAddress + "" });
                cmd.Parameters.Add(new SqlParameter("@ContactPersonPhoneNumber", SqlDbType.BigInt) { Value = contactPerson.PhoneNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@EmployerBP", SqlDbType.BigInt) { Value = employerBusinessPartnerNumber });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                int responseCode = await cmd.ExecuteNonQueryAsync();
                if (responseCode > 0)
                {
                    statusResponse.IsSuccessful = true;
                    statusResponse.Message = "Record has been saved successfully.";
                    //Serilog.Log.Information($"Register Employer Contact Person => Successfully saved contact person with Id Number - {contactPerson.nationalIDNumber} for employer with BPN/Reference number : {employerBusinessPartnerNumber}.");
                }
                else
                {
                    string errorMessage = $"Failed to save record with National Id Number {contactPerson.nationalIDNumber}";
                    statusResponse.IsSuccessful = true;
                    statusResponse.Message = errorMessage;
                    //Serilog.Log.Information($"Register Employer Contact Person => Failed to saved contact person with Id Number - {contactPerson.nationalIDNumber} for employer with BPN/Reference number : {employerBusinessPartnerNumber}. {errorMessage}");
                }
                return statusResponse;
            }
            catch (Exception exception)
            {
                statusResponse.IsSuccessful = false;
                statusResponse.Message = exception.Message;
                //Serilog.Log.Information($"Register Employer Contact Person => Failed to saved contact person with Id Number - {contactPerson.nationalIDNumber} for employer with BPN/Reference number : {employerBusinessPartnerNumber}. {exception.Message}");
                return statusResponse;
            }
        }
    }
}
