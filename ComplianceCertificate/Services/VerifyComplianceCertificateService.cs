using Microsoft.EntityFrameworkCore;
using Portal.ComplianceCertificate.Dtos;
using Portal.ComplianceCertificate.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ComplianceCertificate.Services
{
    public class VerifyComplianceCertificateService : IVerifyComplianceCertificateService
    {
        private readonly AppDbContext _context;
        public VerifyComplianceCertificateService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<ComplianceCertificateValidationResponseDto> ValidateCertificateAsync(ComplianceCertificateValidationRequestDto complianceCertificateValidationRequestDto)
        {
            try {
                string strsql = "EXEC [REG].[uspVerifyClearanceCertificateNumber] " +
                                                                       $" @SsrNumber = '{complianceCertificateValidationRequestDto.SSRnumber}', " +
                                                                       $" @SequenceNumber = '{complianceCertificateValidationRequestDto.CertificateNumber}', " +
                                                                       $" @VerificationCode = '{complianceCertificateValidationRequestDto.SecurityCode}'";

                List<CertificateResponse> certificateResponseList = await _context.certificateResponses.FromSqlRaw<CertificateResponse>(strsql)
                                      .ToListAsync();
                CertificateResponse certificateResponse = certificateResponseList.FirstOrDefault();
                if (certificateResponse != null)
                {
                    //Serilog.Log.Information($"Verify Clearance Certificate => Verified with details: SSR Number - {complianceCertificateValidationRequestDto.SSRnumber}, Certificate Number - {complianceCertificateValidationRequestDto.CertificateNumber} and Security code - {complianceCertificateValidationRequestDto.SecurityCode}.");
                    return new()
                    {
                        IsSuccessful = true,
                        CertificateResponse = certificateResponse,
                        Message = ""
                    };
                }
                else
                {
                    //Serilog.Log.Information($"Verify Clearance Certificate => Failed verify certificate with details: SSR Number - {complianceCertificateValidationRequestDto.SSRnumber}, Certificate Number - {complianceCertificateValidationRequestDto.CertificateNumber} and Security code - {complianceCertificateValidationRequestDto.SecurityCode}.");
                    return new()
                    {
                        IsSuccessful = false,
                        CertificateResponse = null,
                        Message = "Failed verify certificate."
                    };
                }
            }
            catch (Exception)
            {
                //Serilog.Log.Error($"Verify Clearance Certificate => Failed verify certificate with details: SSR Number - {complianceCertificateValidationRequestDto.SSRnumber}, Certificate Number - {complianceCertificateValidationRequestDto.CertificateNumber} and Security code - {complianceCertificateValidationRequestDto.SecurityCode} with error {exception.Message}.");
                return new()
                {
                    IsSuccessful = false,
                    CertificateResponse = null,
                    Message = "Failed verify certificate."
                };
            }
            
        }
    }
}
