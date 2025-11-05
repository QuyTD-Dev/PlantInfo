using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

public class FavoriteRepository : IFavoriteRepository
{
    private readonly MyDbContext _context;
    public FavoriteRepository(MyDbContext context) => _context = context;

    public async Task<List<PinfoPlant>> GetFavoritesByUserAsync(int enduserId)
    {
        return await _context.PinfoFavorites
            .Where(f => f.EnduserId == enduserId)
            .Include(f => f.Plant).ThenInclude(p => p.PinfoPlantImages)
            .Select(f => f.Plant)
            .ToListAsync();
    }
    public async Task<bool> AddFavoriteAsync(int userId, int plantId)
    {
        var exists = await _context.PinfoFavorites
            .AnyAsync(f => f.EnduserId == userId && f.PlantId == plantId);
        if (exists) return false;

        _context.PinfoFavorites.Add(new PinfoFavorite
        {
            EnduserId = userId,
            PlantId = plantId,
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<int> CountFavoritesAsync(int plantId)
        => _context.PinfoFavorites.CountAsync(f => f.PlantId == plantId);

    public Task<bool> IsFavoriteAsync(int userId, int plantId)
        => _context.PinfoFavorites.AnyAsync(f => f.EnduserId == userId && f.PlantId == plantId);
}