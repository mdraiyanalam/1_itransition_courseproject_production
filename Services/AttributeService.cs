using Microsoft.EntityFrameworkCore;
using talentacquisition_jobplacement.Data;
using talentacquisition_jobplacement.Models;

public class AttributeService : IAttributeService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public AttributeService(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<AttributeDefinition>> GetAttributesAsync()
    {
        using var context = _dbFactory.CreateDbContext();
        return await context.AttributeDefinitions.ToListAsync();
    }

    public async Task CreateAttributeAsync(AttributeDefinition attribute)
    {
        using var context = _dbFactory.CreateDbContext();
        context.AttributeDefinitions.Add(attribute);
        await context.SaveChangesAsync();
    }

    public async Task<AttributeDefinition?> GetAttributeByIdAsync(int id)
    {
        using var context = _dbFactory.CreateDbContext();
        return await context.AttributeDefinitions.FindAsync(id);
    }

    public async Task UpdateAttributeAsync(AttributeDefinition attribute)
    {
        using var context = _dbFactory.CreateDbContext();
        context.AttributeDefinitions.Update(attribute);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAttributeAsync(int id)
    {
        using var context = _dbFactory.CreateDbContext();
        var attr = await context.AttributeDefinitions.FindAsync(id);
        if (attr != null)
        {
            context.AttributeDefinitions.Remove(attr);
            await context.SaveChangesAsync();
        }
    }
}