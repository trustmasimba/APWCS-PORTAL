using System.Collections.Generic;

namespace Portal.Services.Citizenship.FindAllCitizenship
{
    public interface IFindAllCitizenshipService
    {
        List<SelectLists.Models.Citizenship> FindAllCitizenship();
    }
}