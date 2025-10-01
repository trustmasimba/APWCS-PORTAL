using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Portal.Services.Documents.Dtos;

namespace Portal.Services.Documents.PrepareMemberClaimDocuments
{
    public interface IPrepareMemberClaimDocumentsService
    {
        List<DependantDocumentDto> PrepareMemberClaimDocuments(HttpContext httpContext, IFormFileCollection formFileCollection);
    }
}