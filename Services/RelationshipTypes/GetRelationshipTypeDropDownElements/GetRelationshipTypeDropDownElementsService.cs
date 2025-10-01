using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Portal.Services.RelationshipTypes.FindAllRelationshipTypes;

namespace Portal.Services.RelationshipTypes.GetRelationshipTypeDropDownElements
{
    public class GetRelationshipTypeDropDownElementsService(
        ILogger<GetRelationshipTypeDropDownElementsService> logger,
        IFindAllRelationshipTypesService findAllRelationshipTypesService) : IGetRelationshipTypeDropDownElementsService
    {
        public List<SelectListItem> GetRelationshipTypeDropDownElements()
        {
            try
            {
                logger.LogInformation("Now in GetRelationshipTypeDropDownElementsService...");
                return findAllRelationshipTypesService.FindAllRelationshipTypes()
                    .Select(relationshipTypeDto => new SelectListItem
                    {
                        Text = relationshipTypeDto.CodeDescription,
                        Value = relationshipTypeDto.Code
                    })
                    .ToList();
            }
            catch (Exception exception)
            {
                logger.LogError(exception.Message);
                logger.LogError("An error occurred whilst retrieving relationship type dropdown elements.");
                throw;
            }
        }
    }
}