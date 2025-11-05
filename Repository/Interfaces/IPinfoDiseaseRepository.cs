using PlantInfo.Models;

namespace PlantInfo.Repositories
{
    public interface IPinfoDiseaseRepository
    {
        Task<int> CountDiseasesAsync(string? keyword);
        Task<List<PinfoDisease>> GetDiseasesAsync(string? keyword, int page, int pageSize);
        Task<List<string>> GetSuggestionsAsync(string query);
    }
}
