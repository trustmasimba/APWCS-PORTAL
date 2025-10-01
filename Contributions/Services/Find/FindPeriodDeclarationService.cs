using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.Contributions.Models;
using Portal.EmployerDetails.Models;
using Portal.EmployerDetails.Services.Find;
using System;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Portal.Contributions.Dtos;

namespace Portal.Contributions.Services.Find
{
    public class FindPeriodDeclarationService : IFindPeriodDeclarationService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IFindEmployerServices _findEmployerServices;
        
        public FindPeriodDeclarationService(
            AppDbContext appDbContext, 
            IFindEmployerServices findEmployerServices)
        {
            _appDbContext = appDbContext;
            _findEmployerServices = findEmployerServices;
        }

        public async Task<PeriodDeclarationResponseDto> GetPeriodDeclarationsAsync(
            string ssrNumber, 
            string currency, 
            DateTime period)
        {
            CurrentEmployer currentEmployer = await _findEmployerServices.GetCurrentEmployerDetails(ssrNumber);
            
            try {
                
                if (currentEmployer is null)
                    return GetNotFoundObject("Couldn't find employer, please contact support team.");
                
                int commencementPeriod = Convert.ToInt32(currentEmployer.CommencementDate.ToString("yyyyMM"));
                int periodFullYearFirst = Convert.ToInt32(period.ToString("yyyMM"));
                    
                if (periodFullYearFirst < commencementPeriod)
                {
                    return GetNotFoundObject("The period selected is prior the company's commencement date.");
                }
                
                List<ContributionsHeader> contributionsHeaders = await _appDbContext
                    .ContributionsHeaders
                    .FromSql<ContributionsHeader>($"EXEC P4Portal.uspGetContributionsHeaderWithMultiCurrency @period = {period.ToString("yyMM")}, @ssrNumber = {ssrNumber}, @currency = {currency}")
                    .ToListAsync();
                        
                return contributionsHeaders.Count != 0
                    ? GetSuccessObject(contributionsHeaders.FirstOrDefault())
                    : GetNotFoundObject("Could find declarations for the selected period.");

            } 
            catch (Exception exception)
            {
                string errorMessage = exception.Message;
                return GetNotFoundObject("Could not find declarations for the selected period.");
            }
        }
        
        public async Task<DeclarationValidationResponse> ValidatePeriodDeclarationAsync(
            string period,
            string ssrNumber, 
            int declaredNumberOfEmployees,
            decimal declaredInsurableEarnings)
        {
            await using DbCommand dbCommand = _appDbContext.Database.GetDbConnection().CreateCommand();
            
            dbCommand.CommandText = "[REG].[uspValidateContributionsDeclaration]";
            dbCommand.CommandType = CommandType.StoredProcedure;
            dbCommand.Parameters.Add(new SqlParameter("@Period", SqlDbType.VarChar, 4)
            { Value = period });
            dbCommand.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.VarChar, 9)
            { Value = ssrNumber });
            dbCommand.Parameters.Add(new SqlParameter("@HasErrors", SqlDbType.VarChar, 1)
            { Direction = ParameterDirection.Output });
            dbCommand.Parameters.Add(new SqlParameter("@ErrorList", SqlDbType.NVarChar, 400)
            { Direction = ParameterDirection.Output });
            dbCommand.Parameters.Add(new SqlParameter("@DeclaredNumberOfEmployees", SqlDbType.Int)
            { Value = declaredNumberOfEmployees });
            dbCommand.Parameters.Add(new SqlParameter("@DeclaredInsurableEarnings", SqlDbType.Decimal)
            { Value = declaredInsurableEarnings });
            
            if (dbCommand.Connection != null && dbCommand.Connection.State != ConnectionState.Open)
            {
                await dbCommand.Connection.OpenAsync();
            }
            
            await dbCommand.ExecuteNonQueryAsync();
            
            return new DeclarationValidationResponse
            {
                HasErrors = Convert.ToString(dbCommand.Parameters["@HasErrors"].Value),
                ErrorList = Convert.ToString(dbCommand.Parameters["@ErrorList"].Value)
            };
        }

        public async Task<DeclarationValidationResponse> ValidateContributionsMaximumInsurableEarningAsync(
            ValidateContributionsRequestDto validateContributionsRequestDt)
        {
            await using DbCommand dbCommand = _appDbContext.Database.GetDbConnection().CreateCommand();
            
            dbCommand.CommandText = "[REG].[uspValidateContributionsMaximumInsurableEarnings]";
            dbCommand.CommandType = CommandType.StoredProcedure;
            dbCommand.Parameters.Add(new SqlParameter("@Period", SqlDbType.VarChar, 4)
            { Value = validateContributionsRequestDt.Period });
            dbCommand.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.VarChar, 9)
            { Value = validateContributionsRequestDt.SsrNumber });
            dbCommand.Parameters.Add(new SqlParameter("@Currency", SqlDbType.VarChar, 10)
            { Value = validateContributionsRequestDt.Currency });
            dbCommand.Parameters.Add(new SqlParameter("@DeclaredNumberOfEmployees", SqlDbType.Int)
            { Value = validateContributionsRequestDt.DeclaredNumberOfEmployees });
            dbCommand.Parameters.Add(new SqlParameter("@MaximumInsurableEarnings", SqlDbType.Decimal)
            { Value = validateContributionsRequestDt.MaximumInsurableEarnings });
            dbCommand.Parameters.Add(new SqlParameter("@DeclaredInsurableEarnings", SqlDbType.Decimal)
            { Value = validateContributionsRequestDt.DeclaredInsurableEarnings });
            
            dbCommand.Parameters.Add(new SqlParameter("@HasErrors", SqlDbType.VarChar, 1)
            { Direction = ParameterDirection.Output });
            dbCommand.Parameters.Add(new SqlParameter("@ErrorList", SqlDbType.NVarChar, 400)
            { Direction = ParameterDirection.Output });
            
            if (dbCommand.Connection != null && dbCommand.Connection.State != ConnectionState.Open)
            {
                await dbCommand.Connection.OpenAsync();
            }
            
            await dbCommand.ExecuteNonQueryAsync();
            
            return new DeclarationValidationResponse
            {
                HasErrors = Convert.ToString(dbCommand.Parameters["@HasErrors"].Value),
                ErrorList = Convert.ToString(dbCommand.Parameters["@ErrorList"].Value)
            };
        }


        private static PeriodDeclarationResponseDto GetNotFoundObject(string message)
        {
            return new()
            {
                contributionsHeader = null,
                IsSuccessful = false,
                Message = message
            };
        }


        private PeriodDeclarationResponseDto GetSuccessObject(ContributionsHeader contributionsHeader)
        {
            return new()
            {
                contributionsHeader = contributionsHeader,
                IsSuccessful = true,
                Message = "",
            };
        }

    }
}


