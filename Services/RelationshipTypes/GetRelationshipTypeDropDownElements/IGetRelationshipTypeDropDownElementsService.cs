using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.Relationships.Dtos;

namespace Portal.Services.RelationshipTypes.GetRelationshipTypeDropDownElements
{
    public interface IGetRelationshipTypeDropDownElementsService
    {
        List<SelectListItem> GetRelationshipTypeDropDownElements();
    }
}