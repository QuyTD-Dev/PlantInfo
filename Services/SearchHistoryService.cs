using PlantInfo.Models;

public class SearchHistoryService : ISearchHistoryService
{
    private readonly ISearchHistoryRepository _repository;
    public SearchHistoryService(ISearchHistoryRepository repository)
    {
        _repository = repository;
    }

    public async Task SaveSearchHistoryAsync(int userId, string keyword)
    {
        var history = new PinfoSearchHistory
        {
            EnduserId = userId,
            Keyword = keyword,
            SearchedAt = DateTime.UtcNow
        };
        await _repository.AddAsync(history);
    }

    public async Task<List<PinfoSearchHistory>> GetRecentSearchesAsync(int userId, int count)
    {
        return await _repository.GetRecentSearchesAsync(userId, count);
    }
}