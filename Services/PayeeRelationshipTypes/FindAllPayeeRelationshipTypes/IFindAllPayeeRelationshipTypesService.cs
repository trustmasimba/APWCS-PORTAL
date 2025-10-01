using System.Collections.Generic;
using Portal.Services.Relationships.Dtos;

namespace Portal.Services.PayeeRelationshipTypes.FindAllPayeeRelationshipTypes
{
    public interface IFindAllPayeeRelationshipTypesService
    {
        List<RelationshipTypeDto> FindAllRelationshipTypes();
    }
}