using PlantInfo.Models;

namespace PlantInfo.Repositories
{
    public interface IPinfoCategoryRepository
    {
        Task<int> CountCategoriesAsync(string? keyword);
        Task<List<PinfoCategory>> GetCategoriesAsync(string? keyword, int page, int pageSize);
        Task<List<string>> GetSuggestionsAsync(string query);
    }
}
