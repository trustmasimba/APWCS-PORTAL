using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Services.PayeeRelationshipTypes.FindAllPayeeRelationshipTypes;

namespace Portal.Services.PayeeRelationshipTypes.GetPayeeRelationshipTypeDropDownElements
{
    public class GetPayeeRelationshipTypeDropDownElementsService : IGetPayeeRelationshipTypeDropDownElementsService
    {
        private readonly IFindAllPayeeRelationshipTypesService _findAllPayeeRelationshipTypesService;

        public GetPayeeRelationshipTypeDropDownElementsService(
            IFindAllPayeeRelationshipTypesService findAllPayeeRelationshipTypesService)
        {
            _findAllPayeeRelationshipTypesService = findAllPayeeRelationshipTypesService;
        }

        public List<SelectListItem> GetRelationshipTypeDropDownElements()
        {
            return _findAllPayeeRelationshipTypesService.FindAllRelationshipTypes()
                .Select(relationshipTypeDto => new SelectListItem
                {
                    Text = relationshipTypeDto.CodeDescription,
                    Value = relationshipTypeDto.CodeDescription + " (" + relationshipTypeDto.Code + ")"
                })
                .ToList();
        }
    }
}
