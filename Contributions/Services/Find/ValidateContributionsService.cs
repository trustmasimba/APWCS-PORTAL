using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.Contributions.Dtos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Portal.Contributions.Services.Find
{
    public class ValidateContributionsService : IValidateContributionsService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        
        public ValidateContributionsService(AppDbContext appDbContext, IHttpContextAccessor httpContextAccessor)
        {
            _appDbContext = appDbContext;
            _httpContextAccessor = httpContextAccessor;
        }
        
        public async Task<ContributionValidationResponseDto> ValidateContributionAsync(
            string ssnNumber, 
            string validationType, 
            string ssrNumber, 
            DateTime startDate,
            string idNumber, 
            string insurableEarnings, 
            string period)
        {
            string isOk;
            string errorMessage;
            string personBp = string.Empty;
            string systemSsn = string.Empty;
            string declarationCurrency = _httpContextAccessor.HttpContext?.Session.GetString("declarationCurrency");
            
            try
            {
                await using DbCommand dbCommand = _appDbContext.Database.GetDbConnection().CreateCommand();
                
                dbCommand.CommandText = "[REG].[uspValidateP4]";
                dbCommand.CommandType = CommandType.StoredProcedure;
                dbCommand.Parameters.Add(new SqlParameter("@ValidationType", SqlDbType.VarChar, 3)
                    { Value = validationType + "" });
                dbCommand.Parameters.Add(new SqlParameter("@SSN", SqlDbType.VarChar, 9)
                    { Value = ssnNumber + "" });
                dbCommand.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.VarChar, 9)
                    { Value = ssrNumber + "" });
                dbCommand.Parameters.Add(new SqlParameter("@currency", SqlDbType.VarChar, 6)
                    { Value = declarationCurrency });
                dbCommand.Parameters.Add(new SqlParameter("@StartDate", SqlDbType.DateTime)
                    { Value = Convert.ToDateTime(startDate) }); 
                dbCommand.Parameters.Add(new SqlParameter("@IDNumber", SqlDbType.VarChar, 20)
                    { Value = idNumber + "" }); 
                dbCommand.Parameters.Add(new SqlParameter("@InsurableEarnings", SqlDbType.Decimal)
                    { Value = insurableEarnings + "" });
                dbCommand.Parameters.Add(new SqlParameter("@Period", SqlDbType.VarChar, 4)
                    { Value = period + "" });
                dbCommand.Parameters.Add(new SqlParameter("@PersonBP", SqlDbType.BigInt) 
                    { Direction = ParameterDirection.Output });
                dbCommand.Parameters.Add(new SqlParameter("@SystemSSN", SqlDbType.VarChar, 9) 
                    { Direction = ParameterDirection.Output });
                dbCommand.Parameters.Add(new SqlParameter("@HasErrors", SqlDbType.VarChar, 1) 
                    { Direction = ParameterDirection.Output });
                dbCommand.Parameters.Add(new SqlParameter("@ErrorList", SqlDbType.VarChar, 400) 
                    { Direction = ParameterDirection.Output });
                
                if (dbCommand.Connection != null && dbCommand.Connection.State != ConnectionState.Open)
                {
                    await dbCommand.Connection.OpenAsync();
                }
                
                await dbCommand.ExecuteNonQueryAsync();

                personBp = Convert.ToString(dbCommand.Parameters["@PersonBP"].Value);
                systemSsn = Convert.ToString(dbCommand.Parameters["@SystemSSN"].Value);
                errorMessage = Convert.ToString(dbCommand.Parameters["@ErrorList"].Value);
                string hasErrors = Convert.ToString(dbCommand.Parameters["@HasErrors"].Value);
                
                if (hasErrors is "Y")
                {
                    isOk = "False";
                }
                else
                {
                    isOk = "True";
                    errorMessage = "";
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                isOk = "False";
            }
            
            return new ContributionValidationResponseDto
            {
                IsOk = isOk,
                PersonBp = personBp,
                Errors = errorMessage,
                SystemSsn = systemSsn,
            };
        }
    }
}
