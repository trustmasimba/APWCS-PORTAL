using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.MaritalStatus.FindAllMaritalStatuses;

namespace Portal.Services.MaritalStatus.GetMaritalStatusesDropDownElements
{
    public class GetMaritalStatusesDropDownElementsService : IGetMaritalStatusesDropDownElementsService
    {
        private readonly IFindAllMaritalStatusesService _findAllMaritalStatusesService;

        public GetMaritalStatusesDropDownElementsService(IFindAllMaritalStatusesService findAllMaritalStatusesService)
        {
            _findAllMaritalStatusesService = findAllMaritalStatusesService;
        }

        public List<SelectListItem> GetMaritalStatusesDropDownElements()
        {
            return _findAllMaritalStatusesService.FindAllMaritalStatuses()
                .Select(maritalStatus => new SelectListItem
            {
                Text = maritalStatus.CodeDescription,
                Value = maritalStatus.CodeDescription + " (" + maritalStatus.Code + ")"
            }).ToList();
        }
    }
}
