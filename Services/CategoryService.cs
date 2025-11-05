using PlantInfo.Models;
using PlantInfo.Repositories;

namespace PlantInfo.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IPinfoCategoryRepository _repo;
        public CategoryService(IPinfoCategoryRepository repo) => _repo = repo;

        public async Task<(List<PinfoCategory> Categories, int TotalPages)> GetCategoriesAsync(string? keyword, int currentPage, int pageSize)
        {
            var total = await _repo.CountCategoriesAsync(keyword);
            var totalPages = (int)Math.Ceiling(total / (double)pageSize);
            currentPage = Math.Max(1, currentPage);

            var categories = await _repo.GetCategoriesAsync(keyword, currentPage, pageSize);
            return (categories, totalPages);
        }

        public Task<List<string>> GetSuggestionsAsync(string query)
            => _repo.GetSuggestionsAsync(query);
    }
}
