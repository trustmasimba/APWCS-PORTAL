using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Portal.ComplianceCertificate.Models;
using Portal.ComplianceCertificates.Dtos;
using Portal.EmployerDetails.Models;
using Portal.EmployerDetails.Services.Find;
using Portal.QRCodes.Services.Find;
using Portal.Services.GetBaseCurrency;
using Portal.Services.GetEmployerClosingBalance;
using Portal.Services.GetEmployerClosingBalance.Dtos;

namespace Portal.ComplianceCertificate.Services
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class GenerateCertificateService : IGenerateCertificateService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IGetQRCodeService _getQrCodeService;
        private readonly IFindEmployerServices _findEmployerServices;
        private readonly IGetBaseCurrencyService _getBaseCurrencyService;
        private readonly IGetEmployerClosingBalanceService _getEmployerClosingBalanceService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GenerateCertificateService(
            AppDbContext appDbContext,
            IGetQRCodeService getQrCodeService,
            IFindEmployerServices findEmployerServices,
            IGetBaseCurrencyService getBaseCurrencyService,
            IGetEmployerClosingBalanceService getEmployerClosingBalanceService,
            IHttpContextAccessor httpContextAccessor)
        {
            _appDbContext = appDbContext;
            _getQrCodeService = getQrCodeService;
            _findEmployerServices = findEmployerServices;
            _getBaseCurrencyService = getBaseCurrencyService;
            _getEmployerClosingBalanceService = getEmployerClosingBalanceService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ComplianceCertificateResponseDto> GetCertificateAsync(string ssrNumber, string userName,string currencyCode)
        {
            var errors = new List<string>();
            string verificationCode = GenerateKey();
            const string schemeType = "POBS";
            long numberOfEmployees = 0;
            bool isValid = true;

            // Calculate quarter window
            DateTime targetDate = DateTime.Now.AddDays(15);
            int quarter = (targetDate.Month - 1) / 3 + 1;
            DateTime firstDayOfQuarter = new DateTime(targetDate.Year, (quarter * 3) - 2, 1);
            DateTime lastDayOfQuarter = new DateTime(targetDate.Year, quarter * 3, 1)
                                               .AddMonths(1)
                                               .AddDays(-1);

            // Fetch employer
            var currentEmployer = await _findEmployerServices.GetCurrentEmployerDetails(ssrNumber);
            if (currentEmployer == null)
            {
                errors.Add("Unable to find employer details. Please ensure you have an active employer session.");
                isValid = false;
            }
            else
            {
                if (!await IsEmployerActiveAsync(currentEmployer.BusinessPartnerNumber))
                {
                    errors.Add("Employer is not active. Certificates are issued to active employers only.");
                    isValid = false;
                }

                var lastPayment = await GetLastPaymentDetailsAsync(ssrNumber);
                if (lastPayment == null)
                {
                    errors.Add("Unable to retrieve contribution details.");
                    isValid = false;
                }
                else
                {
                    if (firstDayOfQuarter < currentEmployer.RegistrationDate)
                        firstDayOfQuarter = currentEmployer.RegistrationDate;

                    numberOfEmployees = lastPayment.NumberOfUploadedP4Employees;
                    double daysSinceLastUpload = (DateTime.Now - lastPayment.LastDateOfP4Uploads).TotalDays;
                    if (daysSinceLastUpload > 90)
                    {
                        errors.Add("No contributions have been uploaded in the past three months.");
                        isValid = false;
                    }
                }
            }
            

            // Direct SP call for closing balance, now with output handling
            string dtStart01 = firstDayOfQuarter.ToString("yyyyMMdd");
            int dtStart =int.Parse( DateTime.Now.ToString("yyyyMMdd"));
            string dtEnd02 = lastDayOfQuarter.ToString("yyyyMMdd");
            int dtEnd = int.Parse(DateTime.Now.ToString("yyyyMMdd"));
            decimal closingBalance = await GetClosingBalanceAsync(dtStart, dtEnd,
                currentEmployer?.BusinessPartnerNumber ?? 0,
                schemeType,
                  currencyCode);
            //string curency = await GetBaseCurrencyService("ZIG");
            var context = _httpContextAccessor.HttpContext;
            bool balanceWarningShown = context.Session.GetString("BalanceWarningShown") == "1";

            if (closingBalance > 0 || numberOfEmployees < 1)
            {
                isValid = false;

                if (!balanceWarningShown && closingBalance > 0 && (string.IsNullOrEmpty(currencyCode) || currencyCode == "ZIG"))
                {
                    errors.Add($"Your account has an outstanding balance of ZIG {closingBalance}");
                    context.Session.SetString("BalanceWarningShown", "1");
                }

                // Currency-specific error
                if (closingBalance > 0 && !string.IsNullOrEmpty(currencyCode) && currencyCode != "ZIG")
                {
                    errors.Add($"Your account has an outstanding balance of {currencyCode} {closingBalance}");
                }


                if (numberOfEmployees < 1)
                    errors.Add("No contributions have been uploaded under this employer.");
            }

            if (!isValid)
                return new ComplianceCertificateResponseDto
                {
                    IsSuccessful = false,
                    Message = "Failed to generate Compliance Certificate",
                    ErrorList = errors
                };

            // Generate certificate number via SP...
            var certList = await _appDbContext.ComplianceCertificateDetails
                .FromSqlRaw(
                    "SET DATEFORMAT dmy; EXEC [REG].[uspNextClearanceCertificateNumber] " +
                    "@BPNumber={0},@NumberOfEmployees={1},@Username={2},@UserId={3},@ValidFrom={4},@ValidTo={5},@VerificationCode={6}",
                    currentEmployer.BusinessPartnerNumber,
                    numberOfEmployees,
                    userName,
                    0,
                    firstDayOfQuarter,
                    lastDayOfQuarter,
                    verificationCode)
                .ToListAsync();

            var certificate = certList.FirstOrDefault()
                              ?? throw new Exception("Failed to generate Compliance Certificate");

            string callbackUrl = $"https://selfservice.nssa.org.zw/ComplianceCertificate/Verifications?" +
                                 $"ssrNumber={ssrNumber}&certificateNumber={certificate.CertificateNumber}" +
                                 $"&securityCode={certificate.VerificationCode}";
            string qrImageUrl = _getQrCodeService.ImageUrl(callbackUrl);

            string html = BuildCertificateHtml(
                certificate.CertificateNumber,
                firstDayOfQuarter.ToString("dd MMMM yyyy"),
                lastDayOfQuarter.ToString("dd MMMM yyyy"),
                currentEmployer.TradeName,
                currentEmployer.LegalName,
                ssrNumber,
                firstDayOfQuarter.ToString("MMMM yyyy"),
                lastDayOfQuarter.ToString("MMMM yyyy"),
                qrImageUrl,
                DateTime.Now.ToString("dddd, dd MMMM yyyy"),
                numberOfEmployees,
                certificate.VerificationCode);

            return new ComplianceCertificateResponseDto
            {
                IsSuccessful = true,
                Message = html,
                ErrorList = null
            };
        }

        public string GenerateKey() =>
            new string(
                Enumerable.Range(0, 8)
                    .Select(_ => "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789"[new Random().Next(62)])
                    .ToArray());

        public async Task<LastPaymentDetails> GetLastPaymentDetailsAsync(string ssrNumber)
        {
            try
            {
                var sql = @"
DECLARE @ValidMonths INT,@DateLastPaid DATE,@TotalPaid MONEY,
        @NumberOfActiveEmployees INT,@NumberOfUploadedP4Employees INT,
        @LastDateOfP4Uploads DATETIME,@NumberOfMonthsAfterLastUpload INT,
        @EmployerClass NVARCHAR(3);
EXEC [P4Portal].[uspGetCertificateValidityDetailsWithP4Details]
     @SsrNumber={0},@ValidMonths=@ValidMonths OUTPUT,@DateLastPaid=@DateLastPaid OUTPUT,
     @TotalPaid=@TotalPaid OUTPUT,@NumberOfActiveEmployees=@NumberOfActiveEmployees OUTPUT,
     @NumberOfUploadedP4Employees=@NumberOfUploadedP4Employees OUTPUT,
     @LastDateOfP4Uploads=@LastDateOfP4Uploads OUTPUT,
     @NumberOfMonthsAfterLastUpload=@NumberOfMonthsAfterLastUpload OUTPUT,
     @EmployerClass=@EmployerClass OUTPUT;
SELECT @ValidMonths ValidMonths,@DateLastPaid DateLastPaid,@TotalPaid TotalPaid,
       @NumberOfActiveEmployees NumberOfActiveEmployees,
       @NumberOfUploadedP4Employees NumberOfUploadedP4Employees,
       @LastDateOfP4Uploads LastDateOfP4Uploads,
       @NumberOfMonthsAfterLastUpload NumberOfMonthsAfterLastUpload,
       @EmployerClass EmployerClass;";
                var list = await _appDbContext.LastPaymentDetails
                    .FromSqlRaw(sql, ssrNumber)
                    .ToListAsync();
                return list.FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

      private async Task<decimal> GetClosingBalanceAsync(
     int dtStart,
     int dtEnd,
     long bpNumber,
     string schemeType,
     string currency)
        {
            try
            {
                var sql = @"
DECLARE 
    @CurrentMonthBalance DECIMAL(18,2),
    @LastMonthBalance    DECIMAL(18,2),
    @OverallBalance      DECIMAL(18,2);

EXEC [P4Portal].[uspSelectEmployerBalancesForClearanceCertificate]
     @startdate            = {0},
     @enddate              = {1},
     @BPNumber             = {2},
     @SchemeType           = {3},
     @Currency             = {4},
     @CurrentMonthBalance  = @CurrentMonthBalance OUTPUT,
     @LastMonthBalance     = @LastMonthBalance OUTPUT,
     @OverallBalance       = @OverallBalance OUTPUT;

SELECT
    @CurrentMonthBalance AS CurrentMonthBalance,
    @LastMonthBalance    AS LastMonthBalance,
    @OverallBalance      AS OverallBalance;";

                var result = await _appDbContext.closingBalanceForEmployerClearanceCertificate
                    .FromSqlRaw(sql, dtStart, dtEnd, bpNumber, schemeType, currency)
                    .ToListAsync();

                return result.FirstOrDefault()?.OverallBalance ?? 0m;
            }
            catch
            {
                // you might want to log the exception here
                return 0m;
            }
        }

        private async Task<bool> IsEmployerActiveAsync(long bpNumber)
        {
            try
            {
                await using var cmd = _appDbContext.Database.GetDbConnection().CreateCommand();
                cmd.CommandText = "Bill.uspIsEmployerActive";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@BPNumber", bpNumber));
                cmd.Parameters.Add(new SqlParameter("@RowsAffected", SqlDbType.BigInt) { Direction = ParameterDirection.Output });
                if (cmd.Connection.State != ConnectionState.Open)
                    await cmd.Connection.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                return (long)cmd.Parameters["@RowsAffected"].Value > 0;
            }
            catch
            {
                return false;
            }
        }

        private static string BuildCertificateHtml(
            string certNumber,
            string validFrom,
            string validTo,
            string tradeName,
            string legalName,
            string ssr,
            string commence,
            string closing,
            string qrImageUrl,
            string generationDate,
            long numEmployees,
            string verificationCode)
        {
            var sb = new StringBuilder();
            sb.AppendFormat(@"<!DOCTYPE html>
<html>
<head><meta charset='utf-8'/><title>Compliance Certificate</title></head>
<body style='margin:0;padding:0;'>
<div style='border:1px solid #808; width:900px; height:1200px;'>
  <table width='100%'><tr><td width='30%'></td><td align='center' width='40%'></td>
    <td align='center' width='30%'><small><i>Certificate No: {0}</i></small></td></tr></table>
  <table width='100%'><tr><td width='30%'></td>
    <td align='center' width='40%'><img src='https://selfservice.nssa.org.zw/img/newlogo.PNG'/></td>
    <td width='30%'></td></tr></table>
  <div align='center' style='font-size:27px;'>National Social Security Authority</div>
  <br/><div align='center' style='font-size:29px;'><strong>Compliance Certificate</strong></div>
  <div align='center'>
    <p><i>This is to certify that</i></p>
    <p style='font-size:29px;'><strong>{4}</strong></p>
    <p>Trading as: <strong>{3}</strong></p>
    <p>SSRN: <strong>{5}</strong></p>
    <p><strong>Number of Insured Employees: {10}</strong></p>
    <p>Validity: <strong>{1} to {2}</strong></p>
    <p>Verification code: <strong>{11}</strong></p>
    <img src='{8}' height='250' width='250'/>
  </div>
</div>
</body>
</html>",
                certNumber, validFrom, validTo, tradeName, legalName, ssr, commence,
                closing, qrImageUrl, generationDate, numEmployees, verificationCode.ToUpper());
            return sb.ToString();
        }
    }
}