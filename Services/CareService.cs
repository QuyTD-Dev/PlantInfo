using PlantInfo.Models;
using PlantInfo.Repositories;

namespace PlantInfo.Services
{
    public class CareService : ICareService
    {
        private readonly IPinfoPlantRepository _repo;
        public CareService(IPinfoPlantRepository repo) => _repo = repo;

        public async Task<(List<PinfoPlant> Plants, int TotalPages)> GetPlantsAsync(string? keyword, int currentPage, int pageSize)
        {
            var total = await _repo.CountPlantsAsync(keyword);
            var totalPages = (int)Math.Ceiling(total / (double)pageSize);
            currentPage = Math.Max(1, currentPage);

            var plants = await _repo.GetPlantsAsync(keyword, currentPage, pageSize);
            return (plants, totalPages);
        }

        public Task<List<string>> GetSuggestionsAsync(string query)
            => _repo.GetSuggestionsAsync(query);
    }
}
