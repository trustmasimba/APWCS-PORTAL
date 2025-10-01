using Portal.ComplianceCertificate.Models;
using Portal.ComplianceCertificates.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ComplianceCertificate.Services
{
    public interface IGenerateCertificateService
    {
        Task<ComplianceCertificateResponseDto> GetCertificateAsync(string ssrNumber, string userName, string currencyCode);
        string GenerateKey();

        Task<LastPaymentDetails> GetLastPaymentDetailsAsync(string ssrNumber);
    }
}
