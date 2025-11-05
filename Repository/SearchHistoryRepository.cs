using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Models;

public class SearchHistoryRepository : ISearchHistoryRepository
{
    private readonly MyDbContext _context;
    public SearchHistoryRepository(MyDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(PinfoSearchHistory history)
    {
        _context.PinfoSearchHistories.Add(history);
        await _context.SaveChangesAsync();
    }

    public async Task<List<PinfoSearchHistory>> GetRecentSearchesAsync(int userId, int count)
    {
        return await _context.PinfoSearchHistories
            .Where(h => h.EnduserId == userId)
            .OrderByDescending(h => h.SearchedAt)
            .Take(count)
            .ToListAsync();
    }
}