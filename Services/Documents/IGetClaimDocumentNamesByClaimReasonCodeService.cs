using System.Collections.Generic;
using Portal.Services.Documents.Dtos;

namespace Portal.Services.Documents
{
    public interface IGetClaimDocumentNamesByClaimReasonCodeService
    {
        DocumentNameResponseDto GetClaimDocumentNamesByClaimReasonCode();
    }
}