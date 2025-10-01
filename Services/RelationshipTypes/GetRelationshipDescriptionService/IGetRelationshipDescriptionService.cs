namespace Portal.Services.Relationships.GetRelationshipDescriptionService
{
    public interface IGetRelationshipDescriptionService
    {
        string GetRelationshipDescription(string accessToken, string relationshipCode);
    }
}