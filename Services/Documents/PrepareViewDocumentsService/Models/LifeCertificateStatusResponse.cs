using System.Collections.Generic;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class LifeCertificateStatusResponse : ResponseDto
    {
        public IEnumerable<LifeCertificateStatus> lifeCertificateStatus { get; set; }
    }
}