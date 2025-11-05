using PlantInfo.Models;

namespace PlantInfo.Services
{
    public interface ICareService
    {
        Task<(List<PinfoPlant> Plants, int TotalPages)> GetPlantsAsync(string? keyword, int currentPage, int pageSize);
        Task<List<string>> GetSuggestionsAsync(string query);
    }
}