// using Microsoft.Data.SqlClient;
// using Microsoft.EntityFrameworkCore;
// using Portal.Contributions.Models;
// using Portal.EmployerDetails.Models;
// using Portal.EmployerDetails.Services.Find;
// using System;
// using System.Data;
// using System.Data.Common;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Portal.Contributions.Dtos;
//
// namespace Portal.Contributions.Services.Find
// {
//     public class FindPeriodDeclarationService : IFindPeriodDeclarationService
//     {
//         private readonly AppDbContext _context;
//         private readonly IFindEmployerServices _findEmployerServices;
//         public FindPeriodDeclarationService(AppDbContext context,
//             IFindEmployerServices findEmployerServices)
//         {
//             _context = context;
//             _findEmployerServices = findEmployerServices;
//         }
//
//         public async Task<PeriodDeclarationResponseDto> GetPeriodDeclarationsAsync(string SsrNumber, DateTime periodStartDate)
//         {
//             try {
//                 CurrentEmployer currentEmployer = await _findEmployerServices.GetCurrentEmployerDetails(SsrNumber);
//                 if (currentEmployer is not null)
//                 {
//                     int commencementPeriod = Convert.ToInt32(currentEmployer.CommencementDate.ToString("yyyyMM"));
//                     int periodFullYearFirst = Convert.ToInt32(periodStartDate.ToString("yyyMM"));
//                     if (periodFullYearFirst < commencementPeriod)
//                     {
//                         return GetNotFoundObject("The period selected is prior the company's commencement date.");
//                     }
//                     else
//                     {
//                         List<ContributionsHeader> contributionsHeaders = await _context.ContributionsHeaders.FromSqlRaw<ContributionsHeader>("EXEC P4Portal.uspGetContributionsHeaderWithMultiCurrency @Period = {0}, @SsrNumber = {1}", periodStartDate.ToString("yyMM"), SsrNumber)
//                          .ToListAsync();
//                         return contributionsHeaders is not null && contributionsHeaders.Any()
//                             ? GetSuccessObject(contributionsHeaders.FirstOrDefault())
//                             : GetNotFoundObject("Could find declarations for the selected period.");
//                     }
//                 }
//                 else return GetNotFoundObject("Could not find employer, please contact support team.");
//             }catch (Exception exception)
//             {
//                 //Serilog.Log.Error($"Upload Contribution - Check Declaration => {exception.Message}");
//                 return GetNotFoundObject("Could find declarations for the selected period.");
//                 
//             }
//         }
//         
//         public async Task<DeclarationValidationResponse> ValidatePeriodDeclarationAsync(string ssrNumber,
//                                                                   int declaredNumberOfEmployees,
//                                                                   decimal DeclaredInsurableEarnings,
//                                                                   string Period)
//         {
//             using DbCommand cmd = _context.Database.GetDbConnection().CreateCommand();
//             //[uspValidateContributionsMaximumInsurableEarnings]
//             cmd.CommandText = "[REG].[uspValidateContributionsDeclaration]";
//             cmd.CommandType = CommandType.StoredProcedure;
//             cmd.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.VarChar, 9) { Value = ssrNumber });
//             cmd.Parameters.Add(new SqlParameter("@DeclaredNumberOfEmployees", SqlDbType.Int) { Value = declaredNumberOfEmployees });
//             cmd.Parameters.Add(new SqlParameter("@DeclaredInsurableEarnings", SqlDbType.Decimal) { Value = DeclaredInsurableEarnings });
//             cmd.Parameters.Add(new SqlParameter("@Period", SqlDbType.VarChar, 4) { Value = Period });
//             cmd.Parameters.Add(new SqlParameter("@ErrorList", SqlDbType.NVarChar, 400) { Direction = ParameterDirection.Output });
//             cmd.Parameters.Add(new SqlParameter("@HasErrors", SqlDbType.VarChar, 1) { Direction = ParameterDirection.Output });
//             if (cmd.Connection.State != ConnectionState.Open)
//             {
//                 cmd.Connection.Open();
//             }
//             await cmd.ExecuteNonQueryAsync();
//             DeclarationValidationResponse response = new();
//             response.HasErrors = Convert.ToString(cmd.Parameters["@HasErrors"].Value);
//             response.ErrorList = Convert.ToString(cmd.Parameters["@ErrorList"].Value);
//             return response;
//         }
//
//         public async Task<DeclarationValidationResponse> ValidateContributionsMaximumInsurableEarningAsync(
//             ValidateContributionsRequestDto validateContributionsRequestDt)
//         {
//             using DbCommand dbCommand = _context.Database.GetDbConnection().CreateCommand();
//             
//             dbCommand.CommandText = "[REG].[uspValidateContributionsMaximumInsurableEarnings]";
//             dbCommand.CommandType = CommandType.StoredProcedure;
//             dbCommand.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.VarChar, 9)
//             {
//                 Value = validateContributionsRequestDt.SsrNumber
//             });
//             dbCommand.Parameters.Add(new SqlParameter("@Currency", SqlDbType.VarChar, 10)
//             {
//                 Value = validateContributionsRequestDt.Currency
//             });
//             dbCommand.Parameters.Add(new SqlParameter("@DeclaredNumberOfEmployees", SqlDbType.Int)
//             {
//                 Value = validateContributionsRequestDt.DeclaredNumberOfEmployees
//             });
//             dbCommand.Parameters.Add(new SqlParameter("@MaximumInsurableEarnings", SqlDbType.Decimal)
//             {
//                 Value = validateContributionsRequestDt.MaximumInsurableEarnings
//             });
//             dbCommand.Parameters.Add(new SqlParameter("@DeclaredInsurableEarnings", SqlDbType.Decimal)
//             {
//                 Value = validateContributionsRequestDt.DeclaredInsurableEarnings
//             });
//             dbCommand.Parameters.Add(new SqlParameter("@Period", SqlDbType.VarChar, 4)
//             {
//                 Value = validateContributionsRequestDt.Period
//             });
//             dbCommand.Parameters.Add(new SqlParameter("@ErrorList", SqlDbType.NVarChar, 400)
//             {
//                 Direction = ParameterDirection.Output
//             });
//             dbCommand.Parameters.Add(new SqlParameter("@HasErrors", SqlDbType.VarChar, 1)
//             {
//                 Direction = ParameterDirection.Output
//             });
//             
//             if (dbCommand.Connection?.State != ConnectionState.Open)
//             {
//                 await dbCommand.Connection?.OpenAsync();
//             }
//             
//             await dbCommand.ExecuteNonQueryAsync();
//             
//             return new()
//             {
//                 HasErrors = Convert.ToString(dbCommand.Parameters["@HasErrors"].Value),
//                 ErrorList = Convert.ToString(dbCommand.Parameters["@ErrorList"].Value)
//             };
//         }
//
//
//         private static PeriodDeclarationResponseDto GetNotFoundObject(string message)
//         {
//             return new()
//             {
//                 contributionsHeader = null,
//                 IsSuccessful = false,
//                 Message = message
//             };
//         }
//
//
//         private PeriodDeclarationResponseDto GetSuccessObject(ContributionsHeader contributionsHeader)
//         {
//             return new()
//             {
//                 contributionsHeader = contributionsHeader,
//                 IsSuccessful = true,
//                 Message = "",
//             };
//         }
//
//     }
// }
