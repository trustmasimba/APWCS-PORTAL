using System.Collections.Generic;
using Portal.Services.Relationships.Dtos;

namespace Portal.Services.RelationshipTypes.FindAllRelationshipTypes
{
    public interface IFindAllRelationshipTypesService
    {
        List<RelationshipTypeDto> FindAllRelationshipTypes();
    }
}