using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.RegisterEmployer.Services.Find
{
    public class FindDuplicateLegalTradeNameService : IFindDuplicateLegalTradeNameService
    {
        private readonly AppDbContext _context;

        public FindDuplicateLegalTradeNameService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsExistant(string legalName, string tradeName)
        {
            try { 
            using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "[REG].[uspDuplicateLegalTradeName]";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@LegalName", SqlDbType.NVarChar, 100) { Value = legalName });
            cmd.Parameters.Add(new SqlParameter("@TradeName", SqlDbType.NVarChar, 100) { Value = tradeName });
            cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
            cmd.Parameters.Add(new SqlParameter("@DuplicateBP", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
            if (cmd.Connection.State != ConnectionState.Open)
            {
                cmd.Connection.Open();
            }
            await cmd.ExecuteNonQueryAsync();
            int RowsAffected = Convert.ToInt32(cmd.Parameters["@RowsAffected"].Value);
            Int64 DuplicateBP = Convert.ToInt64(cmd.Parameters["@DuplicateBP"].Value);
            //Serilog.Log.Error($"Check Duplicate Legal Name and Trade Name => Checked for existance of Legal Name - {legalName} and Trade Name - {tradeName}.");
            if (RowsAffected > 0) return true;
            else return false;
            }
            catch (Exception exception)
            {
                //Serilog.Log.Error($"Check Duplicate Legal Name and Trade Name => {exception.Message}");
                return false;
            }
        }
    }
}
