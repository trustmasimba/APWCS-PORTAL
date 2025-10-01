using Microsoft.EntityFrameworkCore;
using Portal.Contributions.Dtos;
using Portal.Contributions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Find
{
    public class FindContributionsReportService : IFindContributionsReportService
    {
        private readonly AppDbContext _context;
        public FindContributionsReportService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<ContributionReportResponseDto> GetContributionsAsync(string ssrNumber, string Criteria, string FilterPhrase, DateTime fromDate, DateTime ToDate)
        {
            if (Criteria.ToUpper() == "ALL") FilterPhrase = "";
            ContributionReportResponseDto response = new();
           // Serilog.Log.Information($"Contributions Report Service => Entered the contributions service.");
            try
            {
                string sql = "Select SsrNumber, SSNNumber, NationalID, Surname, Firstname, Period " +
                " ,StartDate, EndDate, NPSInsEarning, Currency, NPSContrib" +
                " , ActualInsEarning, InsEarningVariance, ActualContri , NPSContribVariance, BPNumber " +
                " ,BirthDate, CapturedBy, DateCaptured FROM NPD.REG.vwContributions where SsrNumber = '" + ssrNumber + "' ";
                if (Criteria.Equals("SSN"))
                    sql += " And SSNNumber = '" + FilterPhrase + "'  ";
                if (Criteria.Equals("BPN"))
                    sql += " And BPNumber = '" + FilterPhrase + "'  ";
                sql += " and Period between '" + fromDate.ToString("yyMM") + "' and '" + ToDate.ToString("yyMM") + "' ";
                sql += " order by period desc";


                List<Contribution> contributions = await _context.Contributions.FromSqlRaw<Contribution>(sql)
                      .ToListAsync();
                
                if (contributions is not null && contributions.Any())
                {
                    response.IsSuccessful = true;
                    response.Message = "";
                    response.Contributions = contributions;
                    //Serilog.Log.Information($"Contributions Report Service => Successfully retrieved contribution records.");
                    return response;
                }
                else
                {
                    response.IsSuccessful = true;
                    response.Message = "No contribution records found.";
                    response.Contributions = null;
                    //Serilog.Log.Information($"Contributions Report Service => {response.Message}");
                    return response;
                }
            }catch (Exception)
            {
                //Serilog.Log.Error($"Contributions Report Service => {exception.Message}");
                response.IsSuccessful = false;
                response.Message = "An erro occurred whle retrieving coumtributions reports.";
                response.Contributions = null;
                return response;
            }
        }
    }
}
