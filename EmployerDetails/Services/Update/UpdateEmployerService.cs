using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.EmployerDetails.Models;
using Portal.Models;
//using Serilog.Context;
using System;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.EmployerDetails.Services.Update
{
    public class UpdateEmployerService : IUpdateEmployerService
    {
        private readonly AppDbContext _context;

        public UpdateEmployerService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<StatusResponse> UpdateEmployerDetails(UpdateEmployerViewModel updateEmployerViewModel, string userName)
        {
            StatusResponse statusResponse = new();
            try
            {
                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[P4Portal].[uspUpdateEmployerBasicDetails]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@BusinessPartnerNumber", SqlDbType.VarChar, 60)
                { Value = updateEmployerViewModel.BusinessPartnerNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.NVarChar, 9)
                { Value = updateEmployerViewModel.SSRNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@NPSInsurableEarnings", SqlDbType.Decimal)
                { Value = updateEmployerViewModel.NPSInsurableEarnings });
                cmd.Parameters.Add(new SqlParameter("@WCIFWageBill", SqlDbType.Decimal)
                { Value = updateEmployerViewModel.WCIFWageBill });
                cmd.Parameters.Add(new SqlParameter("@TotalNPSEmployees", SqlDbType.Int)
                { Value = updateEmployerViewModel.TotalNPSEmployees });
                cmd.Parameters.Add(new SqlParameter("@TotalWCIFEmployees", SqlDbType.Int)
                { Value = updateEmployerViewModel.TotalNPSEmployees });
                cmd.Parameters.Add(new SqlParameter("@Address1", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.Address1 + "" });
                cmd.Parameters.Add(new SqlParameter("@Address2", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.Address2 + "" });
                cmd.Parameters.Add(new SqlParameter("@Address3", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.Address3 + "" });
                cmd.Parameters.Add(new SqlParameter("@Address4", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.Address4 + "" });
                cmd.Parameters.Add(new SqlParameter("@TownCode", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.City + "" });
                cmd.Parameters.Add(new SqlParameter("@RegionCode", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.RegionName + "" });
                cmd.Parameters.Add(new SqlParameter("@CountryCode", SqlDbType.NVarChar, 3)
                { Value = updateEmployerViewModel.CountryName + "" });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress1", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.PostalAddress1 + "" });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress2", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.PostalAddress2 + "" });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress3", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.PostalAddress3 + "" });
                cmd.Parameters.Add(new SqlParameter("@PostalAddress4", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.PostalAddress4 + "" });
                cmd.Parameters.Add(new SqlParameter("@PostalTownCode", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.PostalTownCode + "" });
                cmd.Parameters.Add(new SqlParameter("@ZoneCode", SqlDbType.NVarChar, 10)
                { Value = updateEmployerViewModel.ZoneName + "" });
                cmd.Parameters.Add(new SqlParameter("@PostalRegionCode", SqlDbType.NVarChar, 10)
                { Value = updateEmployerViewModel.PostalRegion + "" });
                cmd.Parameters.Add(new SqlParameter("@PostalCountryCode", SqlDbType.NVarChar, 10)
                { Value = updateEmployerViewModel.PostalCountry + "" });
                cmd.Parameters.Add(new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 20)
                { Value = updateEmployerViewModel.MobilePhone + "" });
                cmd.Parameters.Add(new SqlParameter("@TelephoneNumber", SqlDbType.NVarChar, 20)
                { Value = updateEmployerViewModel.TelephoneNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@EmailAddress", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.EmailAddress + "" });
                cmd.Parameters.Add(new SqlParameter("@Website", SqlDbType.NVarChar, 100)
                { Value = updateEmployerViewModel.Website + "" });
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.BigInt)
                { Value = 0 });
                cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar, 100)
                { Value = userName + "" });
                cmd.Parameters.Add(new SqlParameter("@BankCode", SqlDbType.NVarChar, 5)
                { Value = updateEmployerViewModel.BankName + "" });
                cmd.Parameters.Add(new SqlParameter("@BranchCode", SqlDbType.NVarChar, 6)
                { Value = updateEmployerViewModel.BranchCode + "" });
                cmd.Parameters.Add(new SqlParameter("@AccountNumber", SqlDbType.NVarChar, 6)
                { Value = updateEmployerViewModel.AccountNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@SchemeType", SqlDbType.NVarChar, 6)
                { Value = updateEmployerViewModel.SchemeType + "" });
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 200) { Value = ParameterDirection.Output });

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
                }
                else
                {
                    statusResponse.IsSuccessful = false;
                    statusResponse.Message = "Record has been saved successfully.";
                }
                return statusResponse;
            }
            catch (Exception exception)
            {
                statusResponse.IsSuccessful = false;
                statusResponse.Message = exception.Message;
                return statusResponse;
            }
        }
    }
}
