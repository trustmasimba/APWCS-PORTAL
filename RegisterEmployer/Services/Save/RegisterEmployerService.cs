using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.EventLog.Services;
using Portal.Models;
using Portal.RegisterEmployer.Handlers;
using Portal.RegisterEmployer.Models;
//using Serilog.Context;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.RegisterEmployer.Services.Save
{
    public class RegisterEmployerService : IRegisterEmployerService
    {
        private readonly AppDbContext _context;
        private readonly ISaveRegistrationDocumentsHandler _saveRegistrationDocumentsHandler;
        private readonly ISaveDirectorOrContactPersonHandler _saveDirectorOrContactPersonHandler;
        private IHttpContextAccessor _accessor;
        public RegisterEmployerService(AppDbContext context,
                                       IHttpContextAccessor accessor,
                                       ISaveRegistrationDocumentsHandler saveRegistrationDocumentsHandler,
                                       ISaveDirectorOrContactPersonHandler saveDirectorOrContactPersonHandler)
        {

            _context = context;
            _accessor = accessor;
            _saveRegistrationDocumentsHandler = saveRegistrationDocumentsHandler;
            _saveDirectorOrContactPersonHandler = saveDirectorOrContactPersonHandler;
        }


        public async Task<StatusResponse> RegisterEmployer(MainDetail mainDetails,
                                                           ContactDetails contactDetails,
                                                           BankingDetails bankingDetails,
                                                           List<ContactPersonOrDirector> contactPersonsOrDirectors,
                                                           SupportingDocuments supportingDocuments)
        {
            
            StatusResponse statusResponse = new();
            string UserName = GetUserName(contactPersonsOrDirectors);
            //LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            //LogContext.PushProperty("Username", UserName);
            try
            {
                using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
                {
                    cmd.CommandText = "[SelfServicePortal].[uspInsertEmployerFromPortal]";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.VarChar, 9) { Direction = ParameterDirection.Output });
                    cmd.Parameters.Add(new SqlParameter("@BusinessPartnerNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                    cmd.Parameters.Add(new SqlParameter("@EcNumber", SqlDbType.VarChar, 9) { Value = ParameterDirection.Output });
                    
                    cmd.Parameters.Add(new SqlParameter("@Currency", SqlDbType.VarChar, 10) { Value = mainDetails.Currency + "" });
                    cmd.Parameters.Add(new SqlParameter("@EmployerType", SqlDbType.VarChar, 5) { Value = mainDetails.EmployerType + "" });
                    cmd.Parameters.Add(new SqlParameter("@LegalName", SqlDbType.VarChar, 60) { Value = mainDetails.LegalName + "" });
                    cmd.Parameters.Add(new SqlParameter("@TradeName", SqlDbType.VarChar, 60) { Value = mainDetails.TradeName + "" });
                    cmd.Parameters.Add(new SqlParameter("@MainBusinessActivity", SqlDbType.VarChar, 200) { Value = mainDetails.MainBusinessActivity + "" });
                    cmd.Parameters.Add(new SqlParameter("@CommencementDate", SqlDbType.DateTime) { Value = mainDetails.CommencementDate });
                    cmd.Parameters.Add(new SqlParameter("@RegistrationDate", SqlDbType.DateTime) { Value = DateTime.Today });
                    cmd.Parameters.Add(new SqlParameter("@IndustryCode", SqlDbType.VarChar, 5) { Value = mainDetails.IndustryCode + "" });
                    cmd.Parameters.Add(new SqlParameter("@EmployerClass", SqlDbType.VarChar, 1) { Value = "D" });
                    cmd.Parameters.Add(new SqlParameter("@CompanyType", SqlDbType.VarChar, 5) { Value = mainDetails.CompanyType + "" });
                    cmd.Parameters.Add(new SqlParameter("@WCIFEmployer", SqlDbType.VarChar, 1) { Value = mainDetails.WCIFEmployer + "" });
                    cmd.Parameters.Add(new SqlParameter("@VoluntarySSN", SqlDbType.VarChar, 9) { Value = mainDetails.VoluntarySSN + "" });
                    cmd.Parameters.Add(new SqlParameter("@NPSInsurableEarnings", SqlDbType.Decimal) { Value = mainDetails.NPSInsurableEarnings });
                    cmd.Parameters.Add(new SqlParameter("@WCIFWageBill", SqlDbType.Decimal) { Value = mainDetails.NPSInsurableEarnings });
                    cmd.Parameters.Add(new SqlParameter("@ActivityStatus", SqlDbType.VarChar, 3) { Value = "ACT" });
                    cmd.Parameters.Add(new SqlParameter("@TotalWCIFEmployees", SqlDbType.Int) { Value = mainDetails.TotalNPSEmployees });
                    cmd.Parameters.Add(new SqlParameter("@TotalNPSEmployees", SqlDbType.Int) { Value = mainDetails.TotalNPSEmployees });
                    cmd.Parameters.Add(new SqlParameter("@Address1", SqlDbType.VarChar, 100) { Value = contactDetails.Address1 + "" });
                    cmd.Parameters.Add(new SqlParameter("@Address2", SqlDbType.VarChar, 100) { Value = contactDetails.Address2 + "" });
                    cmd.Parameters.Add(new SqlParameter("@Address3", SqlDbType.VarChar, 100) { Value = contactDetails.Address3 + "" });
                    cmd.Parameters.Add(new SqlParameter("@Address4", SqlDbType.VarChar, 100) { Value =  "" });
                    cmd.Parameters.Add(new SqlParameter("@TownCode", SqlDbType.Int) { Value = contactDetails.TownCode });
                    cmd.Parameters.Add(new SqlParameter("@RegionCode", SqlDbType.VarChar, 10) { Value = contactDetails.RegionName + "" });
                    cmd.Parameters.Add(new SqlParameter("@CountryCode", SqlDbType.VarChar, 3) { Value = contactDetails.CountryName });
                    cmd.Parameters.Add(new SqlParameter("@PostalAddress1", SqlDbType.VarChar, 100) { Value = contactDetails.PostalAddress1 + "" });
                    cmd.Parameters.Add(new SqlParameter("@PostalAddress2", SqlDbType.VarChar, 100) { Value = contactDetails.PostalAddress2 + "" });
                    cmd.Parameters.Add(new SqlParameter("@PostalAddress3", SqlDbType.VarChar, 100) { Value = contactDetails.PostalAddress3 + "" });
                    cmd.Parameters.Add(new SqlParameter("@PostalAddress4", SqlDbType.VarChar, 100) { Value =  "" });
                    cmd.Parameters.Add(new SqlParameter("@PostalTownCode", SqlDbType.Int) { Value = contactDetails.PostalTownCode });
                    cmd.Parameters.Add(new SqlParameter("@ZoneCode", SqlDbType.VarChar, 100) { Value = string.Empty + "" });
                    cmd.Parameters.Add(new SqlParameter("@PostalRegionCode", SqlDbType.VarChar, 10) { Value = contactDetails.PostalRegion + "" });
                    cmd.Parameters.Add(new SqlParameter("@PostalCountryCode", SqlDbType.VarChar, 10) { Value = contactDetails.PostalCountry + "" });
                    cmd.Parameters.Add(new SqlParameter("@MobilePhone", SqlDbType.VarChar, 20) { Value = contactDetails.MobilePhone + "" });
                    cmd.Parameters.Add(new SqlParameter("@TelephoneNumber", SqlDbType.VarChar, 20) { Value = contactDetails.TelephoneNumber + "" });
                    cmd.Parameters.Add(new SqlParameter("@EmailAddress", SqlDbType.VarChar, 100) { Value = contactDetails.EmailAddress + "" });
                    cmd.Parameters.Add(new SqlParameter("@Website", SqlDbType.VarChar, 100) { Value = contactDetails.Website + "" });
                    cmd.Parameters.Add(new SqlParameter("@BankCode", SqlDbType.VarChar, 5) { Value = bankingDetails.BankName + "" });
                    cmd.Parameters.Add(new SqlParameter("@BranchCode", SqlDbType.VarChar, 6) { Value = bankingDetails.BranchCode + "" });
                    cmd.Parameters.Add(new SqlParameter("@AccountNumber", SqlDbType.VarChar, 20) { Value = bankingDetails.AccountNumber + "" });
                    cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.BigInt) { Value = 0 });
                    cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar, 60) { Value = UserName + "" });
                    cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                    cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                    cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 150) { Direction = ParameterDirection.Output });

                    if (cmd.Connection.State != ConnectionState.Open)
                    {
                        cmd.Connection.Open();
                    }
                    await cmd.ExecuteNonQueryAsync();
                    int rowsAffected = Convert.ToInt32(cmd.Parameters["@RowsAffected"].Value);
                    int errorNumber = Convert.ToInt32(cmd.Parameters["@ErrorNumber"].Value);
                    string errorMessage = Convert.ToString(cmd.Parameters["@ErrorMessage"].Value);
                    string SSRNumber = Convert.ToString(cmd.Parameters["@SsrNumber"].Value);
                    Int64 BusinessPartnerNumber = Convert.ToInt64(cmd.Parameters["@BusinessPartnerNumber"].Value);

                    if (rowsAffected <= 0)
                    {

                        statusResponse.IsSuccessful = false;
                        statusResponse.Message = errorMessage;
                        //Serilog.Log.Information($"Register Employer => Failed to register employer with message : {errorMessage}.");
                    }
                    else
                    {
                        //Serilog.Log.Information($"Register Employer => Successfully registered  employer with BPN/Reference number : {BusinessPartnerNumber}.");
                        await _saveRegistrationDocumentsHandler.InvokeSaveRegistrationDocumentsService(supportingDocuments.FileUploads,supportingDocuments.DocumentDetails,
                            contactDetails.RegionName, UserName, SSRNumber, BusinessPartnerNumber.ToString());
                        await _saveDirectorOrContactPersonHandler.InvokeSaveDirectorService(contactPersonsOrDirectors, BusinessPartnerNumber, UserName);
                        statusResponse.IsSuccessful = true;
                        statusResponse.Message = $"Registration has been sent for verification, we will notify you once the verification process is complete. For follow-up use the following details, Reference Number: {BusinessPartnerNumber}.";
                    }
                    return statusResponse;
                }
            }
            catch (Exception exception)
            {
                statusResponse.IsSuccessful = false;
                statusResponse.Message = exception.Message;
                //Serilog.Log.Error($"Register Employer => Failed to register employer with message : {exception.Message}.");
                return statusResponse;
            }
        }

        private string GetUserName(List<ContactPersonOrDirector> listOfPeople)
        {
            ContactPersonOrDirector contactPerson = listOfPeople.Where(x => x.IsContactPerson.Equals("Y")).ToList().FirstOrDefault();
            return contactPerson.EmailAddress;
        }
    }
}
