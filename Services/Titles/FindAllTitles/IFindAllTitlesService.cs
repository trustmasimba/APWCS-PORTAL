using System.Collections.Generic;
using Portal.SelectLists.Models;

namespace Portal.Services.Titles.FindAllTitles
{
    public interface IFindAllTitlesService
    {
        List<Title> FindAllTitles();
    }
}