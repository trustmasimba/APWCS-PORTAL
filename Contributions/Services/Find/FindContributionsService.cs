using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.Contributions.Models;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Portal.Contributions.Dtos;
using Portal.Staff.EmployerContributions.Dtos;
using Portal.SelectLists.Models;

namespace Portal.Contributions.Services.Find
{
    public class FindContributionsService : IFindContributionsService
    {
        private readonly AppDbContext _context;
        public FindContributionsService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<ContributionsUploadTotalsResponseDto> GetContributionsUploadTotalsAsync(DateTime period, string ssrNumber, string currency, decimal rate)
        {
            try {

                string sqlStatement = "Set dateformat dmy; ";
                if (currency.ToUpper().Equals("ZWL")) sqlStatement += "EXEC [SelfServicePortal].[uspGetContributionsUploadTotal] ";
                else sqlStatement += "EXEC [SelfServicePortal].[uspGetContributionsUploadTotalNonZWL] ";

                // sqlStatement += $" @Period = '{period.ToString("yyMM")}', @SsrNumber = '{ssrNumber}' , @Rate={rate}";
                sqlStatement += $" @Period = '{period.ToString("yyMM")}', @SsrNumber = '{ssrNumber}' , @Rate={rate}, @currency = '{currency}'";
                
                List<ContributionsUploadTotal> contributionsUploadTotals =
                    await _context.ContributionsUploadTotals.FromSqlRaw<ContributionsUploadTotal>(sqlStatement)
                             .ToListAsync();
                ContributionsUploadTotal contributionsUploadTotal = new()
                {
                    SSRNumber = ssrNumber,
                    ActualInsurableEarningsTotal = 0,
                    BasicWCIFTotal = 0,
                    EmployeeCount = 0,
                    ContributionsTotalPOBS = 0,
                    InsurableEarningsTotalPOBS = 0,
                    Period = period.ToString("yyMM")
                };
                //Serilog.Log.Information($"Upload Contributions => Successfully retrieved contribution totals.");
                return contributionsUploadTotals is not null && contributionsUploadTotals.Any()
                                ? GetSuccessObject(contributionsUploadTotals.FirstOrDefault())
                                : GetSuccessObject(contributionsUploadTotal);
            }
            catch(Exception exception)
            {
                Serilog.Log.Error($"Upload Contributions => {exception.Message}");
                return GetErrorObject("Error in retreiving contribution uploads found.");
            }
        }

        public async Task<List<ContibutionUploadHistory>> GetContributionsHistoryAsync(string ssrNumber)
        {
            List<ContibutionUploadHistory> contibutionUploadHistories = await _context.ContibutionUploadHistories.FromSqlRaw<ContibutionUploadHistory>($"[SelfServicePortal].[uspGetPortalP4Uploadhistory]@SsrNumber = N'{ssrNumber}'")
                            .ToListAsync();
            return contibutionUploadHistories;
        }

        public async Task<SubmittedPreviousContributionDto> HasSubmittedPreviousContributionsAsync(string Period, string SSRNumber, DateTime CommencementDate)
        {
            using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "[REG].[uspValidatePreviousPeriodP4Contributions]";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Period", SqlDbType.NVarChar, 4) { Value = Period });
            cmd.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.NVarChar, 9) { Value = SSRNumber });
            cmd.Parameters.Add(new SqlParameter("@CommencementDate", SqlDbType.DateTime) { Value = CommencementDate });
            cmd.Parameters.Add(new SqlParameter("@IsValidated", SqlDbType.NVarChar, 8) { Direction = ParameterDirection.Output });
            cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar,  200) { Direction = ParameterDirection.Output });
            if (cmd.Connection.State != ConnectionState.Open)
            {
                cmd.Connection.Open();
            }
            await cmd.ExecuteNonQueryAsync();
            return new()
            {
                IsValidated = Convert.ToString(cmd.Parameters["@IsValidated"].Value),
                ErrorMessage = Convert.ToString(cmd.Parameters["@ErrorMessage"].Value)
            };
        }
        private static ContributionsUploadTotalsResponseDto GetErrorObject(string Message)
        {
            return new()
            {
                IsSuccess = false,
                Message = Message,
                contributionsUploadTotal = null
            };
        }
        private static ContributionsUploadTotalsResponseDto GetSuccessObject(ContributionsUploadTotal contributionsUploadTotals)
        {
            return new()
            {
                IsSuccess = true,
                Message = "Success",
                contributionsUploadTotal = contributionsUploadTotals
            };
        }

    }
}
