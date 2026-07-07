using talentacquisition_jobplacement.Models;

public interface IAttributeService
{
    Task<List<AttributeDefinition>> GetAttributesAsync();
    Task CreateAttributeAsync(AttributeDefinition attribute);
    Task<AttributeDefinition?> GetAttributeByIdAsync(int id);
    Task UpdateAttributeAsync(AttributeDefinition attribute);
    Task DeleteAttributeAsync(int id);
}