// Services/IDiseaseService.cs
using PlantInfo.Models;

namespace PlantInfo.Services
{
    public interface IDiseaseService
    {
        Task<(List<PinfoDisease> Diseases, int TotalPages)> GetDiseasesAsync(string? keyword, int currentPage, int pageSize);
        Task<List<string>> GetSuggestionsAsync(string query);
    }
}
