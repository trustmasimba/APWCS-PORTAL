using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.Contributions.Services.Find;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Save
{
    public class SavePeriodDeclarationsService : ISavePeriodDeclarationsService
    {
        private readonly AppDbContext _context;
        private readonly IFindContributionRatesService _findContributionRatesService;
        public SavePeriodDeclarationsService(AppDbContext context,
            IFindContributionRatesService findContributionRatesService)
        {
            _context = context;
            _findContributionRatesService = findContributionRatesService;
        }

        public async Task<bool> SaveDeclarationAsync(DateTime period, string ssrNumber, int apwcsNumberofEmployees, int npsNumberofEmployees,
                                                               decimal npsAmount, decimal apwcsAmount, string Currny, decimal rate,
                                                               string userName)
        {
            try
            {
                if (rate <= 0 && Currny.Length > 0) rate = await _findContributionRatesService.GetRate(Currny, period);
                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[REG].[uspInsertContributionsHeaderWithMultiCurrency]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Period", SqlDbType.NVarChar, 4)
                { Value = period.ToString("yyMM") + "" });
                cmd.Parameters.Add(new SqlParameter("@InspectionYear", SqlDbType.Int)
                { Value = period.Year });
                cmd.Parameters.Add(new SqlParameter("@InspectionMonth", SqlDbType.Int)
                { Value = period.Month });
                cmd.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.NVarChar, 9)
                { Value = ssrNumber + "" });
                cmd.Parameters.Add(new SqlParameter("@NumberOfEmployeesApwcs", SqlDbType.Int)
                { Value = apwcsNumberofEmployees });
                cmd.Parameters.Add(new SqlParameter("@NumberOfEmployeesPobs", SqlDbType.Int)
                { Value = npsNumberofEmployees });
                cmd.Parameters.Add(new SqlParameter("@TotalInsurableEarningsPobs", SqlDbType.Decimal)
                { Value = npsAmount });
                cmd.Parameters.Add(new SqlParameter("@TotalInsurableEarningsAPWCS", SqlDbType.Decimal)
                { Value = apwcsAmount });
                cmd.Parameters.Add(new SqlParameter("@Comments", SqlDbType.NVarChar, 60)
                { Value = "" });
                cmd.Parameters.Add(new SqlParameter("@Currency", SqlDbType.NVarChar, 10)
                { Value = Currny + "" });
                cmd.Parameters.Add(new SqlParameter("@Rate", SqlDbType.Decimal)
                { Value = rate });
                cmd.Parameters.Add(new SqlParameter("@CreationSource", SqlDbType.NVarChar, 20)
                { Value = "PORTAL" });
                cmd.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar, 120)
                { Value = userName + "" });
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.BigInt)
                { Value = 0 });
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                await cmd.ExecuteNonQueryAsync();
                long RowsAffected = Convert.ToInt64(cmd.Parameters["@RowsAffected"].Value);
                if (RowsAffected <= 0)
                {
                    //Serilog.Log.Information($"Period Declaration => Failed to save contributions declaration for SSR : {ssrNumber} and period {period.ToString("yyMM")}. {Convert.ToString(cmd.Parameters["@ErrorMessage"].Value)}");
                    return false;
                }
                else
                {
                   // Serilog.Log.Information($"Period Declaration => Successfully saved  contributions declarations for SSR : {ssrNumber} and period {period.ToString("yyMM")}");
                    return true;
                }
            }
            catch (Exception exception)
            {
                //Serilog.Log.Error(exception.Message);
                return false;
            }
        }
    }
}
