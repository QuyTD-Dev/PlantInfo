using PlantInfo.Models;

public interface ISearchHistoryRepository
{
    Task AddAsync(PinfoSearchHistory history);
    Task<List<PinfoSearchHistory>> GetRecentSearchesAsync(int userId, int count);
}