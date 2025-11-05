using PlantInfo.Models;

namespace PlantInfo.Repositories
{
    public interface IPinfoPlantRepository
    {
        Task<int> CountPlantsAsync(string? keyword);
        Task<List<PinfoPlant>> GetPlantsAsync(string? keyword, int page, int pageSize);
        Task<List<string>> GetSuggestionsAsync(string query);
    }
}