using PlantInfo.Models;
using PlantInfo.Repositories;

namespace PlantInfo.Services
{
    public class TaxonomyService : ITaxonomyService
    {
        private readonly IPinfoTaxonomyRepository _repo;
        public TaxonomyService(IPinfoTaxonomyRepository repo) => _repo = repo;

        public async Task<(List<PinfoTaxonomy> Taxonomies, int TotalPages)> GetTaxonomiesAsync(string? keyword, int currentPage, int pageSize)
        {
            var total = await _repo.CountTaxonomiesAsync(keyword);
            var totalPages = (int)Math.Ceiling(total / (double)pageSize);
            currentPage = Math.Max(1, currentPage);

            var taxonomies = await _repo.GetTaxonomiesAsync(keyword, currentPage, pageSize);
            return (taxonomies, totalPages);
        }

        public Task<List<string>> GetSuggestionsAsync(string query)
            => _repo.GetSuggestionsAsync(query);
    }
}
