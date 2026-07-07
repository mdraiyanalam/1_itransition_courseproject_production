using Microsoft.EntityFrameworkCore;
using talentacquisition_jobplacement.Data;
using talentacquisition_jobplacement.Models;

public class PositionService : IPositionService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

    public PositionService(IDbContextFactory<ApplicationDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Position>> GetPositionsAsync()
    {
        using var context = _dbFactory.CreateDbContext();
        return await context.Positions
            .Include(p => p.Attributes)
            .ToListAsync();
    }

    public async Task CreatePositionAsync(Position position)
    {
        using var context = _dbFactory.CreateDbContext();
        position.CreatedByUserId = "admin@talentacquisition.local"; // Temporary
        context.Positions.Add(position);
        await context.SaveChangesAsync();
    }

    public async Task<Position?> GetPositionByIdAsync(int id)
    {
        using var context = _dbFactory.CreateDbContext();
        return await context.Positions
            .Include(p => p.Attributes)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task UpdatePositionAsync(Position position)
    {
        using var context = _dbFactory.CreateDbContext();
        context.Positions.Update(position);
        await context.SaveChangesAsync();
    }

    public async Task DeletePositionAsync(int id)
    {
        using var context = _dbFactory.CreateDbContext();
        var position = await context.Positions.FindAsync(id);
        if (position != null)
        {
            context.Positions.Remove(position);
            await context.SaveChangesAsync();
        }
    }
}