using PlantInfo.Models;

namespace PlantInfo.Services
{
    public interface ICategoryService
    {
        Task<(List<PinfoCategory> Categories, int TotalPages)> GetCategoriesAsync(string? keyword, int currentPage, int pageSize);
        Task<List<string>> GetSuggestionsAsync(string query);
    }
}
