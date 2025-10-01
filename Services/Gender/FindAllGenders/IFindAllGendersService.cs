using System.Collections.Generic;

namespace Portal.Services.Gender.FindAllGenders
{
    public interface IFindAllGendersService
    {
        List<SelectLists.Models.Gender> FindAllGenders();
    }
}