using PlantInfo.Models;

namespace PlantInfo.Services
{
    public interface ITaxonomyService
    {
        Task<(List<PinfoTaxonomy> Taxonomies, int TotalPages)> GetTaxonomiesAsync(string? keyword, int currentPage, int pageSize);
        Task<List<string>> GetSuggestionsAsync(string query);
    }
}
