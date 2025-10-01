using System.Collections.Generic;

namespace Portal.Services.Nationality.FindAllNationalities
{
    public interface IFindAllNationalitiesService
    {
        List<Documents.PrepareViewDocumentsService.Models.Nationality> FindAllNationalities();
    }
}