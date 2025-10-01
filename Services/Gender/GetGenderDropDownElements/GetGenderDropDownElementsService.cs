using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.Gender.FindAllGenders;

namespace Portal.Services.Gender.GetGenderDropDownElements
{
    public class GetGenderDropDownElementsService : IGetGenderDropDownElementsService
    {
        private readonly IFindAllGendersService _findAllGendersService;

        public GetGenderDropDownElementsService(IFindAllGendersService findAllGendersService)
        {
            _findAllGendersService = findAllGendersService;
        }

        public List<SelectListItem> GetGenderDropDownElements()
        {
            return _findAllGendersService.FindAllGenders().Select(gender => new SelectListItem
            {
                Text = gender.CodeDescription,
                Value = gender.CodeDescription + " (" + gender.Code + ")"
            }).ToList();
        }
    }
}
