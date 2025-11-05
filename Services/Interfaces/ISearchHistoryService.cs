using PlantInfo.Models;
public interface ISearchHistoryService
{
    Task SaveSearchHistoryAsync(int userId, string keyword);
    Task<List<PinfoSearchHistory>> GetRecentSearchesAsync(int userId, int count);
}