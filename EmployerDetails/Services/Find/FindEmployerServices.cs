using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.EmployerDetails.Models;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.EmployerDetails.Services.Find
{
    public class FindEmployerServices : IFindEmployerServices
    {
        private readonly AppDbContext _context;

        public FindEmployerServices(AppDbContext context)
        {
            _context = context;
        }
        public async Task<CurrentEmployer> GetCurrentEmployerDetails(string ssrNumber)
        {
            try
            {
                List<CurrentEmployer> currentEmployer = await _context.CurrentEmployers.FromSqlRaw<CurrentEmployer>(
                                                          "EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}",
                                                    ssrNumber).ToListAsync();
                 return currentEmployer is not null && currentEmployer.Any()
                    ? currentEmployer.FirstOrDefault()
                    : null;
            }
            catch (Exception)
            {
                CurrentEmployer current = new();
                return current;
            }
        }

        public CurrentEmployer GetCurrentEmployerDetails2(string ssrNumber)
        {
            try
            {
                List<CurrentEmployer> currentEmployer = _context.CurrentEmployers.FromSqlRaw<CurrentEmployer>(
                                                          "EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}",
                                                    ssrNumber).ToList();
                return currentEmployer is not null && currentEmployer.Any()
                   ? currentEmployer.FirstOrDefault()
                   : null;
            }
            catch (Exception)
            {
                CurrentEmployer current = new();
                return current;
            }
        }
        public async Task<long> GetCurrentEmployerBusinessPartnerNumber(string ssrNumber)
        {
            try
            {
                List<CurrentEmployer> currentEmployer = await _context.CurrentEmployers.FromSqlRaw<CurrentEmployer>(
                                                          "EXEC P4Portal.uspGetEmployerDetailsBySSRNumber @SsrNumber = {0}",
                                                    ssrNumber).ToListAsync();
                return currentEmployer is not null && currentEmployer.Any()
                    ? currentEmployer.FirstOrDefault().BusinessPartnerNumber
                    : 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<UpdateEmployerViewModel> GetCurrentEmployerDetailsForUpdate(string ssrNumber)
        {
            try
            {
                List<UpdateEmployerViewModel> updateEmployerViewModel = await _context.UpdateEmployerViewModels
                                                                        .FromSqlRaw<UpdateEmployerViewModel>(
                                                                        "EXEC P4Portal.uspGetEmployerDetails @SsrNumber = {0}",
                                                                        ssrNumber)
                                                                        .ToListAsync();
                return updateEmployerViewModel is not null && updateEmployerViewModel.Any()
                   ? updateEmployerViewModel.FirstOrDefault()
                   : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<List<EmployerRegistrationDocument>> GetDocuments(long bpNumber)
        {
            try
            {
                //bpNumber = 501002445;
                List<EmployerRegistrationDocument> documents = await _context.EmployerRegistrationDocuments.FromSqlRaw<EmployerRegistrationDocument>("EXEC DocumentManagement.uspGetDocumentListByBPNUmber @BPNUmber = {0}", bpNumber).ToListAsync();
                return documents;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public async Task<bool> IsRegistrationDateAfterNLEDate(long BPNumber, DateTime ValueDate)
        {
            try
            {
                using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "[REG].[uspIsRegistrationDateAfterNLEDate]";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@BPNumber", SqlDbType.BigInt) { Value = BPNumber });
                cmd.Parameters.Add(new SqlParameter("@ValueDate", SqlDbType.DateTime) { Value = ValueDate });
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int) { Direction = ParameterDirection.Output });
                if (cmd.Connection.State != ConnectionState.Open)
                {
                    cmd.Connection.Open();
                }
                await cmd.ExecuteNonQueryAsync();
                int RowsAffected = Convert.ToInt32(cmd.Parameters["@RowsAffected"].Value);
                if(RowsAffected > 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }catch(Exception ex)
            {
                return false;
            }           
           

        }


    }
}
