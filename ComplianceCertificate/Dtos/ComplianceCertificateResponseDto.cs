using Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.ComplianceCertificates.Dtos
{
    public class ComplianceCertificateResponseDto : StatusResponse
    {
      public List<string> ErrorList { get; set; }
    }
}
