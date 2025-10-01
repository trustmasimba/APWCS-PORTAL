using System.Collections.Generic;
using Portal.Services.Documents.Dtos;

namespace Portal.Services.Documents.FindClaimDocumentNamesService
{
    public interface IFindClaimDocumentNamesService
    {
        List<DocumentNameDto> FindClaimDocumentsNames(string accessToken, string preparedClaim);
    }
}