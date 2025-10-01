using Microsoft.Data.SqlClient;
using System.Data;
using System.Threading.Tasks;
using System;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Portal.Staff.FactoryInspection.Services
{
    public class FactoryCertificateDataService : IFactoryCertificateDataService
    {
        private readonly string _connectionString;

        public FactoryCertificateDataService(IConfiguration configuration)
        {
            _connectionString = configuration?.GetConnectionString("NPDbContextConnection")
                ?? throw new ArgumentNullException(nameof(configuration), "Connection string not found");
        }

        public async Task<dynamic> GetFactoryCertificateData(string businessPartnerNumber)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync(
                "[FAC].[UspGerateFactoryCerticate]",
                new { BusinessPartnerNumber = businessPartnerNumber },
                commandType: CommandType.StoredProcedure);
        }

        public async Task StoreFactoryVerificationCode(string verificationCode, string businessPartnerNumber)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await connection.ExecuteAsync(
                @"INSERT INTO CertificateVerifications 
                  (VerificationCode, BusinessPartnerNumber, CertificateNumber, IssueDate) 
                  VALUES (@VerificationCode, @BusinessPartnerNumber, @CertificateNumber, @IssueDate)",
                new
                {
                    VerificationCode = verificationCode,
                    BusinessPartnerNumber = businessPartnerNumber,
                    CertificateNumber = Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                    IssueDate = DateTime.Now
                });
        }

        public async Task<bool> VerifyFactoryCertificateCode(string verificationCode)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var result = await connection.QueryFirstOrDefaultAsync<int>(
                "SELECT COUNT(1) FROM CertificateVerifications WHERE VerificationCode = @VerificationCode",
                new { VerificationCode = verificationCode });

            return result > 0;
        }

        public async Task<dynamic> GetFactoryCertificateDetailsByVerificationCode(string verificationCode)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            return await connection.QueryFirstOrDefaultAsync(
                @"SELECT cv.*, i.* 
                  FROM CertificateVerifications cv
                  JOIN [NPD].[FAC].[tblInspectionsFromPortal] i ON cv.BusinessPartnerNumber = i.BusinessPartner
                  WHERE cv.VerificationCode = @VerificationCode",
                new { VerificationCode = verificationCode });
        }
    }
}