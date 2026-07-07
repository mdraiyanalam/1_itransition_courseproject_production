using talentacquisition_jobplacement.Models;

public interface IPositionService
{
    Task<List<Position>> GetPositionsAsync();
    Task CreatePositionAsync(Position position);
    Task<Position?> GetPositionByIdAsync(int id);
    Task UpdatePositionAsync(Position position);
    Task DeletePositionAsync(int id);
}