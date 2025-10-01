using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Services.PayeeRelationshipTypes.GetPayeeRelationshipTypeDropDownElements
{
    public interface IGetPayeeRelationshipTypeDropDownElementsService
    {
        List<SelectListItem> GetRelationshipTypeDropDownElements();
    }
}