// Services/DiseaseService.cs
using PlantInfo.Models;
using PlantInfo.Repositories;

namespace PlantInfo.Services
{
    public class DiseaseService : IDiseaseService
    {
        private readonly IPinfoDiseaseRepository _repo;
        public DiseaseService(IPinfoDiseaseRepository repo) => _repo = repo;

        public async Task<(List<PinfoDisease> Diseases, int TotalPages)> GetDiseasesAsync(string? keyword, int currentPage, int pageSize)
        {
            var total = await _repo.CountDiseasesAsync(keyword);
            var totalPages = (int)Math.Ceiling(total / (double)pageSize);
            currentPage = Math.Max(1, currentPage);

            var diseases = await _repo.GetDiseasesAsync(keyword, currentPage, pageSize);
            return (diseases, totalPages);
        }

        public Task<List<string>> GetSuggestionsAsync(string query)
            => _repo.GetSuggestionsAsync(query);
    }
}
