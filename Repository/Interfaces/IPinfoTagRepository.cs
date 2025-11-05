// Repositories/IPinfoTagRepository.cs
using PlantInfo.Models;

namespace PlantInfo.Repositories
{
    public interface IPinfoTagRepository
    {
        Task<int> CountTagsAsync(string? keyword);
        Task<List<PinfoTag>> GetTagsAsync(string? keyword, int page, int pageSize);
        Task<List<string>> GetSuggestionsAsync(string query);
    }
}
