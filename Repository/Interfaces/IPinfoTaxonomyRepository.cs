using PlantInfo.Models;

namespace PlantInfo.Repositories
{
    public interface IPinfoTaxonomyRepository
    {
        Task<int> CountTaxonomiesAsync(string? keyword);
        Task<List<PinfoTaxonomy>> GetTaxonomiesAsync(string? keyword, int page, int pageSize);
        Task<List<string>> GetSuggestionsAsync(string query);
    }
}
