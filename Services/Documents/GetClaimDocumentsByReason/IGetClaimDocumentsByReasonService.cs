using System.Collections.Generic;

namespace Portal.Services.Documents.GetClaimDocumentsByReason
{
    public interface IGetClaimDocumentsByReasonService
    {
        List<string> GetClaimDocumentsByReason(string reasonForClaiming);
    }
}