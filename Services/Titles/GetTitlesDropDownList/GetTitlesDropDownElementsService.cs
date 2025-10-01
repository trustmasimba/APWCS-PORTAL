using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.Titles.FindAllTitles;

namespace Portal.Services.Titles.GetTitlesDropDownList
{
    public class GetTitlesDropDownElementsService : IGetTitlesDropDownElementsService
    {
        private readonly IFindAllTitlesService _findAllTitlesService;

        public GetTitlesDropDownElementsService(IFindAllTitlesService findAllTitlesService)
        {
            _findAllTitlesService = findAllTitlesService;
        }

        public List<SelectListItem> GetTitlesDropDownElements()
        {
            return _findAllTitlesService.FindAllTitles().Select(title => new SelectListItem
            {
                Text = title.TitleDescription,
                Value = title.TitleCode
            }).ToList();
        }
    }
}