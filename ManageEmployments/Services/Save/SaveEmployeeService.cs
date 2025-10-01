using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using NPOI.HSSF.Record;
using NPOI.OpenXmlFormats.Vml;
using Portal.EmployerDetails.Services.Find;
using Portal.ManageEmployments.Dto;
using Portal.ManageEmployments.Models;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Drawing.Text;
using System.Linq;
using System.Threading.Tasks;
using Portal.AppClasses;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.ManageEmployments.Services.Save
{
    public class SaveEmployeeService : ISaveEmployeeService
    {
        private readonly AppDbContext _context;
        private readonly IFindEmployerServices _findEmployerServices;

        public SaveEmployeeService(AppDbContext context, IFindEmployerServices findEmployerServices)
        {
            _context = context;
            _findEmployerServices = findEmployerServices;
        }
        
        public async Task<StatusResponse> AddEmployeeAsync(Person model, string userName, long businessPartnerNumber)
        {
            bool personHasCurrency = model.Currency != null;
            try
            {
                DateTime? endDate = model.ToDate;
                DateTime deathdate = new(9999, 12, 31);
                int zeroValue = 0;
                string defaultDate = "31/12/9999";
                string creationSource = "PORTAL";
                string ApprovalText = string.Empty;
                if (endDate == null) endDate = new DateTime(9999, 12, 31);
                else endDate = model.ToDate;

                string IDTypes;
                string personId;
                IdNumber idx = new();
                if (model.NationalityCode == 1)
                {
                    IDTypes = "NID";
                    personId = idx.FormatedIdNumber(model.IDNumber);
                }
                else
                {
                    IDTypes = "FID";
                    personId = model.IDNumber;
                }
                
                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                if (model.FromDate < DateTime.Today.AddMonths(-3))
                {
                    if (personHasCurrency)
                    {
                        cmd.CommandText = "[SelfServicePortal].[uspInsertPersonsWithCurrency]";
                        ApprovalText = " for approval ";
                    }
                    else
                    {
                        cmd.CommandText = "[SelfServicePortal].[uspInsertPersons]";
                        ApprovalText = " for approval ";
                    }
                } 
                else
                {
                    if (personHasCurrency)
                    {
                       cmd.CommandText = "[P4Portal].[uspInsertPersonsWithCurrency]";
                       ApprovalText = "";
                    }
                    else
                    {
                        cmd.CommandText = "[P4Portal].[uspInsertPersons]";
                        ApprovalText = "";
                    }
                }
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@SSNNumber", SqlDbType.VarChar, 9) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@BusinessPartnerNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@EmployerBusinessPartnerNumber", SqlDbType.VarChar) { Value = businessPartnerNumber });
                cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.VarChar, 5) { Value = model.Title });
                cmd.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.VarChar, 100) { Value = model.FirstName });
                cmd.Parameters.Add(new SqlParameter("@Surname", SqlDbType.VarChar, 100) { Value = model.Surname });
                cmd.Parameters.Add(new SqlParameter("@OtherName", SqlDbType.VarChar, 100) { Value = model.OtherName + "" });
                cmd.Parameters.Add(new SqlParameter("@Suffix", SqlDbType.VarChar, 5) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Sex", SqlDbType.VarChar, 1) { Value = model.Sex });
                cmd.Parameters.Add(new SqlParameter("@BirthDate", SqlDbType.DateTime) { Value = model.BirthDate });
                cmd.Parameters.Add(new SqlParameter("@DeathDate", SqlDbType.DateTime) { Value = deathdate });
                if (personHasCurrency)
                {
                    cmd.Parameters.Add(new SqlParameter("@Currency", SqlDbType.NVarChar, 3) { Value = model.Currency });   
                }
                cmd.Parameters.Add(new SqlParameter("@MaritalStatusCode", SqlDbType.VarChar, 1) { Value = model.MaritalStatusCode });
                cmd.Parameters.Add(new SqlParameter("@NationalityCode", SqlDbType.Int) { Value = model.NationalityCode });
                cmd.Parameters.Add(new SqlParameter("@CreationSource", SqlDbType.VarChar, 4) { Value = creationSource });
                cmd.Parameters.Add(new SqlParameter("@CitizenshipCode", SqlDbType.Int) { Value = model.CitizenshipCode });
                cmd.Parameters.Add(new SqlParameter("@TypeOfPerson", SqlDbType.Int) { Value = model.TypeOfPerson });
                cmd.Parameters.Add(new SqlParameter("@BirthDateComment", SqlDbType.VarChar, 100) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@EmploymentDateComment", SqlDbType.VarChar, 100) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = model.FromDate });
                cmd.Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = endDate });
                cmd.Parameters.Add(new SqlParameter("@EmploymentType", SqlDbType.VarChar, 10) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@WorksNumber", SqlDbType.VarChar, 20) { Value = model.WorksNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@Ministry", SqlDbType.VarChar, 250) { Value = model.Ministry + "" });
                cmd.Parameters.Add(new SqlParameter("@Occupation", SqlDbType.VarChar, 50) { Value = model.Occupation + "" });
                cmd.Parameters.Add(new SqlParameter("@NatureOfEmployment", SqlDbType.VarChar, 20) { Value = model.NatureOfEmployment });
                cmd.Parameters.Add(new SqlParameter("@StatusOfEmployment", SqlDbType.VarChar, 250) { Value = model.StatusOfEmployment });
                cmd.Parameters.Add(new SqlParameter("@SalaryOnCommencement", SqlDbType.Money) { Value = model.SalaryOnCommencement });
                cmd.Parameters.Add(new SqlParameter("@WorkStation", SqlDbType.VarChar, 50) { Value = model.WorkStation + "" });
                cmd.Parameters.Add(new SqlParameter("@Address1", SqlDbType.VarChar, 100) { Value = model.Address1 });
                cmd.Parameters.Add(new SqlParameter("@Address2", SqlDbType.VarChar, 100) { Value = model.Address2 });
                cmd.Parameters.Add(new SqlParameter("@Address3", SqlDbType.VarChar, 100) { Value = model.Address3 + "" });
                cmd.Parameters.Add(new SqlParameter("@Address4", SqlDbType.VarChar, 100) { Value = model.Address4 + "" });
                cmd.Parameters.Add(new SqlParameter("@TownCode", SqlDbType.Int) { Value = model.TownCode });
                cmd.Parameters.Add(new SqlParameter("@RegionCode", SqlDbType.VarChar, 3) { Value = model.RegionCode });
                cmd.Parameters.Add(new SqlParameter("@CountryCode", SqlDbType.VarChar, 3) { Value = model.CountryCode });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress1", SqlDbType.VarChar, 100) { Value = model.PostalAddress1 });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress2", SqlDbType.VarChar, 100) { Value = model.PostalAddress2 });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress3", SqlDbType.VarChar, 100) { Value = model.PostalAddress3 + "" });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress4", SqlDbType.VarChar, 100) { Value = model.PostalAddress4 + "" });
                cmd.Parameters.Add(new SqlParameter("@PostalTownCode", SqlDbType.Int) { Value = model.PostalTownCode });
                cmd.Parameters.Add(new SqlParameter("@ZoneCode", SqlDbType.VarChar, 10) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@PostalRegionCode", SqlDbType.VarChar, 3) { Value = model.PostalRegionCode });
                cmd.Parameters.Add(new SqlParameter("@PostalCountryCode", SqlDbType.VarChar, 3) { Value = model.PostalCountryCode });
                cmd.Parameters.Add(new SqlParameter("@MobilePhone", SqlDbType.VarChar, 20) { Value = model.MobilePhone });
                cmd.Parameters.Add(new SqlParameter("@TelephoneNumber", SqlDbType.VarChar, 20) { Value = model.TelephoneNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@EmailAddress", SqlDbType.VarChar, 100) { Value = model.EmailAddress + "" });
                cmd.Parameters.Add(new SqlParameter("@Website", SqlDbType.VarChar, 20) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@AddressValidFromDate", SqlDbType.DateTime) { Value = defaultDate });
                cmd.Parameters.Add(new SqlParameter("@AddressValidToDate", SqlDbType.DateTime) { Value = defaultDate });
                cmd.Parameters.Add(new SqlParameter("@IDType", SqlDbType.VarChar, 3) { Value = IDTypes });
                cmd.Parameters.Add(new SqlParameter("@IDNumber", SqlDbType.VarChar, 25) { Value = personId });
                cmd.Parameters.Add(new SqlParameter("@BirthCertificateNumber", SqlDbType.VarChar, 25) { Value = model.BirthCertificateNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@PassportNumber", SqlDbType.VarChar, 25) { Value = model.PassportNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@DriversLicenceNumber", SqlDbType.VarChar, 25) { Value = model.DriversLicenceNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@IDsValidFromDate", SqlDbType.DateTime) { Value = defaultDate });
                cmd.Parameters.Add(new SqlParameter("@IDsValidToDate", SqlDbType.DateTime) { Value = defaultDate });
                cmd.Parameters.Add(new SqlParameter("@BusinessPartnerNumber2", SqlDbType.BigInt, 3) { Value = zeroValue });
                cmd.Parameters.Add(new SqlParameter("@BusinessPartnerNumber3", SqlDbType.BigInt, 3) { Value = zeroValue });
                cmd.Parameters.Add(new SqlParameter("@RelationshipFromDate", SqlDbType.DateTime) { Value = defaultDate });
                cmd.Parameters.Add(new SqlParameter("@RelationshipToDate", SqlDbType.DateTime) { Value = defaultDate });
                cmd.Parameters.Add(new SqlParameter("@DisabilityIndicator", SqlDbType.VarChar, 1) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@EducationIndicator", SqlDbType.VarChar, 1) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@EducationFromDate", SqlDbType.DateTime) { Value = defaultDate });
                cmd.Parameters.Add(new SqlParameter("@EducationToDate", SqlDbType.DateTime) { Value = defaultDate });
                cmd.Parameters.Add(new SqlParameter("@RelationshipTypeCode", SqlDbType.VarChar, 10) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@SchemeType", SqlDbType.VarChar, 15) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@BankPrioritySequence", SqlDbType.Int) { Value = zeroValue });
                cmd.Parameters.Add(new SqlParameter("@BankCode", SqlDbType.VarChar, 15) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@BranchCode", SqlDbType.VarChar, 15) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@AccountNumber", SqlDbType.VarChar, 20) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 60) { Value = userName });
                cmd.Parameters.Add(new SqlParameter("@UserId ", SqlDbType.Int) { Value = zeroValue });
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 150) { Direction = ParameterDirection.Output });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                await cmd.ExecuteNonQueryAsync();
                AddEmployeeResult responseAddEmployee = new();
                responseAddEmployee.RowsAffected = (int)cmd.Parameters["@RowsAffected"].Value;
                responseAddEmployee.ErrorMessage = Convert.ToString(cmd.Parameters["@ErrorMessage"].Value);
                responseAddEmployee.SSN = Convert.ToString(cmd.Parameters["@SSNNumber"].Value);
                responseAddEmployee.BusinessPartnerNumber = Convert.ToString(cmd.Parameters["@BusinessPartnerNumber"].Value);

                if (responseAddEmployee.RowsAffected <= 0)
                {
                    return new()
                    {
                        IsSuccessful = false,
                        Message = responseAddEmployee.ErrorMessage
                    };
                }
                else
                {
                    string msg = string.Concat(responseAddEmployee.ErrorMessage, ApprovalText , ". Details are as follows SSN: ",  responseAddEmployee.SSN,  " and BPN: " , responseAddEmployee.BusinessPartnerNumber);
                    //Serilog.Log.Information($"Register Employee => {msg}.");
                    return new()
                    {
                        IsSuccessful = true,
                        Message = msg
                    };
                }
            }
            catch (Exception exception)
            {
                //Serilog.Log.Information($"Register Employee => {exception.Message}. An error occurred while trying to Register Employee with Id number : {model.IDNumber}.");
                return new()
                {
                    IsSuccessful = false,
                    Message = $"An error occurred while trying to Register Employee with Id number : {model.IDNumber}."
                };
            }
        }

        public async Task<StatusResponse> UpdateEmployeeAsync(PersonIDAddress model, string userName, long businessPartnerNumber)
        {
            try
            {
                int zeroValue = 0;
                DateTime defaultDate = new(9999, 12, 31);
                string creationSource = "PORTAL";
                //string personId;
                //IDNumber idx = new IDNumber();
                //if (model.NationalityCode == 1)
                //    personId = idx.FormatedIdNumber(model.IDNumber);
                //else personId = model.IDNumber;

                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[REG].[uspUpdatePersonAndAddress]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@BusinessPartnerNumber", SqlDbType.BigInt) { Value = model.BusinessPartnerNumber });
                cmd.Parameters.Add(new SqlParameter("@SSNNumber", SqlDbType.VarChar, 9) { Value = model.SSNNumber });
                cmd.Parameters.Add(new SqlParameter("@EmployerBusinessPartnerNumber", SqlDbType.VarChar) { Value = businessPartnerNumber });
                cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.VarChar, 5) { Value = model.Title });
                cmd.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.VarChar, 100) { Value = model.FirstName });
                cmd.Parameters.Add(new SqlParameter("@Surname", SqlDbType.VarChar, 100) { Value = model.Surname });
                cmd.Parameters.Add(new SqlParameter("@OtherName", SqlDbType.VarChar, 100) { Value = model.OtherName + "" });
                cmd.Parameters.Add(new SqlParameter("@Suffix", SqlDbType.VarChar, 5) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Sex", SqlDbType.VarChar, 1) { Value = model.Sex });
                cmd.Parameters.Add(new SqlParameter("@BirthDate", SqlDbType.DateTime) { Value = model.BirthDate });
                cmd.Parameters.Add(new SqlParameter("@DeathDate", SqlDbType.DateTime) { Value = defaultDate });
                cmd.Parameters.Add(new SqlParameter("@MaritalStatusCode", SqlDbType.VarChar, 1) { Value = model.MaritalStatusCode });
                cmd.Parameters.Add(new SqlParameter("@NationalityCode", SqlDbType.Int) { Value = model.NationalityCode });
                cmd.Parameters.Add(new SqlParameter("@CreationSource", SqlDbType.VarChar, 4) { Value = creationSource });
                cmd.Parameters.Add(new SqlParameter("@CitizenshipCode", SqlDbType.Int) { Value = model.CitizenshipCode });
                cmd.Parameters.Add(new SqlParameter("@TypeOfPerson", SqlDbType.Int) { Value = model.TypeOfPerson });
                cmd.Parameters.Add(new SqlParameter("@BirthDateComment", SqlDbType.VarChar, 100) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@EmploymentDateComment", SqlDbType.VarChar, 100) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Address1", SqlDbType.VarChar, 100) { Value = model.Address1 });
                cmd.Parameters.Add(new SqlParameter("@Address2", SqlDbType.VarChar, 100) { Value = model.Address2 });
                cmd.Parameters.Add(new SqlParameter("@Address3", SqlDbType.VarChar, 100) { Value = model.Address3 + "" });
                cmd.Parameters.Add(new SqlParameter("@Address4", SqlDbType.VarChar, 100) { Value = model.Address4 + "" });
                cmd.Parameters.Add(new SqlParameter("@TownCode", SqlDbType.Int) { Value = model.TownCode });
                cmd.Parameters.Add(new SqlParameter("@RegionCode", SqlDbType.VarChar, 3) { Value = model.RegionCode });
                cmd.Parameters.Add(new SqlParameter("@CountryCode", SqlDbType.VarChar, 3) { Value = model.CountryCode });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress1", SqlDbType.VarChar, 100) { Value = model.PostalAddress1 });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress2", SqlDbType.VarChar, 100) { Value = model.PostalAddress2 });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress3", SqlDbType.VarChar, 100) { Value = model.PostalAddress3 + "" });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress4", SqlDbType.VarChar, 100) { Value = model.PostalAddress4 + "" });
                cmd.Parameters.Add(new SqlParameter("@PostalTownCode", SqlDbType.Int) { Value = model.PostalTownCode });
                cmd.Parameters.Add(new SqlParameter("@ZoneCode", SqlDbType.VarChar, 10) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@PostalRegionCode", SqlDbType.VarChar, 3) { Value = model.PostalRegionCode });
                cmd.Parameters.Add(new SqlParameter("@PostalCountryCode", SqlDbType.VarChar, 3) { Value = model.PostalCountryCode });
                cmd.Parameters.Add(new SqlParameter("@MobilePhone", SqlDbType.VarChar, 20) { Value = model.MobilePhone });
                cmd.Parameters.Add(new SqlParameter("@TelephoneNumber", SqlDbType.VarChar, 20) { Value = model.TelephoneNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@EmailAddress", SqlDbType.VarChar, 100) { Value = model.EmailAddress + "" });
                cmd.Parameters.Add(new SqlParameter("@Website", SqlDbType.VarChar, 20) { Value = DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@AddressValidFromDate", SqlDbType.DateTime) { Value = defaultDate });
                cmd.Parameters.Add(new SqlParameter("@AddressValidToDate", SqlDbType.DateTime) { Value = defaultDate });
                cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar, 120) { Value = userName });
                cmd.Parameters.Add(new SqlParameter("@UserId ", SqlDbType.BigInt, 60) { Value = zeroValue });
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 150) { Direction = ParameterDirection.Output });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                await cmd.ExecuteNonQueryAsync();
                updateEmployeeResult responseAddEmployee = new updateEmployeeResult();
                responseAddEmployee.RowsAffected = (int)cmd.Parameters["@RowsAffected"].Value;
                responseAddEmployee.ErrorMessage = Convert.ToString(cmd.Parameters["@ErrorMessage"].Value);

                if (responseAddEmployee.RowsAffected <= 0)
                {
                    //Serilog.Log.Information($"Update Employee => SSN : {model.SSNNumber}, Error - {responseAddEmployee.ErrorMessage}.");
                    return new()
                    {
                        IsSuccessful = false,
                        Message = responseAddEmployee.ErrorMessage
                    };
                }
                else
                {
                    string msg = "Record successfully updated!";
                    //Serilog.Log.Information($"Update Employee => Record successfully updated with SSN : {model.SSNNumber}.");
                    return new()
                    {
                        IsSuccessful = true,
                        Message = msg
                    };
                }
            }
            catch (Exception exception)
            {
                //Serilog.Log.Information($"Update Employee => SSN : {model.SSNNumber}, Error - {exception.Message}");
                return new()
                {
                    IsSuccessful = false,
                    Message = $"An error occurred while trying to update Employee with Id number : {model.IDNumber}."
                };
            }
        }
        
        /*
string empStartDate,
                DateTime? endDates,string empCurrency, string empStartSalary, string empWorksNumber, string empWorkStation,
                string empOccupation, string empNatureOfEmp, string empStatusEmp,
                string empMinistry, string personBP, long BPN, string userName, string TradeName
 */

        public async Task<StatusResponse> AddEmploymentAsync(AddEmploymentRequestDto addEmploymentRequestDto)
        {
            const int zeroValue = 0;
            const string creationSource = "PORTAL";
            string strSuccessMsg = "Record successfully saved.";
            
            try
            {
                using (DbCommand dbCommand = _context.Database.GetDbConnection().CreateCommand())
                {
                    if (Convert.ToDateTime(addEmploymentRequestDto.StartDate) < DateTime.Today.AddMonths(-3))
                    {
                        dbCommand.CommandText = "[SelfServicePortal].[uspInsertEmploymentFromPortal]";
                        strSuccessMsg = "Record have been successfully submitted for approval.";
                    }
                    else
                    {
                        dbCommand.CommandText = "[REG].[uspInsertEmploymentWithCurrency]";

                        long employeeBusinessPartnerNumber = addEmploymentRequestDto.EmployeeBusinessPartnerNumber;

                        bool hasActiveRetirementPension = 
                            await HasRetirementPensionAsync(employeeBusinessPartnerNumber);
                        
                        if (hasActiveRetirementPension)
                        {
                            bool hasTerminatedRetirementPension = await AutoSuspendClaimOnRemploymentAsync(
                                employeeBusinessPartnerNumber, 
                                addEmploymentRequestDto.EmployerBusinessPartnerNumber, 
                                addEmploymentRequestDto.TradeName,
                                addEmploymentRequestDto.StartDate, 
                                "", 
                                "N", 
                                addEmploymentRequestDto.CurrentUser, 0);
                            
                            if (hasTerminatedRetirementPension is false)
                            {
                                return new StatusResponse
                                {
                                    IsSuccessful = false,
                                    Message = "Record not saved.Ensure you have provided the correct information and try again."
                                };
                            }
                        }
                    }

                    addEmploymentRequestDto.EndDate ??= DateTime.Parse("9999-12-31");

                    dbCommand.CommandType = CommandType.StoredProcedure;
                    dbCommand.Parameters.Add(new SqlParameter("@BusinessPartnerNumber", SqlDbType.BigInt) 
                        { Value = addEmploymentRequestDto.EmployeeBusinessPartnerNumber });
                    dbCommand.Parameters.Add(new SqlParameter("@EmployerBusinessPartnerNumber", SqlDbType.BigInt) 
                        { Value = addEmploymentRequestDto.EmployerBusinessPartnerNumber });
                    dbCommand.Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime) 
                        { Value = addEmploymentRequestDto.StartDate });
                    dbCommand.Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime) 
                        { Value = addEmploymentRequestDto.EndDate });
                    dbCommand.Parameters.Add(new SqlParameter("@Currency", SqlDbType.VarChar, 3) 
                        { Value = addEmploymentRequestDto.Currency + "" });
                    dbCommand.Parameters.Add(new SqlParameter("@EmploymentType", SqlDbType.VarChar, 1) 
                        { Value = string.Empty + "" });
                    dbCommand.Parameters.Add(new SqlParameter("@WorksNumber", SqlDbType.VarChar, 20) 
                        { Value = addEmploymentRequestDto.WorksNumber + "" });
                    dbCommand.Parameters.Add(new SqlParameter("@Ministry", SqlDbType.VarChar, 250) 
                        { Value = addEmploymentRequestDto.Ministry + "" });
                    dbCommand.Parameters.Add(new SqlParameter("@Occupation", SqlDbType.VarChar, 50) 
                        { Value = addEmploymentRequestDto.Occupation });
                    dbCommand.Parameters.Add(new SqlParameter("@NatureOfEmployment", SqlDbType.VarChar, 20) 
                        { Value = addEmploymentRequestDto.NatureOfEmployment + "" });
                    dbCommand.Parameters.Add(new SqlParameter("@StatusOfEmployment", SqlDbType.VarChar, 250) 
                        { Value = addEmploymentRequestDto.EmploymentStatus + "" });
                    dbCommand.Parameters.Add(new SqlParameter("@SalaryOnCommencement", SqlDbType.Money) 
                        { Value = Convert.ToDouble(addEmploymentRequestDto.StartSalary) });
                    dbCommand.Parameters.Add(new SqlParameter("@WorkStation", SqlDbType.VarChar, 50) 
                        { Value = addEmploymentRequestDto.WorkStation + "" });
                    dbCommand.Parameters.Add(new SqlParameter("@CreationSource", SqlDbType.VarChar, 4) 
                        { Value = creationSource });
                    dbCommand.Parameters.Add(new SqlParameter("@EmploymentDateComment", SqlDbType.VarChar, 100) 
                        { Value = string.Empty + "" });
                    dbCommand.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 20) 
                        { Value = addEmploymentRequestDto.CurrentUser });
                    dbCommand.Parameters.Add(new SqlParameter("@UserId", SqlDbType.BigInt) 
                        { Value = zeroValue });
                    dbCommand.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) 
                        { Direction = ParameterDirection.Output });
                    dbCommand.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt) 
                        { Direction = ParameterDirection.Output });
                    dbCommand.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 200) 
                        { Direction = ParameterDirection.Output });
                    
                    if (dbCommand.Connection is not null && dbCommand.Connection.State != ConnectionState.Open)
                    {
                        await dbCommand.Connection.OpenAsync();
                    }
                    
                    await dbCommand.ExecuteNonQueryAsync();
                    
                    ActionResponse responseUpdateEmployment = new ActionResponse
                    {
                        RowsAffected = Convert.ToInt32(dbCommand.Parameters["@RowsAffected"].Value),
                        ErrorMessage = Convert.ToString(dbCommand.Parameters["@ErrorMessage"].Value)
                    };

                    string responseMessage;
                    
                    if (responseUpdateEmployment.RowsAffected <= 0)
                    {
                        if (responseUpdateEmployment.ErrorMessage?.Length == 0)
                        {
                            responseMessage = 
                                "Record not saved. Ensure you've provided the correct information and try again.";
                            
                            return new StatusResponse
                            {
                                IsSuccessful = false,
                                Message = responseMessage,
                            };
                        }

                        responseMessage = responseUpdateEmployment.ErrorMessage;
                        
                        return new StatusResponse
                        {
                            IsSuccessful = false,
                            Message = responseMessage,
                        };
                    }
                    
                    responseMessage = strSuccessMsg;
                    return new StatusResponse
                    {
                        IsSuccessful = true,
                        Message = responseMessage,
                    };
                }
            }
            catch(Exception exception)
            {
                return new StatusResponse
                {
                    IsSuccessful = true,
                    Message = $"An error occurred while adding an employment for person with BPN : " +
                              $"{addEmploymentRequestDto.EmployeeBusinessPartnerNumber}",
                };
            }
        }

        public async Task<StatusResponse> UpdateEmploymentAsync(string StartDate, DateTime? endDates, string StartingSalary, string WorksNumber,
                                string WorkStation, string Occupation, string NatureofEmployment, string StatusofEmployment, string Ministry,
                                string PersonBP, string EmployerBP, string EmploymentSq, string userName)
        {
            try
            {
                string creationSource = "PORTAL";
                int zeroValue = 0;
                string result = string.Empty;

                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[REG].[uspUpdateEmployment]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@BusinessPartnerNumber", SqlDbType.BigInt) { Value = Convert.ToInt64(PersonBP) });
                cmd.Parameters.Add(new SqlParameter("@EmployerBusinessPartnerNumber", SqlDbType.BigInt) { Value = Convert.ToInt64(EmployerBP) });
                cmd.Parameters.Add(new SqlParameter("@EmploymentCount", SqlDbType.Int) { Value = Convert.ToInt32(EmploymentSq) });
                cmd.Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = StartDate });
                cmd.Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = endDates });
                cmd.Parameters.Add(new SqlParameter("@EmploymentType", SqlDbType.VarChar, 1) { Value = string.Empty + "" });
                cmd.Parameters.Add(new SqlParameter("@WorksNumber", SqlDbType.VarChar, 20) { Value = WorksNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@Ministry", SqlDbType.VarChar, 250) { Value = Ministry + "" });
                cmd.Parameters.Add(new SqlParameter("@Occupation", SqlDbType.VarChar, 50) { Value = Occupation });
                cmd.Parameters.Add(new SqlParameter("@NatureOfEmployment", SqlDbType.VarChar, 20) { Value = NatureofEmployment });
                cmd.Parameters.Add(new SqlParameter("@StatusOfEmployment", SqlDbType.VarChar, 250) { Value = StatusofEmployment });
                cmd.Parameters.Add(new SqlParameter("@SalaryOnCommencement", SqlDbType.Money) { Value = Convert.ToDouble(StartingSalary) });
                cmd.Parameters.Add(new SqlParameter("@WorkStation", SqlDbType.VarChar, 50) { Value = WorkStation + "" });
                cmd.Parameters.Add(new SqlParameter("@CreationSource", SqlDbType.VarChar, 4) { Value = creationSource });
                cmd.Parameters.Add(new SqlParameter("@EmploymentDateComment", SqlDbType.VarChar, 100) { Value = string.Empty + "" });
                cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 20) { Value = userName });
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.BigInt) { Value = zeroValue });
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 200) { Direction = ParameterDirection.Output });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                await cmd.ExecuteNonQueryAsync();
                ActionResponse responseUpdateEmployment = new ActionResponse();
                responseUpdateEmployment.RowsAffected = Convert.ToInt32(cmd.Parameters["@RowsAffected"].Value);
                responseUpdateEmployment.ErrorMessage = Convert.ToString(cmd.Parameters["@ErrorMessage"].Value);
                if (responseUpdateEmployment.RowsAffected <= 0)
                {
                    if (responseUpdateEmployment.ErrorMessage.ToString().Length == 0)
                    {
                        result = "Record not saved. An error occured while processing your record.";
                        //Serilog.Log.Error($"Update Employment =>Attempt to update employment for person with BPN - {PersonBP} to employer with BPN - {EmployerBP}, with sequence {EmploymentSq}. {result}");
                        return new()
                        {
                            IsSuccessful = true,
                            Message = result,
                        };
                    }
                    else
                    {
                        result = responseUpdateEmployment.ErrorMessage;
                        //Serilog.Log.Error($"Update Employment => Attempt to update employment for person with BPN - {PersonBP} to employer with BPN - {EmployerBP}, with sequence {EmploymentSq}. Record not saved with error - { result}");
                        return new()
                        {
                            IsSuccessful = true,
                            Message = result,
                        };
                    }
                }
                else
                {
                    result = $"Record successfully updated.";
                    //Serilog.Log.Information($"Update Employment =>Updated employment for person with BPN - {PersonBP} to employer with BPN - {PersonBP}, with sequence {EmploymentSq}");
                    return new()
                    {
                        IsSuccessful = true,
                        Message = result,
                    };
                }
            }
            catch(Exception exception)
            {
                //Serilog.Log.Error($"Update Employment => Attempt to update employment for person with BPN - {PersonBP} to employer with BPN - {EmployerBP}, with sequence {EmploymentSq}. Record not saved with error - {exception.Message}");                return new()
                return new()
                {
                    IsSuccessful = false,
                    Message = $"An error occured while updating employemt for person with BPN {PersonBP}",
                };
            }
        }
        public async Task<StatusResponse> MassInsertEmployeeAsync(MassRegistrationEmployeeDto personRecord, long EmployerBPN, string userName)
        {
            try
            {
                string creationSource = "PORTAL";
                DateTime? endDate = new DateTime(9999, 12, 31);
                DateTime deathdate = new DateTime(9999, 12, 31);
                IdNumber idx = new();
                int nationalityCode;
                if (personRecord.Nationality == "ZW") nationalityCode = 1;
                else nationalityCode = 2;
                string gender;
                if (personRecord.Title == "MR") gender = "M";
                else gender = "F";
                int natureOfEmploymentCode;
                if (personRecord.NatureofEmployment == "ORDINARY") natureOfEmploymentCode = 1;
                else natureOfEmploymentCode = 0;
                string countryCode;
                if (personRecord.Country == "ZW") countryCode = "ZWE";
                else countryCode = "ZWE";

                using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
                {
                    cmd.CommandText = "[REG].[uspMassRegInsertPersons]";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@SSNNumber", SqlDbType.VarChar, 9) { Direction = ParameterDirection.Output });
                    cmd.Parameters.Add(new SqlParameter("@BusinessPartnerNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                    cmd.Parameters.Add(new SqlParameter("@EmployerBusinessPartnerNumber", SqlDbType.BigInt) { Value = EmployerBPN });
                    cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.VarChar, 5) { Value = personRecord.Title + "" });
                    cmd.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.VarChar, 100) { Value = personRecord.Firstname + "" });
                    cmd.Parameters.Add(new SqlParameter("@Surname", SqlDbType.VarChar, 100) { Value = personRecord.Surname + "" });
                    cmd.Parameters.Add(new SqlParameter("@OtherName", SqlDbType.VarChar, 100) { Value = personRecord.OtherName + "" });
                    cmd.Parameters.Add(new SqlParameter("@Sex", SqlDbType.VarChar, 1) { Value = gender + "" });
                    cmd.Parameters.Add(new SqlParameter("@Suffix", SqlDbType.VarChar, 5) { Value = "" });
                    cmd.Parameters.Add(new SqlParameter("@BirthDate", SqlDbType.DateTime) { Value = personRecord.BirthDate });
                    cmd.Parameters.Add(new SqlParameter("@DeathDate", SqlDbType.DateTime) { Value = deathdate });
                    cmd.Parameters.Add(new SqlParameter("@MaritalStatusCode", SqlDbType.VarChar, 1) { Value = personRecord.MaritalStatus });
                    cmd.Parameters.Add(new SqlParameter("@NationalityCode", SqlDbType.Int) { Value = nationalityCode });
                    cmd.Parameters.Add(new SqlParameter("@CreationSource", SqlDbType.VarChar, 4) { Value = creationSource + "" });
                    cmd.Parameters.Add(new SqlParameter("@CitizenshipCode", SqlDbType.Int) { Value = 40 });
                    cmd.Parameters.Add(new SqlParameter("@TypeOfPerson", SqlDbType.Int) { Value = 0 });
                    cmd.Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = personRecord.DateofEmployment });
                    cmd.Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = endDate });
                    cmd.Parameters.Add(new SqlParameter("@EmploymentType", SqlDbType.VarChar, 1) { Value = "1" });
                    cmd.Parameters.Add(new SqlParameter("@WorksNumber", SqlDbType.VarChar, 20) { Value = personRecord.CurrentWorksNumber + "" });
                    cmd.Parameters.Add(new SqlParameter("@Ministry", SqlDbType.VarChar, 250) { Value = personRecord.Ministry + "" });
                    cmd.Parameters.Add(new SqlParameter("@Occupation", SqlDbType.VarChar, 50) { Value = personRecord.Occupation + "" });
                    cmd.Parameters.Add(new SqlParameter("@NatureOfEmployment", SqlDbType.VarChar, 20) { Value = natureOfEmploymentCode + "" });
                    cmd.Parameters.Add(new SqlParameter("@StatusOfEmployment", SqlDbType.VarChar, 250) { Value = "3" });
                    cmd.Parameters.Add(new SqlParameter("@SalaryOnCommencement", SqlDbType.Money) { Value = personRecord.Salary });
                    cmd.Parameters.Add(new SqlParameter("@WorkStation", SqlDbType.VarChar, 50) { Value = personRecord.Station + "" });
                    cmd.Parameters.Add(new SqlParameter("@Address1", SqlDbType.VarChar, 100) { Value = personRecord.Streetnumber + "" });
                    cmd.Parameters.Add(new SqlParameter("@Address2", SqlDbType.VarChar, 100) { Value = personRecord.StreetName + "" });
                    cmd.Parameters.Add(new SqlParameter("@Address3", SqlDbType.VarChar, 100) { Value = personRecord.Surburb + "" });
                    cmd.Parameters.Add(new SqlParameter("@Address4", SqlDbType.VarChar, 100) { Value = personRecord.Town + "" });
                    cmd.Parameters.Add(new SqlParameter("@TownCode", SqlDbType.Int) { Value = 100 });
                    cmd.Parameters.Add(new SqlParameter("@PostalTownCode", SqlDbType.Int) { Value = 100 });
                    cmd.Parameters.Add(new SqlParameter("@RegionCode", SqlDbType.VarChar, 10) { Value = personRecord.Region + "" });
                    cmd.Parameters.Add(new SqlParameter("@CountryCode", SqlDbType.VarChar, 3) { Value = countryCode + "" });
                    cmd.Parameters.Add(new SqlParameter("@PostalAddress1", SqlDbType.VarChar, 100) { Value = personRecord.Streetnumber + "" });
                    cmd.Parameters.Add(new SqlParameter("@PostalAddress2", SqlDbType.VarChar, 100) { Value = personRecord.StreetName + "" });
                    cmd.Parameters.Add(new SqlParameter("@PostalAddress3", SqlDbType.VarChar, 100) { Value = personRecord.Surburb + "" });
                    cmd.Parameters.Add(new SqlParameter("@PostalAddress4", SqlDbType.VarChar, 100) { Value = personRecord.Town + "" });
                    cmd.Parameters.Add(new SqlParameter("@ZoneCode", SqlDbType.VarChar, 10) { Value = "" });
                    cmd.Parameters.Add(new SqlParameter("@PostalRegionCode", SqlDbType.VarChar, 10) { Value = personRecord.Region + "" });
                    cmd.Parameters.Add(new SqlParameter("@PostalCountryCode", SqlDbType.VarChar, 3) { Value = countryCode + "" });
                    cmd.Parameters.Add(new SqlParameter("@MobilePhone", SqlDbType.VarChar, 20) { Value = personRecord.TelePhoneNumber + "" });
                    cmd.Parameters.Add(new SqlParameter("@TelephoneNumber", SqlDbType.VarChar, 20) { Value = personRecord.TelePhoneNumber + "" });
                    cmd.Parameters.Add(new SqlParameter("@EmailAddress", SqlDbType.VarChar, 100) { Value = personRecord.EmailAddress + "" });
                    cmd.Parameters.Add(new SqlParameter("@Website", SqlDbType.VarChar, 100) { Value = "" });
                    cmd.Parameters.Add(new SqlParameter("@AddressValidFromDate", SqlDbType.DateTime) { Value = endDate });
                    cmd.Parameters.Add(new SqlParameter("@AddressValidToDate", SqlDbType.DateTime) { Value = endDate });
                    cmd.Parameters.Add(new SqlParameter("@IDNumber", SqlDbType.VarChar, 25) { Value = idx.FormatedIdNumber(personRecord.NationalIdNumber) + "" });
                    cmd.Parameters.Add(new SqlParameter("@BirthCertificateNumber", SqlDbType.VarChar, 25) { Value = personRecord.BirthCertificatenumber + "" });
                    cmd.Parameters.Add(new SqlParameter("@PassportNumber", SqlDbType.VarChar, 25) { Value = personRecord.PassportNumber + "" });
                    cmd.Parameters.Add(new SqlParameter("@DriversLicenceNumber", SqlDbType.VarChar, 25) { Value = personRecord.DriversLicenceNumber + "" });
                    cmd.Parameters.Add(new SqlParameter("@IDsValidFromDate", SqlDbType.DateTime) { Value = endDate });
                    cmd.Parameters.Add(new SqlParameter("@IDsValidToDate", SqlDbType.DateTime) { Value = endDate });
                    cmd.Parameters.Add(new SqlParameter("@BatchNumber", SqlDbType.VarChar, 50) { Value = personRecord.BatchNo + "" });
                    cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 20) { Value = userName + "" });
                    cmd.Parameters.Add(new SqlParameter("@UserId ", SqlDbType.BigInt) { Value = 0 });
                    cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                    cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                    cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 200) { Direction = ParameterDirection.Output });
                    if (cmd.Connection.State != ConnectionState.Open)
                    {
                        cmd.Connection.Open();
                    }

                    await cmd.ExecuteNonQueryAsync();
                    AddEmployeeResult responseAddEmployee = new AddEmployeeResult();
                    responseAddEmployee.RowsAffected = (int)cmd.Parameters["@RowsAffected"].Value;
                    responseAddEmployee.ErrorMessage = Convert.ToString(cmd.Parameters["@ErrorMessage"].Value);
                    responseAddEmployee.SSN = Convert.ToString(cmd.Parameters["@SSNNumber"].Value);
                    responseAddEmployee.BusinessPartnerNumber = Convert.ToString(cmd.Parameters["@BusinessPartnerNumber"].Value);

                    if (responseAddEmployee.RowsAffected <= 0)
                    {
                        //personRecord.IsOK = "False";
                        //personRecord.ErrMsg = responseAddEmployee.ErrorMessage;
                        return new()
                        {
                            IsSuccessful = false,
                            Message = responseAddEmployee.ErrorMessage
                        };

                    }
                    else
                    {
                        return new()
                        {
                            IsSuccessful = true,
                            Message = ""
                        };
                        //personRecord.IsOK = "True";
                    }
                }
            }
            catch(Exception exception)
            {
                return new()
                {
                    IsSuccessful = false,
                    Message = exception.Message
                };
            }
        }


        public async Task<StatusResponse> InsertMassTerminationBatch(string batchNumber)
        {
            try
            {
                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[REG].[uspMassTerminationInsertBatch]";
                cmd.Parameters.Add(new SqlParameter("@BatchNumber", SqlDbType.VarChar, 50) { Value = batchNumber });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                int a = await cmd.ExecuteNonQueryAsync();
                if (a == 0)
                {
                    return new()
                    {
                        IsSuccessful = false,
                        Message = "Failed to save Mass Employee Termination Batch Number.",
                    };
                }
                else
                {
                    return new()
                    {
                        IsSuccessful = true,
                        Message = "",
                    };
                }
                
            }
            catch(Exception exception)
            {
                //Serilog.Log.Error($"Mass Employee Termination => Failed to save Mass Employee Termination Batch Number. {exception.Message}");
                return new()
                {
                    IsSuccessful = false,
                    Message = "Failed to save Mass Employee Termination Batch Number.",
                };
            }
        }

        public async Task<StatusResponse> MassTerminateEmploymentAsync(MassTerminationEmployeeDto personRecord, string userName)
        {
            try
            {
                DateTime? endDate = new DateTime(9999, 12, 31);
                DateTime deathdate = new(9999, 12, 31);

                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[REG].[uspMassTerminationOfEmploymentBySSR]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@SSNNumber", SqlDbType.VarChar, 9) { Value = personRecord.SSNNumber });
                cmd.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.VarChar, 9) { Value = personRecord.SSRNumber });
                cmd.Parameters.Add(new SqlParameter("@BatchNumber", SqlDbType.VarChar, 50) { Value = personRecord.BatchNo });
                cmd.Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = personRecord.TerminationDate });
                cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 20) { Value = userName });
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 200) { Direction = ParameterDirection.Output });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }

                await cmd.ExecuteNonQueryAsync();
                AddEmployeeResult responseAddEmployee = new();
                responseAddEmployee.RowsAffected = (int)cmd.Parameters["@RowsAffected"].Value;
                responseAddEmployee.ErrorMessage = Convert.ToString(cmd.Parameters["@ErrorMessage"].Value);
                //responseAddEmployee.SSN = Convert.ToString(cmd.Parameters["@SSNNumber"].Value);
                //responseAddEmployee.BusinessPartnerNumber = Convert.ToString(cmd.Parameters["@BusinessPartnerNumber"].Value);

                if (responseAddEmployee.RowsAffected <= 0)
                {
                    personRecord.IsOK = "False";
                    personRecord.ErrMsg = responseAddEmployee.ErrorMessage;
                    return new()
                    {
                        IsSuccessful = false,
                        Message = personRecord.ErrMsg,
                    };
                }
                else
                {
                    personRecord.IsOK = "True";
                    return new()
                    {
                        IsSuccessful = true,
                        Message = "",
                    };
                }
            }
            catch (Exception exception)
            {
                return new()
                {
                    IsSuccessful = false,
                    Message = exception.Message
                };
            }
        }

        private async Task<bool> HasRetirementPensionAsync(long EmployeeBPNumber)
        {
            using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd.CommandText = "[POBS].[uspHasRetirementPension]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@BPNumber", SqlDbType.BigInt) { Value = EmployeeBPNumber });
                cmd.Parameters.Add(new SqlParameter("@Age", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@HasPension", SqlDbType.NVarChar, 1) { Direction = ParameterDirection.Output });

                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                await cmd.ExecuteNonQueryAsync();

                Int32 Age = Convert.ToInt32(cmd.Parameters["@Age"].Value);
                string HasPension = Convert.ToString(cmd.Parameters["@HasPension"].Value);

                if (Age < 65 && HasPension.Equals("Y")) return true;
                else return false;
            }
        }

        private async Task<bool> AutoSuspendClaimOnRemploymentAsync(long EmployeeBusinessPartnerNumber, long EmployerBusinessPartnerNumber, string TradeName, DateTime EmploymentFromDate,
                                                            string OverrideReason, string HasOverride, string UserName, int UserID)
        {
            try
            {

            
            using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
            {
                cmd.CommandText = "[POBS].[uspAutoSuspendClaimOnRemployment]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@BPNumber", SqlDbType.BigInt) { Value = EmployeeBusinessPartnerNumber });
                cmd.Parameters.Add(new SqlParameter("@EmployerBPNumber", SqlDbType.BigInt) { Value = EmployerBusinessPartnerNumber });
                cmd.Parameters.Add(new SqlParameter("@TradeName", SqlDbType.NVarChar, 60) { Value = TradeName });
                cmd.Parameters.Add(new SqlParameter("@EmploymentFromDate", SqlDbType.DateTime) { Value = EmploymentFromDate });
                cmd.Parameters.Add(new SqlParameter("@OverrideReason", SqlDbType.NVarChar, 200) { Value = OverrideReason });
                cmd.Parameters.Add(new SqlParameter("@HasOverride", SqlDbType.NVarChar, 1) { Value = HasOverride });
                cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar, 60) { Value = UserName });
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = 0 });
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output });

                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                await cmd.ExecuteNonQueryAsync();

                Int32 rowsfound = Convert.ToInt32(cmd.Parameters["@RowsAffected"].Value);

                if (rowsfound <= 0) return false;
                else return true;
            }
            }catch (Exception ex)
            {
                string msg = ex.Message;
                return false;
            }
        }


        public async Task<StatusResponse> TerminateEmploymentAsync(string StartDate, DateTime? endDates,
                                string PersonBP, string EmployerBP, string EmploymentSq, string userName)
        {
            try
            {
                string creationSource = "PORTAL";
                string result = string.Empty;
                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[REG].[uspTerminateEmployment]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@BusinessPartnerNumber", SqlDbType.BigInt) { Value = Convert.ToInt64(PersonBP) });
                cmd.Parameters.Add(new SqlParameter("@EmployerBusinessPartnerNumber", SqlDbType.BigInt) { Value = Convert.ToInt64(EmployerBP) });
                cmd.Parameters.Add(new SqlParameter("@EmploymentCount", SqlDbType.Int) { Value = Convert.ToInt32(EmploymentSq) });
                cmd.Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime) { Value = StartDate });
                cmd.Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime) { Value = endDates });
                cmd.Parameters.Add(new SqlParameter("@CreationSource", SqlDbType.VarChar, 4) { Value = creationSource });
                cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 20) { Value = userName });
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 200) { Direction = ParameterDirection.Output });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                await cmd.ExecuteNonQueryAsync();
                ActionResponse responseUpdateEmployment = new();
                responseUpdateEmployment.RowsAffected = Convert.ToInt32(cmd.Parameters["@RowsAffected"].Value);
                responseUpdateEmployment.ErrorMessage = Convert.ToString(cmd.Parameters["@ErrorMessage"].Value);
                if (responseUpdateEmployment.RowsAffected <= 0)
                {
                    if (responseUpdateEmployment.ErrorMessage.ToString().Length == 0)
                    {
                        result = "Record not saved. An error occured while processing your record.";
                       // Serilog.Log.Error($"Terminate Employment =>Attempt to terminate employment for person with BPN - {PersonBP} to employer with BPN - {EmployerBP}, with sequence {EmploymentSq}. {result}");
                        return new()
                        {
                            IsSuccessful = true,
                            Message = result,
                        };
                    }
                    else
                    {
                        result = responseUpdateEmployment.ErrorMessage;
                       // Serilog.Log.Error($"Terminate Employment => Attempt to terminate employment for person with BPN - {PersonBP} to employer with BPN - {EmployerBP}, with sequence {EmploymentSq}. Record not saved with error - { result}");
                        return new()
                        {
                            IsSuccessful = true,
                            Message = result,
                        };
                    }
                }
                else
                {
                    result = $"Employee termination successful.";
                    //Serilog.Log.Information($"Terminate Employment =>Terminated employment for person with BPN - {PersonBP} to employer with BPN - {PersonBP}, with sequence {EmploymentSq}");
                    return new()
                    {
                        IsSuccessful = true,
                        Message = result,
                    };
                }
            }
            catch (Exception exception)
            {
                // Serilog.Log.Error($"Terminate Employment => Attempt to terminate employment for person with BPN - {PersonBP} to employer with BPN - {EmployerBP}, with sequence {EmploymentSq}. Record not saved with error - {exception.Message}"); return new()

                return new()
                {
                    IsSuccessful = false,
                    Message = $"An error occured while updating employemt for person with BPN {PersonBP}",
                };
            }
        }


        //-

    }
}
