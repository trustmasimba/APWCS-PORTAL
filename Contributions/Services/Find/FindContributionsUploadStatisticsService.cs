using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.Contributions.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Services.Find
{
    public class FindContributionsUploadStatisticsService : IFindContributionsUploadStatisticsService
    {
        public readonly AppDbContext _context;

        public FindContributionsUploadStatisticsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AnnualContributionStatistic>> GetAnnualContributionStatistic(string ssrNumber, string Year)
        {
            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@SsrNumber", ssrNumber),
                    new SqlParameter("@FinancialYear", Year)
                };

                // Alternative approach: Use FromSqlRaw with a table-valued approach
                // or direct SqlConnection to avoid EF mapping issues
                var rawData = new List<RawContributionResult>();

                using var connection = new SqlConnection(_context.Database.GetConnectionString());
                using var command = new SqlCommand("SelfServicePortal.uspGetContributionsUploadStatistics", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new SqlParameter("@SsrNumber", ssrNumber));
                command.Parameters.Add(new SqlParameter("@FinancialYear", Year));

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    rawData.Add(new RawContributionResult
                    {
                        MonthName = reader["MonthName"]?.ToString() ?? "",
                        DeclaredContributions = reader["DeclaredContributions"] as int? ?? 0,
                        UploadedContributions = reader["UploadedContributions"] as int? ?? 0,
                        Currency = reader["Currency"]?.ToString() ?? "",
                        Variance = reader["Variance"] as int? ?? 0
                    });
                }

                // DEBUG: Log what currencies are actually returned
                var currencies = rawData.Select(x => x.Currency).Distinct().ToList();
                // Console.WriteLine($"Currencies found: {string.Join(", ", currencies)}");

                // DEBUG: Check specific data for debugging
                var zigData = rawData.Where(x => x.Currency == "ZiG").ToList();
                var usdData = rawData.Where(x => x.Currency == "USD").ToList();
                // Console.WriteLine($"ZG records: {zigData.Count}, USD records: {usdData.Count}");

                // Filter out NULL currencies before processing to avoid issues
                var validData = rawData.Where(x => !string.IsNullOrEmpty(x.Currency) && x.Currency != "NULL").ToList();

                // Process and group by month using only valid currency data
                var monthlyStats = validData
                    .GroupBy(r => r.MonthName)
                    .Select(g => {
                        var usdRecord = g.FirstOrDefault(x => x.Currency == "USD");
                        var zigRecord = g.FirstOrDefault(x => x.Currency == "ZiG");

                        return new AnnualContributionStatistic
                        {
                            MonthName = g.Key,
                            DeclaredContributionsUSD = usdRecord?.DeclaredContributions ?? 0,
                            UploadedContributionsUSD = usdRecord?.UploadedContributions ?? 0,
                            DeclaredContributionsZIG = zigRecord?.DeclaredContributions ?? 0,
                            UploadedContributionsZIG = zigRecord?.UploadedContributions ?? 0,
                            VarianceUSD = usdRecord?.Variance ?? 0,
                            VarianceZIG = zigRecord?.Variance ?? 0
                        };
                    })
                    .OrderBy(x => DateTime.ParseExact(x.MonthName, "MMMM", CultureInfo.InvariantCulture).Month)
                    .ToList();

                // Ensure all months are present
                return FillMissingMonths(monthlyStats);
            }
            catch (Exception ex)
            {
                // Log error with more details
                // Console.WriteLine($"Error in GetAnnualContributionStatistic: {ex.Message}");
                return GenerateEmptyDataset();
            }
        }

        private List<AnnualContributionStatistic> FillMissingMonths(List<AnnualContributionStatistic> data)
        {
            var allMonths = Enumerable.Range(1, 12)
                .Select(m => new
                {
                    MonthNumber = m,
                    MonthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m)
                });

            var result = allMonths.GroupJoin(data,
                month => month.MonthName,
                stat => stat.MonthName,
                (month, stats) => stats.FirstOrDefault() ?? new AnnualContributionStatistic
                {
                    MonthName = month.MonthName,
                    DeclaredContributionsUSD = 0,
                    UploadedContributionsUSD = 0,
                    DeclaredContributionsZIG = 0,
                    UploadedContributionsZIG = 0,
                    VarianceUSD = 0,
                    VarianceZIG = 0
                })
                .OrderBy(x => DateTime.ParseExact(x.MonthName, "MMMM", CultureInfo.InvariantCulture).Month)
                .ToList();

            return result;
        }

        private List<AnnualContributionStatistic> GenerateEmptyDataset()
        {
            return Enumerable.Range(1, 12)
                .Select(m => new AnnualContributionStatistic
                {
                    MonthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m),
                    DeclaredContributionsUSD = 0,
                    UploadedContributionsUSD = 0,
                    DeclaredContributionsZIG = 0,
                    UploadedContributionsZIG = 0,
                    VarianceUSD = 0,
                    VarianceZIG = 0
                })
                .ToList();
        }

        // Temporary class to match the stored procedure results
        private class RawContributionResult
        {
            public string MonthName { get; set; }
            public int DeclaredContributions { get; set; }
            public int UploadedContributions { get; set; }
            public string Currency { get; set; }
            public int Variance { get; set; }
        }
    }
}