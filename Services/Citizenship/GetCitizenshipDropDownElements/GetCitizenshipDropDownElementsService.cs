using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.Citizenship.FindAllCitizenship;

namespace Portal.Services.Citizenship.GetCitizenshipDropDownElements
{
    public class GetCitizenshipDropDownElementsService : IGetCitizenshipDropDownElementsService
    {
        private readonly IFindAllCitizenshipService _findAllCitizenshipService;

        public GetCitizenshipDropDownElementsService(IFindAllCitizenshipService findAllCitizenshipService)
        {
            _findAllCitizenshipService = findAllCitizenshipService;
        }

        public List<SelectListItem> GetCitizenshipDropDownElements()
        {
            return _findAllCitizenshipService.FindAllCitizenship()
                .Select(citizenship => new SelectListItem
            {
                Text = citizenship.CitizenshipDescription,
                Value = citizenship.CitizenshipDescription + " (" + citizenship.CitizenshipCode + ")"
            }).ToList();
        }
    }
}
