using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Portal.Models;

namespace Portal.Services.Documents.PrepareClaimSupportingDocuments
{
    public interface IPrepareClaimSupportingDocumentsService
    {
        void PrepareClaimSupportingDocuments(string documentTitleTypes, IFormFileCollection formFileCollection);
    }
}