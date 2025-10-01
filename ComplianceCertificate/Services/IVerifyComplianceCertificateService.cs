using Portal.ComplianceCertificate.Dtos;
using Portal.ComplianceCertificate.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.ComplianceCertificate.Services
{
    public interface IVerifyComplianceCertificateService
    {
        Task<ComplianceCertificateValidationResponseDto> ValidateCertificateAsync(ComplianceCertificateValidationRequestDto complianceCertificateValidationRequestDto);
    }
}
