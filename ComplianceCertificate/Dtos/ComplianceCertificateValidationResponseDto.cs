using Portal.ComplianceCertificate.Models;
using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.ComplianceCertificate.Dtos
{
    public class ComplianceCertificateValidationResponseDto : StatusResponse
    {
        public CertificateResponse CertificateResponse { get; set; }
    }
}
