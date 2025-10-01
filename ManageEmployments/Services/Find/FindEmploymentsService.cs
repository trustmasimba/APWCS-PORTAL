using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.ManageEmployments.Dto;
using Portal.ManageEmployments.Models;

namespace Portal.ManageEmployments.Services.Find
{
    public class FindEmploymentsService : IFindEmploymentsService
    {
        private readonly AppDbContext _appDbContext;

        public FindEmploymentsService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<EmploymentsDto> GetEmploymentsAsync(
            long personBusinessPartnerNumber,
            long employerBusinessPartnerNumber)
        {
            try
            {
                List<Employment> employments = await _appDbContext.Employments.FromSqlRaw(
                        "[P4Portal].[uspGetEmployment] @BusinessPartnerNumber = {0}, " +
                        " @EmployerBusinessPartnerNumber = {1}", personBusinessPartnerNumber,
                        employerBusinessPartnerNumber)
                    .ToListAsync();

                return employments.Count != 0
                    ? GetSuccessObject(employments)
                    : GetNotFoundObject(personBusinessPartnerNumber, employerBusinessPartnerNumber);
            }
            catch (Exception exception)
            {
                string message =
                    "Error occurred whilst trying to get employment for person with Business Partner Number:" +
                    $" {personBusinessPartnerNumber} under employer with Business Partner Number: {employerBusinessPartnerNumber}. {exception}";

                //Serilog.Log.Error($"Manage Employments => {message}. {exception.Message}");
                return new EmploymentsDto
                {
                    Employments = null,
                    Message = message,
                    IsSuccessful = true
                };
            }
        }

        public async Task<Employment> GetEmploymentByIdAsync(string employmentId)
        {
            List<Employment> employments = await _appDbContext.Employments
                .FromSqlRaw("EXEC [P4Portal].[uspGetEmploymentByID] @EmpID = '" + employmentId + "'")
                .ToListAsync();

            return employments.FirstOrDefault();
        }

        //long bpNumber, string employerBpNumber, Int32 employmentSeq, DateTime startDate, DateTime? endDate)
        public async Task<bool> HasOpenEmploymentAsync(HasOpenEmploymentRequestDto hasOpenEmploymentRequestDto) 
        {
            using (DbCommand dbCommand = _appDbContext.Database.GetDbConnection().CreateCommand())
            {
                dbCommand.CommandText = "[P4Portal].[uspConflictingEmploymentForEmployer]";

                dbCommand.CommandType = CommandType.StoredProcedure;
                dbCommand.Parameters.Add(new SqlParameter("@BusinessPartnerNumber", SqlDbType.BigInt)
                    { Value = hasOpenEmploymentRequestDto.EmployeeBusinessPartnerNumber });
                dbCommand.Parameters.Add(new SqlParameter("@EmployerBusinessPartnerNumber", SqlDbType.BigInt)
                    { Value = hasOpenEmploymentRequestDto.EmployerBusinessPartnerNumber });
                dbCommand.Parameters.Add(new SqlParameter("@EmploymentCount", SqlDbType.SmallInt)
                    { Value = hasOpenEmploymentRequestDto.EmploymentSequence });
                dbCommand.Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime)
                    { Value = hasOpenEmploymentRequestDto.StartDate });
                dbCommand.Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime)
                    { Value = hasOpenEmploymentRequestDto.EndDate });

                dbCommand.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int)
                    { Direction = ParameterDirection.Output });

                if (dbCommand.Connection is not null && dbCommand.Connection.State != ConnectionState.Open)
                    await dbCommand.Connection.OpenAsync();

                await dbCommand.ExecuteNonQueryAsync();

                return Convert.ToInt32(dbCommand.Parameters["@RowsAffected"].Value) > 0;
            }
        }

        public async Task<IsEmployedResponseDto> IsEmployedAsync(string ssnNumber, string ssrNumber)
        {
            using DbCommand cmd = _appDbContext.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "[REG].[uspFindEmploymentDatesBySSRAndSSN]";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@SSNNumber", SqlDbType.NVarChar, 9) { Value = ssnNumber });
            cmd.Parameters.Add(new SqlParameter("@SsrNumber", SqlDbType.NVarChar, 9) { Value = ssrNumber });
            cmd.Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime)
                { Direction = ParameterDirection.Output });
            cmd.Parameters.Add(
                new SqlParameter("@ToDate", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
            cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.Int)
                { Direction = ParameterDirection.Output });
            cmd.Parameters.Add(new SqlParameter("@ErrorNumber", SqlDbType.BigInt)
                { Direction = ParameterDirection.Output });
            cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 150)
                { Direction = ParameterDirection.Output });

            if (cmd.Connection.State != ConnectionState.Open) cmd.Connection.Open();
            await cmd.ExecuteNonQueryAsync();

            int rowsfound = Convert.ToInt32(cmd.Parameters["@RowsAffected"].Value);

            if (rowsfound <= 0)
                return new IsEmployedResponseDto
                {
                    IsEmployed = false,
                    EmploymentRange = null
                };

            EmploymentRangeDto employmentRangeDto = new()
            {
                FromDate = Convert.ToDateTime(cmd.Parameters["@FromDate"].Value),
                ToDate = Convert.ToDateTime(cmd.Parameters["@ToDate"].Value),
                SSNNumber = Convert.ToString(cmd.Parameters["@SSNNumber"].Value),
                SSRNumber = Convert.ToString(cmd.Parameters["@SsrNumber"].Value)
            };
            return new IsEmployedResponseDto
            {
                IsEmployed = true,
                EmploymentRange = employmentRangeDto
            };
        }

        private static EmploymentsDto GetNotFoundObject(
            long personBusinessPartnerNumber,
            long employerBusinessPartnerNumber)
        {
            return new EmploymentsDto
            {
                Employments = null,
                IsSuccessful = false,
                Message =
                    $"Could not find employments for person with BusinessPartnerNumber: {personBusinessPartnerNumber}" +
                    $" under employer with Business Partner Number: {employerBusinessPartnerNumber}."
            };
        }


        private EmploymentsDto GetSuccessObject(List<Employment> employments)
        {
            return new EmploymentsDto
            {
                Employments = employments,
                Message = "Success",
                IsSuccessful = true
            };
        }
    }
}