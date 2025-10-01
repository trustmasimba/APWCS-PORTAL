using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.Nationality.FindAllNationalities;

namespace Portal.Services.Nationality.GetNationalityDropDownElements
{
    public class GetNationalityDropDownElementsService : IGetNationalityDropDownElementsService
    {
        private readonly IFindAllNationalitiesService _findAllNationalitiesService;

        public GetNationalityDropDownElementsService(IFindAllNationalitiesService findAllNationalitiesService)
        {
            _findAllNationalitiesService = findAllNationalitiesService;
        }

        public List<SelectListItem> GetNationalityDropDownElements()
        {
            return _findAllNationalitiesService.FindAllNationalities().Select(nationality => new SelectListItem
            {
                Text = nationality.NationalityDescription,
                Value = nationality.NationalityDescription + " (" + nationality.NationalityCode + ")"
            }).ToList();
        }
    }
}
