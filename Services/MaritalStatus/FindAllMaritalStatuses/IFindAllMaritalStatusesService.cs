using System.Collections.Generic;

namespace Portal.Services.MaritalStatus.FindAllMaritalStatuses
{
    public interface IFindAllMaritalStatusesService
    {
        List<Documents.PrepareViewDocumentsService.Models.MaritalStatus> FindAllMaritalStatuses();
    }
}